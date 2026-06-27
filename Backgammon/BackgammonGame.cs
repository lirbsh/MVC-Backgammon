using Android.App;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Firebase.Firestore;
using System.Collections.Generic;
using System.Threading;

namespace Backgammon
{
    /// <summary>
    /// Represents a backgammon game and handles the processes of the game.
    /// </summary>
    public class BackgammonGame : Game
    {
        public enum States
        {
            ChoosingStone,
            ChoosingStation,
            RollDice,
            RollingDice,
            OpponentTurn,
            Animation,
            OpponentDice
        }
        private const int TURN_TIME_MILIS = 120000, TICK_INTERVAL_MILIS = 1000;
        public const int MAX_DOUBLE_VALUE = 64;
        private bool movedTurn;
        private readonly Context context;
        private bool animationValueChanger;
        private int stonesCaptured;
        private readonly Board board;
        private bool isHost;
        private readonly TextView tvUserScore;
        private readonly Dice dice;
        private readonly Button btnDoubleScore;
        private readonly FirebaseData fbd;
        private Bitmap boardBitmap;
        private readonly GameCharacter character;
        private bool firstTurn;
        private readonly IListenerRegistration listener;
        public States CurrState { get; private set; }
        public Player Current { get; private set; }
        public float DiceDistance { get; set; }
        public Player Opponent { get; private set; }
        public int TurnNumber { get; private set; }
        public int CurrentStakes { get; set; }
        public bool CanDouble { get; set; }
        public  TurnTimer Timer { get; }
        public string WinRatio => context.GetString(Resource.String.user_wins_display) + Current.WinCount +
            context.GetString(Resource.String.colon) + Opponent.WinCount + context.GetString(Resource.String.opponent_wins_display);
        public bool DoublePossible => CurrentStakes != MAX_DOUBLE_VALUE;
        public bool ThrewDice
        {
            get
            {
                return DiceDistance >= Dice.DICE_DISTANCE;
            }
        }
        public bool IsMars => !Current.HasRemovedStone || !Opponent.HasRemovedStone;
        private string Title
        {
            get
            {
                string title = Current.Name + (isHost ? context.GetString(Resource.String.black) : context.GetString(Resource.String.white));
                title += Application.Context.GetString(Resource.String.vs); 
                title+= Opponent.Name + (!isHost ? context.GetString(Resource.String.black) : context.GetString(Resource.String.white));
                title += Application.Context.GetString(Resource.String.starting_player);
                title += Current.PlayerColor != StoneSpace.StoneColor.Black ? Current.Name : Opponent.Name;
                return title;
            }
        }
        private IDictionary<string, Java.Lang.Object> NextTurnData
        {
            get
            {
                IDictionary<string, Java.Lang.Object> data = new Dictionary<string, Java.Lang.Object>
                {
                    { General.CURRENT_PLAYER_FIELD, (int)Opponent.PlayerColor },
                    {General.CURRENT_STATE_FIELD, (int)States.ChoosingStone },
                    {General.DOUBLE_ACCEPTED_FIELD, false }
                };
                return data;
            }
        }
        private IDictionary<string, Java.Lang.Object> AnimationData
        {
            get
            {
                IDictionary<string, Java.Lang.Object> data = new Dictionary<string, Java.Lang.Object>
                {
                    { General.LAST_MOVES_FIELD, board.Moves },
                    {General.CURRENT_STATE_FIELD, (int)States.Animation },
                    {General.ANIMATION_VALUE_FIELD, !animationValueChanger },
                    {General.DOUBLE_ACCEPTED_FIELD, false }
                };
                return data;
            }
        }

        /// <summary>
        /// Initializes the dimensions of the game and sets up the initial state.
        /// </summary>
        /// <param name="width">The width of the game area.</param>
        /// <param name="height">The height of the game area.</param>
        public void Initialize(int width, int height)
        {
            Dimensions.SetDimensions(width, height);
            boardBitmap = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888);
            Canvas canvas = new Canvas(boardBitmap);
            board.Draw(canvas);
            board.StartPosition(isHost);
        }

        /// <summary>
        /// Sets the state of the game, moves the game forward and updates the canvas accordingly.
        /// </summary>
        /// <param name="canvas">The canvas to draw the game state on.</param>
        public void SetState(Canvas canvas)
        {
            canvas.DrawBitmap(boardBitmap, 0, 0, null);//ציור הלוח הריק על הקנבס
            board.DrawState(canvas);//ציור כל הכלים על הלוח, וכל הסימונים אשר מראים לשחקן את המהלכים האפשריים שלו
            dice.Draw(canvas);
            if (CurrState == States.RollingDice && dice.Roll())//התנאי בודק האם השחקן הגריל את הקוביה וכעת אנימציית ההגרלה הסתיימה
            {
                CheckMoves();//בדיקה האם יש למשתמש מהלכים אפשריים
            }
            else if (CurrState == States.OpponentDice && dice.Roll())//בדיקה האם היריב הגריל קובייה וכעת האנימציה של ההגרלה הסתיימה
            {
                CurrState = States.OpponentTurn; //החזרת המצב של המשחק מאנימציה של קוביית היריב לתור של היריב
                if (movedTurn)//בודק האם בזמן האנימציה היריב העביר את התור לשחקן בשל חוסר מהלכים אפשריים
                {
                    string text = context.GetString(Resource.String.opponent_dice) + dice.DiceValue[(int)Dice.Die.Left] +
                         General.SPACE + dice.DiceValue[(int)Dice.Die.Right] +
                        context.GetString(Resource.String.opponent_no_moves);//הודעה שליריב לא היו מהלכים אפשריים
                    Toast.MakeText(context, text, ToastLength.Long).Show();
                    CurrentTurn();//העברת התור לשחקן הנוכחי
                }
            }
            if (CurrState == States.ChoosingStone || CurrState == States.ChoosingStation)//האם היריב צריך לבצע מהלך מסוים
                board.ShowAvailableActions(canvas, CurrState, Current.PlayerColor);//ציור הסימון של המהלכים האפשררים על הקנבס
        }

        /// <summary>
        /// Check the available moves on the board and advance the state of the game.
        /// </summary>
        private void CheckMoves()
        {
            if (stonesCaptured > 0)
            {
                if (!board.FreeingSpace(dice.DiceValue, Current.PlayerColor))
                    AdvanceTurn(true);
                else
                    CurrState = States.ChoosingStone;
            }
            else if (!board.CheckAvailableStones(dice.DiceValue, Current.PlayerColor))
                AdvanceTurn(true);
            else
                CurrState = States.ChoosingStone;
            dice.MoveToBoardCenter();
            if (dice.IsDouble)
                character.Double();
        }



        /// <summary>
        /// Advances the turn to the opponent, optionally displaying a message if there are no available moves.
        /// </summary>
        /// <param name="noMoves">A boolean value indicating if there are no available moves.</param>
        private void AdvanceTurn(bool noMoves = false)
        {
            if (noMoves)
                Toast.MakeText(context, context.Resources.GetString(Resource.String.no_moves), ToastLength.Long).Show();
            movedTurn = false;
            CurrState = States.OpponentTurn;
            fbd.UpdateDocument(General.GAMES_COLLECTION, Id, NextTurnData);
            Timer.RestartTimer();
            btnDoubleScore.Enabled = false;
        }

        /// <summary>
        /// Handles touch events on the screen according to the current game state.
        /// </summary>
        /// <param name="e">The MotionEvent representing the touch event.</param>
        public void ScreenTouched(MotionEvent e)
        {
            switch (CurrState)
            {
                case States.ChoosingStone:
                    if (stonesCaptured == 0)
                        ChooseStone(e);
                    else
                        AttemptFreeing(e);
                    break;
                case States.ChoosingStation:
                    ChooseStation(e);
                    break;
            }
        }

        /// <summary>
        /// Attempts to free captured stones if the touch event is on a valid position.
        /// </summary>
        /// <param name="e">The MotionEvent representing the touch event.</param>
        private void AttemptFreeing(MotionEvent e)
        {
            if (board.CheckCapturedTouch(e, Current.PlayerColor))
                CurrState = States.ChoosingStation;
        }

        /// <summary>
        /// Handles the player's choice of station for a stone and initiates the animation if a valid station is chosen.
        /// </summary>
        /// <param name="e">The MotionEvent representing the touch event.</param>
        private void ChooseStation(MotionEvent e)
        {
            float x = e.GetX(), y = e.GetY();
            if (board.CheckStationTouch(x, y, dice.DiceValue))
            {
                board.ClearHighlight();
                CurrState = States.Animation;
                fbd.UpdateDocument(General.GAMES_COLLECTION, Id, AnimationData);
                ThreadStart ts = new ThreadStart(MoveStone);
                Thread thread = new Thread(ts);
                thread.Start();
            }
            else if (stonesCaptured == 0)
            {
                board.CanceledMove();
                CurrState = States.ChoosingStone;
            }
        }

        /// <summary>
        /// Initiates the animation sequence for the player's move, updating the game state accordingly.
        /// </summary>
        private void MoveStone()
        {
            Looper.Prepare();
            character.NormalMove();
            if (board.IsRemovingStone)
            {
                board.MoveStoneOut();
                Current.Score++;
                board.StonesLeft--;
                if (Current.HasWon)
                    dice.DiceValue.Clear();
            }
            else
            {
                board.Move(Current.PlayerColor, stonesCaptured > 0);
                if (stonesCaptured > 0)
                    stonesCaptured--;
            }
            if (dice.DiceValue.Count == 0 || (stonesCaptured == 0 && !board.CheckAvailableStones(dice.DiceValue, Current.PlayerColor))
                || (stonesCaptured > 0 && !board.FreeingSpace(dice.DiceValue, Current.PlayerColor)))
            {
                AdvanceTurn(dice.DiceValue.Count != 0);
            }
            else
                CurrState = States.ChoosingStone;
            Current.Pip = board.GetPip(Current.PlayerColor, false);
            (context as Activity).RunOnUiThread(() => {tvUserScore.Text = Current.Pip.ToString();});
        }

        /// <summary>
        /// Handles the player's choice of stone to move and transitions to the state of choosing a station if a valid stone is selected.
        /// </summary>
        /// <param name="e">The MotionEvent representing the touch event.</param>
        private void ChooseStone(MotionEvent e)
        {
            board.Moves.Clear();
            float x = e.GetX(), y = e.GetY();
            if (board.CheckStationTouch(x, y))
            {
                CurrState = States.ChoosingStation;
                board.ShowMove();
            }
        }

        /// <summary>
        /// Initializes a new instance of the BackgammonGame class with the specified parameters.
        /// </summary>
        /// <param name="id">The ID of the game.</param>
        /// <param name="gv">The GameView associated with the game.</param>
        /// <param name="isHost">A boolean indicating whether the local player is the host.</param>
        /// <param name="context">The Context of the game activity.</param>
        /// <param name="ivCharacter">The ImageView representing the game character.</param>
        /// <param name="tvCharacterSpeech">The TextView displaying the game character's speech.</param>
        /// <param name="tvTimeRemaining">The TextView displaying the remaining time for the current turn.</param>
        /// <param name="tvUserScore">The TextView displaying the current player's score.</param>
        /// <param name="btnDoubleScore">The Button for doubling the score</param>
        public BackgammonGame(string id, GameView gv, bool isHost, Context context, ImageView ivCharacter,
            TextView tvCharacterSpeech, TextView tvTimeRemaining, TextView tvUserScore, Button btnDoubleScore)
        {
            Id = id;
            board = new Board();
            CurrState = States.OpponentTurn;
            this.isHost = isHost;
            fbd = new FirebaseData();
            character = new GameCharacter(ivCharacter, tvCharacterSpeech, (Activity)context);
            dice = new Dice((Activity)context);
            stonesCaptured = 0;
            TurnNumber = 0;
            this.context = context;
            Timer = new TurnTimer(TURN_TIME_MILIS, TICK_INTERVAL_MILIS, tvTimeRemaining, gv);
            firstTurn = !isHost;
            this.tvUserScore = tvUserScore;
            CurrentStakes = 1;
            CanDouble = true;
            this.btnDoubleScore = btnDoubleScore;
            listener = fbd.AddSnapshotListener(gv, General.GAMES_COLLECTION, id);
        }

        /// <summary>
        /// Sets up the players for the backgammon game with their respective colors and names, initializes game components, and starts the game timer.
        /// </summary>
        /// <param name="hostName">The name of the host player.</param>
        /// <param name="guestName">The name of the guest player.</param>
        public void SetPlayers(string hostName, string guestName)
        {
            StoneSpace.StoneColor currColor, oppColor;
            string currName, oppName;
            currColor = isHost ? StoneSpace.StoneColor.Black : StoneSpace.StoneColor.White;
            oppColor = !isHost ? StoneSpace.StoneColor.Black : StoneSpace.StoneColor.White;
            currName = isHost ? hostName : guestName;
            oppName = !isHost ? hostName : guestName;
            Timer.IsPlaying = isHost;
            Current = new Player(currName, currColor);
            Opponent = new Player(oppName, oppColor);
            tvUserScore.Text = Current.Pip.ToString();
            character.GameStart(Title);
            if (isHost)
                Timer.RestartTimer();
        }

        /// <summary>
        /// Initiates the current turn, updating the game state accordingly.
        /// </summary>
        public void CurrentTurn()
        {
           
            if (CurrState == States.OpponentTurn)
            {
                TurnNumber++;
                CurrState = States.RollDice;
                movedTurn = true;
                dice.EnableDice();
                Timer.RestartTimer();
                if (firstTurn)
                    firstTurn = false;
                else
                    character.TurnStart();
                if (CanDouble)
                    btnDoubleScore.Enabled = true;
            }
            else if (CurrState == States.OpponentDice)
                movedTurn = true;
        }

        /// <summary>
        /// Handles the opponent's turn based on the provided document snapshot.
        /// </summary>
        /// <param name="ds">The document snapshot containing the opponent's turn data.</param>
        public void OpponentTurn(DocumentSnapshot ds)
        {
            if (ds.GetLong(General.CURRENT_STATE_FIELD).IntValue() == (int)States.Animation)
            {
                JavaList moves = ds.Get(General.LAST_MOVES_FIELD) as JavaList;
                if (int.Parse(moves[1].ToString()) == Board.REMOVE_STONE)
                {
                    board.LoadAnimation(moves);
                    Opponent.Score++;
                }
                else if (board.LoadAnimation(moves, Opponent.PlayerColor))
                {
                    stonesCaptured++;
                    character.Captured();
                }
                Opponent.Pip = board.GetPip(Opponent.PlayerColor, true);
            }
            else if (ds.GetLong(General.CURRENT_STATE_FIELD).IntValue() == (int)States.RollingDice)
            {
                dice.LoadOpponentRoll((JavaList)ds.Get(General.LAST_DICE_ROLL_FIELD));
                CurrState = States.OpponentDice;
            }
            else
                dice.MoveToBoardCenter();
        }

        /// <summary>
        /// Sets the turn based on the current player's stone color and the provided document snapshot.
        /// </summary>
        /// <param name="currentColor">The stone color of the current player.</param>
        /// <param name="ds">The document snapshot containing the game state data.</param>
        public void SetTurn(StoneSpace.StoneColor currentColor, DocumentSnapshot ds)
        {
            if (currentColor == Current.PlayerColor)
                CurrentTurn();
            else
                OpponentTurn(ds);
            animationValueChanger = ds.GetBoolean(General.ANIMATION_VALUE_FIELD).BooleanValue();
        }

        /// <summary>
        /// Moves the dice to the specified position based on the MotionEvent.
        /// </summary>
        /// <param name="e">The MotionEvent containing the touch coordinates.</param>
        public void MoveDice(MotionEvent e)
        {
            if (CurrState == States.RollingDice || CurrState == States.RollDice)
            {
                dice.X = e.GetX();
                dice.Y = e.GetY();
                dice.ChangePosition();
            }
        }

        /// <summary>
        /// Rolls the dice to generate new numbers and updates the game state accordingly.
        /// </summary>
        public void RollDice()
        {
            DiceDistance = 0;
            dice.GenerateNumbers();
            fbd.UpdateDocument(General.GAMES_COLLECTION, Id, dice.DiceData);
            CurrState = States.RollingDice;
        }

        /// <summary>
        /// Removes the Firebase snapshot listener and cancels the turn timer.
        /// </summary>
        public void RemoveListener()
        {
            listener?.Remove();
            Timer?.Cancel();
        }

        /// <summary>
        /// Toggles the speech muting status of the game character.
        /// </summary>
        public void MuteSpeech()
        {
            character.IsMuted = !character.IsMuted;
        }

        /// <summary>
        /// Sends a request to replay to the opponent.
        /// </summary>
        public void AskForReplay()
        {
            fbd.IncrementField(General.GAMES_COLLECTION, Id, General.REPLAY_FIELD, 1);
        }

        /// <summary>
        /// Prepares the game for a replay.
        /// </summary>
        public void RestartGame()
        {
            board.ClearHighlight();
            CurrentStakes = 1;
            (Current.PlayerColor, Opponent.PlayerColor) = (Opponent.PlayerColor, Current.PlayerColor);
            isHost = !isHost;
            movedTurn = false;
            Current.InitData();
            Opponent.InitData();
            Timer.IsPlaying = !isHost;
            stonesCaptured = 0;
            TurnNumber = 0;
            CanDouble = true;
            tvUserScore.Text = Current.Pip.ToString();
            board.RebuildBoard(isHost);
            CurrState = !isHost ? States.RollDice : States.OpponentTurn;
            if (isHost)
                dice.MoveToBoardCenter();
            else
                dice.EnableDice();
            btnDoubleScore.Enabled = !isHost;
            IDictionary<string, Java.Lang.Object> data = new Dictionary<string, Java.Lang.Object>()
            {
                {General.CURRENT_STATE_FIELD, (int)States.ChoosingStone },
                {General.CURRENT_PLAYER_FIELD, (int)StoneSpace.StoneColor.White },
                {General.REPLAY_FIELD, 0 },
                {General.OPPONENT_TIME_RAN_OUT_FIELD, false },
                {General.DOUBLE_REQUEST_FIELD, false },
                {General.DOUBLE_ACCEPTED_FIELD, false },
                {General.DOUBLE_DECLINE_FIELD, false }
            };
            fbd.UpdateDocument(General.GAMES_COLLECTION, Id, data);
            Timer.Start();
            if (!isHost)
                character.TurnStart();
        }

        /// <summary>
        /// Sends the opponent the the time of the current user's turn ran out.
        /// </summary>
        public void TimeRanOut()
        {
            fbd.UpdateDocument(General.GAMES_COLLECTION, Id, General.OPPONENT_TIME_RAN_OUT_FIELD, true);
        }

        /// <summary>
        /// Send to the opponent a request to double the stakes.
        /// </summary>
        public void RequestDouble(bool isBeaver)
        {
            IDictionary<string, Java.Lang.Object> data = new Dictionary<string, Java.Lang.Object>()
            {
                {General.DOUBLE_REQUEST_FIELD, true },
                {General.DOUBLE_BEAVERED_FIELD, isBeaver }
            };
            fbd.UpdateDocument(General.GAMES_COLLECTION, Id, data);
        }

        /// <summary>
        /// Send to the opponent that the double request was accepted.
        /// </summary>
        public void AcceptDouble()
        {
            IDictionary<string, Java.Lang.Object> data = new Dictionary<string, Java.Lang.Object>()
            {
                {General.DOUBLE_REQUEST_FIELD, false },
                {General.DOUBLE_ACCEPTED_FIELD, true }
            };
            fbd.UpdateDocument(General.GAMES_COLLECTION, Id, data);
        }

        /// <summary>
        /// Send to the opponent that the doubling request was declined.
        /// </summary>
        public void DeclinedDouble()
        {
            fbd.UpdateDocument(General.GAMES_COLLECTION, Id, General.DOUBLE_DECLINE_FIELD, true);
        }

        /// <summary>
        /// Double the stakes of the game.
        /// </summary>
        public void MultiplyStakes()
        {
            CurrentStakes *= 2;
        }
    }
}