using Android.App;
using Android.Content;
using AndroidX.Activity;
using Firebase.Firestore;

namespace Backgammon
{
    /// <summary>
    /// Represents a dispatcher for the back button press event.
    /// </summary>
    public class OnBackPressedDispatcher : OnBackPressedCallback
    {
        private readonly Activity activity;
        private readonly IListenerRegistration listener;

        /// <summary>
        /// Initializes a new instance of the OnBackPressedDispatcher class.
        /// </summary>
        /// <param name="activity">The activity associated with the dispatcher.</param>
        /// <param name="listener">The listener registration for Firestore events.</param>
        public OnBackPressedDispatcher(Activity activity, IListenerRegistration listener) : base(true)
        {
            this.activity = activity;
            this.listener = listener;
        }

        /// <summary>
        /// Exits the activity by removing the listener and finishing the activity.
        /// </summary>
        public void Exit()
        {
            listener.Remove();
            activity.Finish();
        }

        /// <summary>
        /// Handles the back button press event.
        /// </summary>
        public override void HandleOnBackPressed()
        {
            Intent data = new Intent();
            data.PutExtra(General.KEY_GAME_ID, activity.Intent.GetStringExtra(General.KEY_GAME_ID));
            activity.SetResult(Result.Ok, data);
            Exit();
        }
    }
}