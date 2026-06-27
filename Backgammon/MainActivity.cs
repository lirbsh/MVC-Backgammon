using Android.App;
using Android.Content;
using Android.Content.Res;
using Android.Gms.Tasks;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.Core.App;
using Firebase.Firestore;
using Manifest = Android.Manifest;
using Task = Android.Gms.Tasks.Task;

namespace Backgammon
{
    /// <summary>
    /// This class represents the Logging screen of the app. It handles all the UI for authentication.
    /// </summary>
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = true, ScreenOrientation = Android.Content.PM.ScreenOrientation.Portrait)]
    public class MainActivity : AppCompatActivity, View.IOnClickListener, IOnCompleteListener
    {
        Button btnEnter, btnSendEmail;
        ImageButton ibChangeState;
        TextView tvForgotPassword, tvInformation, tvName;
        EditText etName, etEmail, etPassword, etPassResetEmail;
        User user;
        private Task tskResetPassword, tskEnterApp, tskGetName;

        /// <summary>
        /// Initializes the activity when it is first created.
        /// </summary>
        /// <param name="savedInstanceState">Bundle containing the activity's previous state.</param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            SetContentView(Resource.Layout.activity_main);
            Window.DecorView.LayoutDirection = Android.Views.LayoutDirection.Ltr;
            InitViews();
            InitObjects();
            RequestNotificationPerms();
        }

        /// <summary>
        /// Handles the result of a permission request.
        /// </summary>
        /// <param name="requestCode">Code that identifies the request.</param>
        /// <param name="permissions">The requested permissions.</param>
        /// <param name="grantResults">The results of the permission request.</param>
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }

        /// <summary>
        /// Initializes objects used in the activity.
        /// </summary>
        private void InitObjects()
        {
            user = new User();
            if (user.HasLoggedIn)
            {
                ChangeEnterStates();
                etEmail.Text = user.Email;
                etPassword.Text = user.Password;
            }
        }

        /// <summary>
        /// Initializes the UI elements and sets click listeners for the main activity.
        /// </summary>
        private void InitViews()
        {
            btnEnter = FindViewById<Button>(Resource.Id.btnEnter);
            ibChangeState = FindViewById<ImageButton>(Resource.Id.ibChangeState);
            tvForgotPassword = FindViewById<TextView>(Resource.Id.tvForgotPassword);
            tvName = FindViewById<TextView>(Resource.Id.tvName);
            etName = FindViewById<EditText>(Resource.Id.etName);
            etEmail = FindViewById<EditText>(Resource.Id.etEmail);
            etPassword = FindViewById<EditText>(Resource.Id.etPassword);
            tvInformation = FindViewById<TextView>(Resource.Id.tvEnterInformation);
            btnEnter.SetOnClickListener(this);
            ibChangeState.SetOnClickListener(this);
            tvForgotPassword.SetOnClickListener(this);
        }

        /// <summary>
        /// Handles click events for various UI elements in the main activity.
        /// </summary>
        /// <param name="v">The clicked view.</param>
        public void OnClick(View v)
        {
            if (v == ibChangeState)
                ChangeEnterStates();
            else if (v == btnEnter)
                EnterApp();
            else if (v == tvForgotPassword)
                OpenResetPasswordDialog();
            else if (v == btnSendEmail)
                SendResetPasswordEmail();
        }

        /// <summary>
        /// Sends a password reset email to the user.
        /// </summary>
        private void SendResetPasswordEmail()
        {
            user.Email = etPassResetEmail.Text;
            if (etPassResetEmail.Text != string.Empty)
            {
                tskResetPassword = user.ResetPassword();
                tskResetPassword.AddOnCompleteListener(this);
            }
            else
                Toast.MakeText(this, GetString(Resource.String.empty_email), ToastLength.Short).Show();
        }

        /// <summary>
        /// Opens a dialog for resetting the user's password.
        /// </summary>
        private void OpenResetPasswordDialog()
        {
            Dialog dialog = new Dialog(this);
            dialog.SetContentView(Resource.Layout.reset_password_dialog);
            dialog.SetCancelable(true);
            btnSendEmail = dialog.FindViewById<Button>(Resource.Id.btnSendEmail);
            etPassResetEmail = dialog.FindViewById<EditText>(Resource.Id.etPassResetEmail);
            btnSendEmail.SetOnClickListener(this);
            dialog.Show();
        }

        /// <summary>
        /// Initiates the process of entering the app (login or registration) based on user input.
        /// </summary>
        private void EnterApp()
        {
            if (ValidFields())
            {
                user.Name = etName.Text;
                user.Email = etEmail.Text;
                user.Password = etPassword.Text;
                tskEnterApp = user.EnterApp();
                tskEnterApp.AddOnCompleteListener(this);
                btnEnter.Enabled = false;
                ibChangeState.Enabled = false;
            }
            else
                tvInformation.Text = Resources.GetString(Resource.String.invalid_fields);
        }

        /// <summary>
        /// Validates the input fields based on the current enter state.
        /// </summary>
        private bool ValidFields()
        {
            bool isValid = etEmail.Text.Trim() != string.Empty;
            isValid = isValid && etPassword.Text.Trim() != string.Empty;
            if (user.EnterState != User.EnterStates.Login)
                isValid = isValid && etName.Text.Trim() != string.Empty;
            return isValid;
        }

        /// <summary>
        /// Switches between login and registration states, updating UI elements accordingly.
        /// </summary>
        private void ChangeEnterStates()
        {
            user.ChangeEnterState();
            bool isLogin = User.EnterStates.Login == user.EnterState;
            btnEnter.Text = isLogin ? Resources.GetString(Resource.String.login_button) :
                Resources.GetString(Resource.String.register_button);
            tvForgotPassword.Visibility = isLogin ? ViewStates.Visible : ViewStates.Gone;
            etName.Visibility = isLogin ? ViewStates.Gone : ViewStates.Visible;
            tvName.Visibility = isLogin ? ViewStates.Gone : ViewStates.Visible;
            btnEnter.BackgroundTintList = Resources.GetColorStateList(Resource.Color.colorLoginButton, Theme);
        }

        /// <summary>
        /// Handles the completion of asynchronous tasks, showing appropriate messages and taking actions based on the task type.
        /// </summary>
        /// <param name="task">The completed task.</param>
        public void OnComplete(Task task)
        {
            string msg;
            if (task == tskResetPassword)
            {
                if (task.IsSuccessful)
                    msg = GetString(Resource.String.email_sent);
                else
                    msg = task.Exception.Message;
                Toast.MakeText(this, msg, ToastLength.Long).Show();
            }
            else if (task.IsSuccessful)
            {
                if (task == tskEnterApp)
                    CheckEnter();
                else if (task == tskGetName)
                    GetUsername((DocumentSnapshot)task.Result);
            }
            else
            {
                btnEnter.Enabled = true;
                ibChangeState.Enabled = true;
                tvInformation.Text = task.Exception.Message;
            }
        }

        /// <summary>
        /// Retrieves the username and initiates the process of entering the app.
        /// </summary>
        /// <param name="ds">The document to retrieve the name from.</param>
        private void GetUsername(DocumentSnapshot ds)
        {
            tvInformation.Text = GetString(Resource.String.entering_app);
            string name = ds.GetString(General.USERNAME_FIELD);
            Enter(name);
        }

        /// <summary>
        /// Checks the enter state and takes appropriate actions (e.g., saving information or getting the username).
        /// </summary>
        private void CheckEnter()
        {
            user.SaveInformation();
            if (user.EnterState == User.EnterStates.Login)
            {
                tvInformation.Text = GetString(Resource.String.getting_information);
                tskGetName = user.GetName();
                tskGetName.AddOnCompleteListener(this);
            }
            else
            {
                tvInformation.Text = GetString(Resource.String.entering_app);
                Enter(user.Name);
            }
        }

        /// <summary>
        /// Initiates the process of entering the app by starting the GamesActivity and finishing the current activity.
        /// </summary>
        /// <param name="name">The username to pass to the next activity.</param>
        private void Enter(string name)
        {
            user.Name = name;
            user.SaveName();
            Intent intent = new Intent(this, typeof(GamesActivity));
            intent.PutExtra(General.KEY_NAME, name);
            StartActivity(intent);
            Finish();
        }

        /// <summary>
        /// Requests from the user permissions to send notifications.
        /// </summary>
        private void RequestNotificationPerms()
        {
            string[] perms = new string[] { Manifest.Permission.PostNotifications };
            ActivityCompat.RequestPermissions(this, perms, General.NOTIFICATIONS_REQUEST_CODE);
        }
    }
}