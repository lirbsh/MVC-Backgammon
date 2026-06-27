using Android.App;
using Android.Content;
using Android.Gms.Tasks;
using Android.OS;
using Android.Runtime;
using Firebase.Firestore;
using System.Threading;
using System.Collections.Generic;
using AndroidX.Core.App;
using Java.Lang;
using Thread = System.Threading.Thread;
using Android.Graphics.Drawables;
using Android.Graphics;

namespace Backgammon
{
    /// <summary>
    /// A service that post notifications when new games are created.
    /// </summary>
    [Service]
    public class NotifyService : Service, IOnCompleteListener
    {
        private const int SERVICE_DELAY_MILIS = 5000;
        private List<string> lstId;
        private bool stopped;
        private FirebaseData fbd;
        private Task tskGetGames;

        /// <summary>
        /// Not in use.
        /// </summary>
        /// <param name="intent">Not in use.</param>
        /// <returns>Not in use.</returns>
        public override IBinder OnBind(Intent intent)
        {
            return null;
        }

        /// <summary>
        /// Starts the serivce.
        /// </summary>
        /// <param name="intent">Not in use.</param>
        /// <param name="flags">Not in use.</param>
        /// <param name="startId">Not in use.</param>
        /// <returns>Not in use.</returns>
        [return: GeneratedEnum]
        public override StartCommandResult OnStartCommand(Intent intent, [GeneratedEnum] StartCommandFlags flags, int startId)
        {
            lstId = new List<string>();
            fbd = new FirebaseData();
            tskGetGames = fbd.GetCollection(General.GAMES_COLLECTION).AddOnCompleteListener(this);
            Thread thread = new Thread(new ThreadStart(NotifyAddedGames));
            thread.Start();
            return base.OnStartCommand(intent, flags, startId);
        }

        /// <summary>
        /// Every few millisecs gets from the database all the available games.
        /// </summary>
        private void NotifyAddedGames()
        {
            while(!stopped)
            {
                fbd.GetEqualToDocs(General.GAMES_COLLECTION, General.NUMBER_OF_PLAYERS_FIELD, 1).AddOnCompleteListener(this);
                Thread.Sleep(SERVICE_DELAY_MILIS);
            }
        }

        /// <summary>
        /// Handles the completion of asynchronous tasks contating the available games.
        /// </summary>
        /// <param name="task">The completed task.</param>
        public void OnComplete(Task task)
        {
            IList<DocumentSnapshot> documents = ((QuerySnapshot)task.Result).Documents;
            if (task == tskGetGames)
            {
                ExistingGames(documents);
            }
            else if (documents.Count > 0 && NewGames(documents))
                PushNotification(0, GetString(Resource.String.notification_title), GetString(Resource.String.notification_text), string.Empty,
                    typeof(GamesActivity), string.Empty, string.Empty, true, false, true,
                    ((BitmapDrawable)Application.Context.GetDrawable(Resource.Drawable.game_logo)).Bitmap);
        }

        /// <summary>
        /// Adds all the IDs of the documents to a list.
        /// </summary>
        /// <param name="documents">A list containing documents representing games.</param>
        private void ExistingGames(IList<DocumentSnapshot> documents)
        {
            foreach (DocumentSnapshot document in documents) 
                lstId.Add(document.Id);
        }

        /// <summary>
        /// Checks if new games were created, adding their ID to the ID list.
        /// </summary>
        /// <param name="documents">A list of the documents representing the games.</param>
        /// <returns>True if there is a new game, false otherwise.</returns>
        private bool NewGames(IList<DocumentSnapshot> documents)
        {
            bool result = false;
            foreach (DocumentSnapshot document in documents)
                if (!lstId.Contains(document.Id))
                {
                    result = true;
                    lstId.Add(document.Id);
                }
            return result;
        }

        /// <summary>
        /// Sends a push notification.
        /// </summary>
        /// <param name="id">The ID of the notification.</param>
        /// <param name="title">The title of the notification.</param>
        /// <param name="contentText">The content text of the notification.</param>
        /// <param name="subText">The subtext of the notification.</param>
        /// <param name="openActivityType">The type of the activity to open when the notification is clicked.</param>
        /// <param name="infoKey">The key for additional information to pass to the activity.</param>
        /// <param name="info">The additional information to pass to the activity.</param>
        /// <param name="clickCancel">Whether clicking the notification should cancel it.</param>
        /// <param name="disableCancel">Whether the notification should be ongoing and not dismissible by the user.</param>
        /// <param name="showWhen">Whether to show the time of the notification.</param>
        /// <param name="bitmap">The bitmap image to display in the notification.</param>
        public void PushNotification(int id, string title, string contentText, string subText,
            System.Type openActivityType, string infoKey, string info, bool clickCancel, bool disableCancel, bool showWhen,
            Bitmap bitmap)
        {
            const string channelId = "my_channel";
            NotificationManager nMgr = (NotificationManager)GetSystemService(Context.NotificationService);
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                ICharSequence channelName = new Java.Lang.String("my_channel");
                NotificationChannel mChannel = new NotificationChannel(channelId, channelName, NotificationImportance.High);
                mChannel.EnableVibration(true);
                mChannel.LockscreenVisibility = NotificationVisibility.Public;
                nMgr.CreateNotificationChannel(mChannel);
            }
            Intent intent;
            if (openActivityType is null)
                intent = new Intent();
            else
            {
                intent = new Intent(this, openActivityType);
                if (infoKey != null)
                    if (infoKey != string.Empty)
                        intent.PutExtra(infoKey, info);
                intent.AddFlags(ActivityFlags.NewTask);
            }
            PendingIntent pendingIntent = PendingIntent.GetActivity(this, 0, intent, PendingIntentFlags.Immutable);
            NotificationCompat.Builder builder = new NotificationCompat.Builder(this, channelId);
            builder.SetAutoCancel(clickCancel);
            builder.SetContentTitle(title);
            builder.SetContentText(contentText);
            builder.SetSmallIcon(Resource.Mipmap.ic_launcher);
            builder.SetContentIntent(pendingIntent);
            builder.SetOngoing(disableCancel);
            builder.SetSubText(subText);
            builder.SetShowWhen(showWhen);
            builder.SetChannelId(channelId);
            if (bitmap != null)
            {
                NotificationCompat.BigPictureStyle bigPictureStyle = new NotificationCompat.BigPictureStyle();
                builder.SetStyle(bigPictureStyle);
                builder.SetLargeIcon(bitmap);
                builder.SetSmallIcon(Resource.Drawable.game_logo);
            }
            nMgr.Notify(id, builder.Build());
        }

        /// <summary>
        /// Stops the service.
        /// </summary>
        public override void OnDestroy()
        {
            stopped = true;
            base.OnDestroy();
        }
    }
}