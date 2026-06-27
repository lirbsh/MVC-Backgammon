using Android.Animation;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Views.Animations;
using Android.Widget;
using AndroidX.AppCompat.App;
using Firebase.Firestore;

namespace Backgammon
{
    /// <summary>
    /// Activity displayed during the loading process, waiting for an opponent to join.
    /// </summary>
    [Activity(Label = "LoadingActivity", Theme = "@style/AppTheme", ScreenOrientation = Android.Content.PM.ScreenOrientation.Portrait)]
    public class LoadingActivity : AppCompatActivity, IEventListener, ValueAnimator.IAnimatorUpdateListener
    {
        private const int DOTS_AMOUNT = 3;
        TextView tvLoadingDots;
        OnBackPressedDispatcher exit;
        ValueAnimator va;

        /// <summary>
        /// Called when the activity is starting.
        /// </summary>
        /// <param name="savedInstanceState">Not in use.</param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_loading);
            InitViews();
            InitObjects();
        }

        /// <summary>
        /// Initializes the necessary objects for the activity.
        /// </summary>
        private void InitObjects()
        {
            Intent data = new Intent();
            data.PutExtra(General.KEY_GAME_ID, Intent.GetStringExtra(General.KEY_GAME_ID));
            SetResult(Result.Ok, data);
            FirebaseData fbd = new FirebaseData();
            IListenerRegistration listener = fbd.AddSnapshotListener(this, General.GAMES_COLLECTION, Intent.GetStringExtra(General.KEY_GAME_ID));
            exit = new OnBackPressedDispatcher(this, listener);
            OnBackPressedDispatcher.AddCallback(exit);
            Title = GetString(Resource.String.loading);
        }

        /// <summary>
        /// Initializes the views of the activity.
        /// </summary>
        private void InitViews()
        {
            tvLoadingDots = FindViewById<TextView>(Resource.Id.tvLoadingText);
            ImageView ivLogo = FindViewById<ImageView>(Resource.Id.ivLogo);
            Animation rotateAnimation = AnimationUtils.LoadAnimation(this, Resource.Animation.rotate_animation);
            ivLogo.StartAnimation(rotateAnimation);
            va = (ValueAnimator)AnimatorInflater.LoadAnimator(this, Resource.Animator.loading_text_animator);
            va.AddUpdateListener(this);
            va.Start();
        }

        /// <summary>
        /// Handles the event triggered by Firebase Firestore of another player joining the game.
        /// </summary>
        /// <param name="obj">The object representing the event.</param>
        /// <param name="error">The exception, if any, occurred during the event.</param>
        public void OnEvent(Java.Lang.Object obj, FirebaseFirestoreException error)
        {
            DocumentSnapshot ds = obj as DocumentSnapshot;
            if (ds.GetLong(General.NUMBER_OF_PLAYERS_FIELD).LongValue() > 1)
            {
                Intent intent = new Intent(this, typeof(GameActivity));
                intent.PutExtra(General.KEY_GAME_ID, Intent.GetStringExtra(General.KEY_GAME_ID));
                intent.PutExtra(General.KEY_HOST, General.KEY_HOST);
                exit.Exit();
                StartActivity(intent);
            }
        }

        /// <summary>
        /// Updates the loading dots animation.
        /// </summary>
        /// <param name="animation">The updated value animator.</param>
        public void OnAnimationUpdate(ValueAnimator animation)
        {
            string text = GetString(Resource.String.waiting_for_opponent);
            int amount = (int)animation.AnimatedValue > DOTS_AMOUNT ? DOTS_AMOUNT : (int)animation.AnimatedValue;
            for (int i = 0; i < amount; i++)
                text += GetString(Resource.String.dot);
            tvLoadingDots.Text = text;
        }

        /// <summary>
        /// Handles the activity being stopped, removing the animation.
        /// </summary>
        protected override void OnStop()
        {
            va.RemoveAllListeners();
            base.OnStop();
        }
    }
}