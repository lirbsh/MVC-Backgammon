using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Firebase.Firestore;
using Android.Gms.Tasks;
using AndroidX.AppCompat.App;

namespace Backgammon
{
    /// <summary>
    /// Represents the activity responsible for managing the games list.
    /// </summary>
    [Activity(Label = "GamesActivity", Theme = "@style/AppTheme", ScreenOrientation = Android.Content.PM.ScreenOrientation.Portrait)]
    public class GamesActivity : AppCompatActivity, View.IOnClickListener, AdapterView.IOnItemLongClickListener, IEventListener, IOnCompleteListener
    {
        private const int NEW_GAME = -1;
        private static GamesActivity lastInstance;
        bool isMovingScreen;
        Button btnCreateGame, btnExitDialog;
        Games games;
        Dialog d;

        /// <summary>
        /// Called when the activity is starting.
        /// </summary>
        /// <param name="savedInstanceState">Not in use</param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_games);
            InitObjects();
            InitViews();
        }

        /// <summary>
        /// Initializes the objects used in the activity.
        /// </summary>
        private void InitObjects()
        {
            games = new Games(this);
            CloseLastInstance();
            lastInstance = this;
        }

        /// <summary>
        /// Initializes the views and sets up the event listeners.
        /// </summary>
        private void InitViews()
        {
            ListView lvGames = FindViewById<ListView>(Resource.Id.lvGames);
            btnCreateGame = FindViewById<Button>(Resource.Id.btnCreateGame);
            btnCreateGame.SetOnClickListener(this);
            lvGames.Adapter = games.Adapter;
            lvGames.OnItemLongClickListener = this;
            Title = GetString(Resource.String.games_activity_title);
        }

        /// <summary>
        /// Called when a view has been clicked.
        /// </summary>
        /// <param name="v">The view that was clicked.</param>
        public void OnClick(View v)
        {
            if (v == btnCreateGame)
                JoinGame(NEW_GAME);
            else if (v == btnExitDialog)
                d.Dismiss();
        }

        /// <summary>
        /// Joins a game either by incrementing the player count in an existing game or generating a new game and redirecting to the appropriate activity.
        /// </summary>
        /// <param name="position">The position of the game in the list, or <c>NEW_GAME</c> to generate a new game.</param>
        private void JoinGame(int position)
        {
            isMovingScreen = true;
            if (position != NEW_GAME)
            {
                games.IncrementPlayerCount(position);
                games.SetGuestName(position, Intent.GetStringExtra(General.KEY_NAME));
                Intent intent = new Intent(this, typeof(GameActivity));
                intent.PutExtra(General.KEY_GAME_ID, games[position].Id);
                StartActivity(intent);
            }
            else
            {
                Intent intent = new Intent(this, typeof(LoadingActivity));
                string id = games.GenerateGame(Intent.GetStringExtra(General.KEY_NAME));
                intent.PutExtra(General.KEY_GAME_ID, id);
                StartActivityForResult(intent, General.LOADING_ACTIVITY_REQUSET_CODE);
            }
        }

        /// <summary>
        /// Called when an item in the games list is long-clicked, joining the clicked game.
        /// </summary>
        /// <param name="parent">The AdapterView where the click happened.</param>
        /// <param name="view">The view within the AdapterView that was clicked.</param>
        /// <param name="position">The position of the view in the adapter.</param>
        /// <param name="id">The row id of the item that was clicked.</param>
        /// <returns><c>true</c> if the callback consumed the long click, <c>false</c> otherwise.</returns>
        public bool OnItemLongClick(AdapterView parent, View view, int position, long id)
        {
           JoinGame(position);
            return true;
        }

        /// <summary>
        /// Called in response to a snapshot event.
        /// </summary>
        /// <param name="obj">The event object.</param>
        /// <param name="error">The error, if any.</param>
        public void OnEvent(Java.Lang.Object obj, FirebaseFirestoreException error)
        {
            games.GetAvailableGames().AddOnCompleteListener(this);
        }

        /// <summary>
        /// Called when the asynchronous operation is complete, adding the games in the database into the adapter.
        /// </summary>
        /// <param name="task">The completed Task.</param>
        public void OnComplete(Task task)
        {
            QuerySnapshot qs = (QuerySnapshot)task.Result;
            games.AddGames(qs.Documents);
            if (games.NoGames && games.EnteredFromNotification)
                Toast.MakeText(this, GetString(Resource.String.missed_notification), ToastLength.Long).Show();
            games.EnteredFromNotification = false;
        }

        /// <summary>
        /// Called when the activity is going into the background, removing the snapshot listener.
        /// </summary>
        protected override void OnPause()
        {
            games.RemoveListener();
            if (!isMovingScreen)
            {
                Intent intent = new Intent(this, typeof(NotifyService));
                StartService(intent);
            }
            base.OnPause();
        }

        /// <summary>
        /// Called when the activity will start interacting with the user, adding the listener. If the user enters the screen from a notification
        /// the user's name is retrieved from the SharedPreference.
        /// </summary>
        protected override void OnResume()
        {
            base.OnResume();
            isMovingScreen = false;
            Intent stopServiceIntent = new Intent(this, typeof(NotifyService));
            StopService(stopServiceIntent);
            games.AddListener(this);
            if (Intent.GetStringExtra(General.KEY_NAME) is null)
            {
                SpData spd = new SpData();
                Intent.PutExtra(General.KEY_NAME, spd.GetString(General.KEY_NAME, string.Empty));
                games.EnteredFromNotification = true;
            }
        }

        /// <summary>
        /// Called when an activity you launched exits, giving you the requestCode you started it with, the resultCode it returned, and any additional data from it,
        /// used to delete the document when returning from the loading screen.
        /// </summary>
        /// <param name="requestCode">The integer request code originally supplied to StartActivityForResult(Intent, int), allowing you to identify who this result came from.</param>
        /// <param name="resultCode">The integer result code returned by the child activity through its SetResult(Result, Intent).</param>
        /// <param name="data">An Intent, which can return result data to the caller (various data can be attached to Intent "extras").</param>
        protected override void OnActivityResult(int requestCode, [GeneratedEnum] Result resultCode, Intent data)
        {
            if (requestCode == General.LOADING_ACTIVITY_REQUSET_CODE)
                games.RemoveDocument(data.GetStringExtra(General.KEY_GAME_ID));
            base.OnActivityResult(requestCode, resultCode, data);
        }

        /// <summary>
        /// Initialize the contents of the Activity's standard options menu.
        /// </summary>
        /// <param name="menu">The options menu in which you place your items.</param>
        /// <returns>Not in use.</returns>
        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.options_menu, menu);
            IMenuItem item = menu.FindItem(Resource.Id.mnuToggleScoreDoubling);
            item.SetCheckable(true);
            item.SetChecked(true);
            return base.OnCreateOptionsMenu(menu);
        }

        /// <summary>
        /// This hook is called whenever an item in your options menu is selected.
        /// </summary>
        /// <param name="item">The menu item that was selected.</param>
        /// <returns>Not in use.</returns>
        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            if (item.ItemId == Resource.Id.mnuToggleScoreDoubling)
            {
                games.DoubleEnabled = !games.DoubleEnabled;
                item.SetChecked(games.DoubleEnabled);
            }
            else
            {
                d = new Dialog(this);
                d.SetContentView(Resource.Layout.rules_dialog);
                btnExitDialog = d.FindViewById<Button>(Resource.Id.btnExit);
                btnExitDialog.SetOnClickListener(this);
                d.SetCancelable(true);
                d.Show();
            }
            return base.OnOptionsItemSelected(item);
        }

        /// <summary>
        /// Closes the previous activity and removes the listener when a user enters the activity through a notification.
        /// </summary>
        private void CloseLastInstance()
        {
            if (lastInstance != null)
            {
                lastInstance.games.RemoveListener();
                lastInstance.Finish();
            }
        }
    }
}