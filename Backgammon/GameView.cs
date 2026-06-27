using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Media;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;
using Firebase.Firestore;
using System.Threading;
using Math = System.Math;
using Thread = System.Threading.Thread;

namespace Backgammon
{
    /// <summary>
    /// Represents the view displaying the backgammon game and handling user touch events.
    /// </summary>
    public class GameView : SurfaceView, IEventListener,  GestureDetector.IOnGestureListener, View.IOnClickListener
    {
        private readonly BackgammonGame game;
        private readonly GestureDetector gestureDetector;
        private bool first, firstSizeChanged, firstLoopRun;
        private bool stop;
        private TextView tvOpponentScore, tvTurnNumber;
        private TurnTimer doubleTimer;
        private Button btnReturn, btnReplay, btnDoubleScore, btnAcceptDouble, btnSurrender, btnBeaver;
        private MediaPlayer finishSound;
        private Dialog endDialog, doubleDialog;
        [System.Obsolete]
        private ProgressDialog pd;
        public Thread RunThread { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GameView"/> class.
        /// </summary>
        /// <param name="context">The context of the game view.</param>
        /// <param name="id">The ID of the game.</param>
        /// <param name="isHost">A boolean indicating whether the player is the host of the game.</param>
        public GameView(Context context, string id, bool isHost) : base(context)
        {
            InitViews((Activity)context);
            ImageView ivCharacter = ((Activity)context).FindViewById<ImageView>(Resource.Id.ivCharacter);
            TextView tvCharacterSpeech = ((Activity)context).FindViewById<TextView>(Resource.Id.tvCharacterSpeech);
            TextView tvTimeRemaining = ((Activity)context).FindViewById<TextView>(Resource.Id.tvTimeRemaining);
            TextView tvUserScore = ((Activity)context).FindViewById<TextView>(Resource.Id.tvUserScore);
            ivCharacter.SetOnClickListener(this);
            gestureDetector = new GestureDetector(context, this);
            game = new BackgammonGame(id, this, isHost, context, ivCharacter, tvCharacterSpeech, tvTimeRemaining, tvUserScore, btnDoubleScore);
            first = true;
            firstSizeChanged = true;
            stop = false;
            btnDoubleScore.Enabled = !isHost;
        }

        /// <summary>
        /// Initializes the views for the game view.
        /// </summary>
        /// <param name="activity">The activity context.</param>
        private void InitViews(Activity activity)
        {
            tvOpponentScore = activity.FindViewById<TextView>(Resource.Id.tvOpponentScore);
            tvTurnNumber = activity.FindViewById<TextView>(Resource.Id.tvTurnNumber);
            btnDoubleScore = activity.FindViewById<Button>(Resource.Id.btnDoubleScore);
            btnDoubleScore.SetOnClickListener(this);
            btnDoubleScore.Text += " (1)";
        }

        /// <summary>
        /// Draws the game view on the canvas, updating the state of the game.
        /// </summary>
        private void Draw()
        {
            Canvas canvas = null;
            if (firstLoopRun)
            {
                Looper.Prepare();
                firstLoopRun = false;
            }
            while (!stop)
            {
                try
                {
                    canvas = Holder.LockCanvas();
                    game.SetState(canvas);
                }
                catch (System.Exception e)
                {
                    Log.Debug("Err:", e.Message);
                }
                finally
                {
                    if (canvas != null && Holder.Surface.IsValid)
                        Holder.UnlockCanvasAndPost(canvas);
                }
            }
        }

        /// <summary>
        /// Handles the event triggered by changes in the Firestore database, handling information sent by the other player.
        /// </summary>
        /// <param name="obj">The object representing the document snapshot.</param>
        /// <param name="error">The exception, if any.</param>
        public void OnEvent(Java.Lang.Object obj, FirebaseFirestoreException error)
        {
            DocumentSnapshot ds = obj as DocumentSnapshot;
            if (first && ds.Contains(General.GUEST_NAME_FIELD))//כאשר 2 המשתמשים מחוברים למשחק
            {
                InitPlayers(ds);
                if (!ds.GetBoolean(General.DOUBLE_SCORE_ENABLED_FIELD).BooleanValue())
                    btnDoubleScore.Visibility = ViewStates.Gone;
                first = false;
            }
            if (stop)//כאשר המשחק נגמר
            {
                if (!ds.Exists())
                {
                    btnReplay.Enabled = false;
                    Toast.MakeText(Context, Context.GetString(Resource.String.opponent_left), ToastLength.Long).Show();
                }
                else if (ds.GetLong(General.REPLAY_FIELD).IntValue() == 2)
                {
                    StartReplay();
                }
            }
            else if (!first)
            {
                if (!ds.Exists())
                    GameFinished(true, true);
                else if (ds.GetBoolean(General.OPPONENT_TIME_RAN_OUT_FIELD).BooleanValue())
                    GameFinished(true, false, true);
                else if (ds.GetBoolean(General.DOUBLE_DECLINE_FIELD).BooleanValue())
                    GameFinished(true, false, false);
                else if (ds.GetBoolean(General.DOUBLE_ACCEPTED_FIELD).BooleanValue())
                    AcceptedDouble(ds.GetLong(General.CURRENT_PLAYER_FIELD).IntValue(),
                        ds.GetBoolean(General.DOUBLE_BEAVERED_FIELD).BooleanValue());
                else if (ds.GetBoolean(General.DOUBLE_REQUEST_FIELD).BooleanValue())
                    OpenDoubleResponseDialog(ds.GetLong(General.CURRENT_PLAYER_FIELD).IntValue(),
                        ds.GetBoolean(General.DOUBLE_BEAVERED_FIELD).BooleanValue());
                else
                {
                    game.SetTurn((StoneSpace.StoneColor)ds.GetLong(General.CURRENT_PLAYER_FIELD).IntValue(), ds);
                    UpdateGameData();
                }
            }
        }

        /// <summary>
        /// Multiply the stakes and resumes the game.
        /// </summary>
        /// <param name="playerColor">The color of the player currently playing</param>
        /// <param name="isBeaver">A boolean indicating whether the accepted double comes as response to a beaver.</param>
        private void AcceptedDouble(int playerColor, bool isBeaver)
        {
            if ((playerColor == (int)game.Current.PlayerColor && !isBeaver) || (playerColor != (int)game.Current.PlayerColor && isBeaver))
            {
                game.MultiplyStakes();
                btnDoubleScore.Text = Context.GetString(Resource.String.double_button) + $" ({game.CurrentStakes})";
#pragma warning disable CS0612 // Type or member is obsolete
                pd.Dismiss();
#pragma warning restore CS0612 // Type or member is obsolete
                game.Timer.Start();
            }
        }

        /// <summary>
        /// Opens the dialog for the player to choose a reponse for a double proposal.
        /// </summary>
        /// <param name="playerColor">The color of the currently playing player</param>
        /// <param name="isBeaver">A bolean indicatin whether the double proposal is a response to another double proposal</param>
        private void OpenDoubleResponseDialog(int playerColor, bool isBeaver)
        {
            const int DIALOG_TIME_MILIS = 30000;
            if ((playerColor == (int)game.Opponent.PlayerColor && !isBeaver) || (playerColor != (int)game.Opponent.PlayerColor && isBeaver))
            {
                if (isBeaver)
                {
                    game.MultiplyStakes();
#pragma warning disable CS0612 // Type or member is obsolete
                    pd.Dismiss();
#pragma warning restore CS0612 // Type or member is obsolete
                }
                if (!isBeaver && game.DoublePossible)
                    game.CanDouble = true;
                game.Timer.Cancel();
                doubleDialog = new Dialog(Context);
                doubleDialog.SetContentView(Resource.Layout.doubling_dialog);
                btnAcceptDouble = doubleDialog.FindViewById<Button>(Resource.Id.btnAcceptDouble);
                btnSurrender = doubleDialog.FindViewById<Button>(Resource.Id.btnSurrendered);
                btnBeaver = doubleDialog.FindViewById<Button>(Resource.Id.btnBeaver);
                btnAcceptDouble.SetOnClickListener(this);
                btnSurrender.SetOnClickListener(this);
                btnBeaver.SetOnClickListener(this);
                if (game.CurrentStakes * 4 > BackgammonGame.MAX_DOUBLE_VALUE || isBeaver)
                    btnBeaver.Enabled = false;
                TextView tvTimer = doubleDialog.FindViewById<TextView>(Resource.Id.tvTimer);
                doubleTimer = new TurnTimer(DIALOG_TIME_MILIS, General.MILIS_IN_SEC, tvTimer, this);
                doubleDialog.SetCancelable(false);
                doubleDialog.Show();
                doubleTimer.Start();
            }
        }

        /// <summary>
        /// Initiate a replay for the game.
        /// </summary>
        private void StartReplay()
        {
            finishSound.Stop();
            game.RestartGame();
            btnDoubleScore.Text = Context.GetString(Resource.String.double_button) + $" ({game.CurrentStakes})";
            tvTurnNumber.Text = game.TurnNumber.ToString();
            tvOpponentScore.Text = game.Opponent.Pip.ToString();
            endDialog.Dismiss();
            Toast.MakeText(Context, Context.GetString(Resource.String.replay), ToastLength.Long).Show();
            StartThread();

        }

        /// <summary>
        /// Initializes the players based on the Firestore document snapshot.
        /// </summary>
        /// <param name="ds">The Firestore document snapshot containing player information.</param>
        private void InitPlayers(DocumentSnapshot ds)
        {
            game.SetPlayers(ds.GetString(General.HOST_NAME_FIELD), ds.GetString(General.GUEST_NAME_FIELD));
        }

        /// <summary>
        /// Handles touch events on the game view.
        /// </summary>
        /// <param name="e">The MotionEvent representing the touch event.</param>
        /// <returns>True if the event is consumed, false otherwise.</returns>
        public override bool OnTouchEvent(MotionEvent e)
        {
            if (e.Action == MotionEventActions.Down)
                game.ScreenTouched(e);
            else if (e.Action == MotionEventActions.Move)
                game.MoveDice(e);
            else if (e.Action == MotionEventActions.Up)
                game.DiceDistance = 0;
            gestureDetector.OnTouchEvent(e);
            return true;
        }

        /// <summary>
        /// Updates the game data displayed on the screen.
        /// </summary>
        private void UpdateGameData()
        {
            tvOpponentScore.Text = game.Opponent.Pip.ToString();
            tvTurnNumber.Text = game.TurnNumber.ToString();
            if (game.Current.HasWon)
                GameFinished(true, false, false, true);
            else if (game.Opponent.HasWon)
                GameFinished(false, false, false, true);
        }

        /// <summary>
        /// Displays the game finished dialog indicating the result.
        /// </summary>
        /// <param name="won">True if the player won, false if the player lost.</param>
        /// <param name="opponentLeft">True if the opponent left the game, false otherwise.</param>
        /// <param name="timeRanOut">True if the timer ran out, false otherwise.</param>
        /// <param name="normalEnd">True if the game ended properly, false if it was some kind of technical win.</param>
        public void GameFinished(bool won, bool opponentLeft = false, bool timeRanOut = false, bool normalEnd = false)
        {
            string msg = string.Empty;
            stop = true;
            game.Timer.Cancel();
#pragma warning disable CS0612 // Type or member is obsolete
            if (pd != null && pd.IsShowing)
                pd.Dismiss();
#pragma warning restore CS0612 // Type or member is obsolete
            if (doubleDialog != null && doubleDialog.IsShowing)
                doubleDialog.Dismiss();
            if (opponentLeft)
                msg = Context.GetString(Resource.String.opponent_left);
            else if (timeRanOut)
                msg = Context.GetString(Resource.String.time_ran_out);
            else if (game.IsMars && normalEnd)
            {
                msg = Context.GetString(Resource.String.mars_toast);
                game.CurrentStakes *= 2;
            }
            if (msg != string.Empty)
                Toast.MakeText(Context, msg, ToastLength.Long).Show();
            if (won)
                game.Current.WinCount+=game.CurrentStakes;
            else
                game.Opponent.WinCount += game.CurrentStakes;
            endDialog = new Dialog(Context);
            int dialogView = won ? Resource.Layout.win_dialog : Resource.Layout.lose_dialog;
            int finishSoundId = won ? Resource.Raw.win_sound : Resource.Raw.crying_man;
            finishSound = MediaPlayer.Create(Context, finishSoundId);
            endDialog.SetContentView(dialogView);
            btnReturn = endDialog.FindViewById<Button>(Resource.Id.btnReturn);
            btnReplay = endDialog.FindViewById<Button>(Resource.Id.btnReplay);
            TextView tvWinCount = endDialog.FindViewById<TextView>(Resource.Id.tvWinRatio);
            tvWinCount.Text = game.WinRatio;
            btnReturn.SetOnClickListener(this);
            btnReplay.SetOnClickListener(this);
            btnReplay.Enabled = !opponentLeft;
            endDialog.SetCancelable(false);
            endDialog.Show();
            finishSound.Start();
        }

        /// <summary>
        /// Stops the game and displays that the timer an out.
        /// </summary>
        public void TimeRanOut()
        {
            stop = true;
            game.TimeRanOut();
            GameFinished(false, false, true);
        }

        /// <summary>
        /// Called when the size of the view has changed.
        /// </summary>
        /// <param name="w">The new width of the view.</param>
        /// <param name="h">The new height of the view.</param>
        /// <param name="oldw">The old width of the view.</param>
        /// <param name="oldh">The old height of the view.</param>
        protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
        {
            if (firstSizeChanged)
            {
                firstSizeChanged = false;
                game.Initialize(w, h);
                StartThread();
            }
            base.OnSizeChanged(w, h, oldw, oldh);
        }

        /// <summary>
        /// Not in use.
        /// </summary>
        /// <param name="e"></param>
        /// <returns>false</returns>
        public bool OnDown(MotionEvent e) => false;

        /// <summary>
        /// Not in use
        /// </summary>
        /// <param name="e1"></param>
        /// <param name="e2"></param>
        /// <param name="velocityX"></param>
        /// <param name="velocityY"></param>
        /// <returns>false</returns>
        public bool OnFling(MotionEvent e1, MotionEvent e2, float velocityX, float velocityY) => false;

        /// <summary>
        /// Not in use.
        /// </summary>
        /// <param name="e"></param>
        public void OnLongPress(MotionEvent e) { }

        /// <summary>
        /// Called when a scroll gesture is detected, changing the position of the game dice.
        /// </summary>
        /// <param name="e1">Not in use.</param>
        /// <param name="e2">Not in use.</param>
        /// <param name="distanceX">The distance along the X axis that has been scrolled since the last call to OnScroll.</param>
        /// <param name="distanceY">The distance along the Y axis that has been scrolled since the last call to OnScroll.</param>
        /// <returns>Always returns true.</returns>
        public bool OnScroll(MotionEvent e1, MotionEvent e2, float distanceX, float distanceY)
        {
            if (game.CurrState == BackgammonGame.States.RollDice)
            {
                double distance = Math.Sqrt(Math.Pow(Math.Abs(distanceX), 2) + Math.Pow(Math.Abs(distanceY), 2));
                game.DiceDistance += (float)distance;
                if (game.ThrewDice)
                {
                    btnDoubleScore.Enabled = false;
                    game.RollDice();
                }
            }
            return true;
        }
       
        /// <summary>
        /// Not in use.
        /// </summary>
        /// <param name="e"></param>
        public void OnShowPress(MotionEvent e) { }

        /// <summary>
        /// Not in use.
        /// </summary>
        /// <param name="e"></param>
        /// <returns>false</returns>
        public bool OnSingleTapUp(MotionEvent e) => false;

        /// <summary>
        /// Called when a view has been clicked.
        /// </summary>
        /// <param name="v">The view that was clicked.</param>
        [System.Obsolete]
        public void OnClick(View v)
        {
            if (v == btnReturn)
            {
                CloseGame();
                finishSound.Stop();
                ((Activity)Context).Finish();
            }
            else if (v == btnReplay)
            {
                btnReplay.Enabled = false;
                game.AskForReplay();
            }
            else if (v == btnDoubleScore)
                RequestScoreDouble(false);
            else if (v == btnAcceptDouble)
                AcceptDouble();
            else if (v == btnSurrender)
                DeclineDouble();
            else if (v == btnBeaver)
                Beaver();
            else
                game.MuteSpeech();
        }

        /// <summary>
        /// Accepts the double and asks the opponent to double again.
        /// </summary>
        private void Beaver()
        {
            StopDoublingDialog();
            game.MultiplyStakes();
#pragma warning disable CS0612 // Type or member is obsolete
            RequestScoreDouble(true);
#pragma warning restore CS0612 // Type or member is obsolete
        }

        /// <summary>
        /// Decline the score double and finish the game.
        /// </summary>
        private void DeclineDouble()
        {
            StopDoublingDialog();
            GameFinished(false);
            game.DeclinedDouble();
        }

        /// <summary>
        /// Double the score,send to the opponent that his proposal has been accepted and resume the game.
        /// </summary>
        private void AcceptDouble()
        {
            StopDoublingDialog();
            game.MultiplyStakes();
            btnDoubleScore.Text = Context.GetString(Resource.String.double_button) + $" ({game.CurrentStakes})";
            game.AcceptDouble();
            game.Timer.Start();
        }

        /// <summary>
        /// Closes the doubling dialog.
        /// </summary>
        private void StopDoublingDialog()
        {
            doubleTimer.Cancel();
            doubleDialog.Dismiss();
        }

        /// <summary>
        /// Pause the game and send to the opponent a double proposal.
        /// </summary>
        /// <param name="isBeaver">A boolean indicating whether this proposal is a response to the opponent's proposal</param>
        [System.Obsolete]
        private void RequestScoreDouble(bool isBeaver)
        {
            btnDoubleScore.Enabled = false;
            game.CanDouble = isBeaver;
            game.Timer.Cancel();
            pd = new ProgressDialog(Context);
            pd.SetCancelable(false);
            pd.SetTitle(Context.GetString(Resource.String.waiting_for_opponent));
            pd.SetProgressStyle(ProgressDialogStyle.Spinner);
            pd.Show();
            game.RequestDouble(isBeaver);
        }

        /// <summary>
        /// Closes the game, stopping the drawing thread and removing listeners.
        /// </summary>
        public void CloseGame()
        {
            stop = true;
            game?.RemoveListener();
            game?.DeleteDocument();
        }

        /// <summary>
        /// Starts the drawing thread.
        /// </summary>
        public void StartThread()
        {
            stop = false;
            firstLoopRun = true;
            ThreadStart ts = new ThreadStart(Draw);
            RunThread = new Thread(ts);
            RunThread.Start(); 
        }
    }
}