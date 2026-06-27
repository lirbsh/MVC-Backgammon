using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using AlertDialog = Android.App.AlertDialog;

namespace Backgammon
{
    /// <summary>
    /// Activity responsible for managing the game interface.
    /// </summary>
    [Activity(Label = "GameActivity", ConfigurationChanges = Android.Content.PM.ConfigChanges.Orientation, ScreenOrientation = Android.Content.PM.ScreenOrientation.Portrait)]
    public class GameActivity : Activity
    {
        private GameView gv;

        /// <summary>
        /// Initializes the activity when it is first created.
        /// </summary>
        /// <param name="savedInstanceState">Bundle containing the activity's previous state.</param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_game);
            InitViews();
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
        /// Initializes the views of the activity.
        /// </summary>
        private void InitViews()
        {
            LinearLayout ll = FindViewById<LinearLayout>(Resource.Id.baseLayout);
            bool isHost = Intent.HasExtra(General.KEY_HOST);
            gv = new GameView(this, Intent.GetStringExtra(General.KEY_GAME_ID), isHost);
            LinearLayout.LayoutParams lp = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.MatchParent);
            gv.LayoutParameters = lp;
            ll.AddView(gv);
        }

        /// <summary>
        /// Handles the back button press event.
        /// </summary>
        [Obsolete]
        public override void OnBackPressed()
        {
            OpenSurrenderDialog();
        }

        /// <summary>
        /// Opens the surrender confirmation dialog.
        /// </summary>
        private void OpenSurrenderDialog()
        {
            AlertDialog.Builder builder = new AlertDialog.Builder(this);
            builder.SetCancelable(false);
            builder.SetTitle(GetString(Resource.String.surrender_dialog_title));
            builder.SetPositiveButton(GetString(Resource.String.yes_option), Surrendered);
            builder.SetNegativeButton(GetString(Resource.String.no_option), DidntSurrender);
            builder.Show();
        }

        /// <summary>
        /// Handles the event when the player chooses to surrender.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">Event arguments.</param>
        private void Surrendered(object sender, DialogClickEventArgs e)
        {
            gv.CloseGame();
            Finish();
        }

        /// <summary>
        /// Handles the event when the player chooses not to surrender.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">Event arguments.</param>
        private void DidntSurrender(object sender, DialogClickEventArgs e)
        {
            (sender as AlertDialog).Dismiss();
        }

        /// <summary>
        /// Resumes the activity's lifecycle and the game.
        /// </summary>
        protected override void OnResume()
        {
            base.OnResume();
            if (gv.RunThread != null && !gv.RunThread.IsAlive)
                gv.StartThread();
        }

        /// <summary>
        /// Pauses the activity's lifecycle and the game.
        /// </summary>
        protected override void OnPause()
        {
            base.OnPause();
            gv.RunThread.Abort();
        }
    }
}