using Android.App;
using Android.Graphics;
using Android.Runtime;
using Thread = System.Threading.Thread;
using Math = System.Math;
using static Backgammon.StoneSpace;
using Android.Views;

namespace Backgammon
{
    /// <summary>
    /// Represents the backgammon board handling player moves and animations.
    /// </summary>
    public class Board : Shape
    {
        private enum MoveType
        {
            OnlyDice1, OnlyDice2, BothDice, Dice2To1, Dice1To2
        }
        public const int STATIONS_NUMBER = 24, BOARD_OUTLINE = 65, ANIMATION_MOVEMENT_COUNT = 75, LINE_WIDTH = 5, CAPTURED_SPACE_DISTANCE = 100, FREEING_STONE = -1, REMOVE_STONE = -2, BASE_INDEX = 5,
            AMOUNT_OF_STONES = 15;
        private const int TWO_STONES = 2, THREE_STONES = 3, FIVE_STONES = 5, ANIMATION_SLEEP = 10;
        private const float EXIT_HIGHLIGHT_WIDTH_MULT = 1.5f;
        private readonly Station[] stations;
        private int fromIndex;
        private int toIndex;
        private readonly StoneSpace animationStone1;
        private readonly StoneSpace animationStone2;
        private StoneSpace capturedSpaceWhite;
        private StoneSpace capturedSpaceBlack;
        private bool isAnimationRunning;
        private bool isCapturing;
        private MoveHighlight exitHighlight;
        private MoveHighlight currHighlight;
        public int StonesLeft { get; set; }
        public JavaList<int> Moves { get; }
        public bool IsRemovingStone => toIndex == REMOVE_STONE;

        /// <summary>
        /// Initializes a new instance of the Board class.
        /// </summary>
        public Board()
        {
            Bitmap boardTexture, outlineTexture;
            BitmapShader boardShader, outlineShader;
            boardTexture = BitmapFactory.DecodeResource(Application.Context.Resources, Resource.Drawable.board);
            outlineTexture = BitmapFactory.DecodeResource(Application.Context.Resources, Resource.Drawable.board_outline);
            boardShader = new BitmapShader(boardTexture, Shader.TileMode.Repeat, Shader.TileMode.Repeat);
            outlineShader = new BitmapShader(outlineTexture, Shader.TileMode.Repeat, Shader.TileMode.Repeat);
            Paint = new Paint();
            OutlinePaint = new Paint();
            Paint.SetShader(boardShader);
            OutlinePaint.SetShader(outlineShader);
            stations = new Station[STATIONS_NUMBER];
            isAnimationRunning = false;
            Moves = new JavaList<int>();
            currHighlight = null;
            StonesLeft = AMOUNT_OF_STONES;
            animationStone1 = new StoneSpace()
            {
                StoneNum = 1
            };
            animationStone2 = new StoneSpace()
            {
                StoneNum = 1
            };
        }

        /// <summary>
        /// Draws the game board on the canvas.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the board.</param>
        public override void Draw(Canvas canvas)
        {
            OutlinePaint.StrokeWidth = Dimensions.StationWidth;
            canvas.DrawRect(0, 0, Dimensions.ScreenWidth, Dimensions.ScreenHeight + BOARD_OUTLINE, OutlinePaint);
            canvas.DrawRect(BOARD_OUTLINE, BOARD_OUTLINE, Dimensions.BoardWidth + BOARD_OUTLINE, Dimensions.BoardHeight
                + BOARD_OUTLINE, Paint);
            canvas.DrawLine(Dimensions.ScreenWidth / 2, 0, Dimensions.ScreenWidth / 2, Dimensions.ScreenHeight, OutlinePaint);
            canvas.DrawLine(Dimensions.ScreenWidth / 2, 0, Dimensions.ScreenWidth / 2, Dimensions.ScreenHeight, new Paint { StrokeWidth = LINE_WIDTH });
            SetStations(canvas);
        }

        /// <summary>
        /// Sets up the stations on the board.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the stations.</param>
        private void SetStations(Canvas canvas)
        {
            float currX = Dimensions.ScreenWidth - BOARD_OUTLINE - Dimensions.StationWidth,
                topY = BOARD_OUTLINE, bottomY = Dimensions.BoardHeight + BOARD_OUTLINE;
            Paint paint1 = new Paint()
            {
                Color = Color.DarkRed
            };
            Paint paint2 = new Paint()
            {
                Color = Color.Black
            };
            Paint fromHighlightPaint = new Paint()
            {
                Color = Color.Yellow
            };
            Paint toHighlightPaint = new Paint()
            {
                Color = Color.Green
            };
            Paint bottom, top;
            for (int i = 0; i < STATIONS_NUMBER / 2; i++)
            {
                if (i == BASE_INDEX + 1)
                    currX -= Dimensions.StationWidth;
                top = i % 2 == 0 ? paint1 : paint2;
                bottom = i % 2 == 0 ? paint2 : paint1;
                stations[i] = new Station(currX, bottomY, bottom, false, Paint, fromHighlightPaint, toHighlightPaint);
                stations[STATIONS_NUMBER - 1 - i] = new Station(currX, topY, top, true, Paint, fromHighlightPaint, toHighlightPaint);
                currX -= Dimensions.StationWidth;
            }
            foreach (Station s in stations)
                s.Draw(canvas);
            exitHighlight = new MoveHighlight(Dimensions.BoardWidth + BOARD_OUTLINE * EXIT_HIGHLIGHT_WIDTH_MULT, Dimensions.ScreenHeight / 2, OutlinePaint, toHighlightPaint);
        }

        /// <summary>
        /// Sets the initial position of stones on the board.
        /// </summary>
        /// <param name="isHost">Specifies if the player is the host.</param>
        public void StartPosition(bool isHost)
        {
            StoneColor upper = isHost ? StoneColor.Black : StoneColor.White;
            StoneColor down = !isHost ? StoneColor.Black : StoneColor.White;
            stations[0].InitStation(TWO_STONES, down);
            stations[5].InitStation(FIVE_STONES, upper);
            stations[7].InitStation(THREE_STONES, upper);
            stations[11].InitStation(FIVE_STONES, down);
            stations[12].InitStation(FIVE_STONES, upper);
            stations[16].InitStation(THREE_STONES, down);
            stations[18].InitStation(FIVE_STONES, down);
            stations[23].InitStation(TWO_STONES, upper);
            float blackY = upper == StoneColor.Black ? Dimensions.BoardHeight / 2 - CAPTURED_SPACE_DISTANCE : Dimensions.BoardHeight / 2 + CAPTURED_SPACE_DISTANCE;
            float whiteY = upper == StoneColor.White? Dimensions.BoardHeight / 2 - CAPTURED_SPACE_DISTANCE : Dimensions.BoardHeight / 2 + CAPTURED_SPACE_DISTANCE;
            capturedSpaceBlack = new StoneSpace(Dimensions.ScreenWidth / 2, blackY)
            {
                Paint = Dimensions.BlackText
            };
            capturedSpaceBlack.Highlight = new MoveHighlight(capturedSpaceBlack.X, capturedSpaceBlack.Y , new Paint() { Color = Color.Black }, new Paint() { Color = Color.Orange} );
            capturedSpaceWhite = new StoneSpace(Dimensions.ScreenWidth / 2, whiteY)
            {
                Paint = Dimensions.WhiteText,
            };
            capturedSpaceWhite.Highlight = new MoveHighlight(capturedSpaceWhite.X, capturedSpaceWhite.Y, new Paint() { Color = Color.White }, new Paint() { Color= Color.Orange });                     
        }

        /// <summary>
        /// Draws the current state of the board.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the state.</param>
        public void DrawState(Canvas canvas)
        {
            foreach (Station s in stations)
                s.DrawStones(canvas);
            if (isAnimationRunning)
            {
                animationStone1.Draw(canvas);
                if (isCapturing)
                    animationStone2.Draw(canvas);
            }
            capturedSpaceBlack.Draw(canvas);
            capturedSpaceWhite.Draw(canvas);
            currHighlight?.Draw(canvas);
        }

        /// <summary>
        /// Checks if a station is touched on the board.
        /// </summary>
        /// <param name="x">The x-coordinate of the touch.</param>
        /// <param name="y">The y-coordinate of the touch.</param>
        /// <param name="diceValue">The value of the dice for the move.</param>
        /// <returns>True if a station is touched, otherwise false.</returns>
        public bool CheckStationTouch(float x, float y, JavaList<int> diceValue = null)
        {
            bool found = false, removing = false;
            int i;
            if (currHighlight != null)
            {
                found = CheckRemoveStoneTouch(x);
                removing = found;
            }
            for (i = 0; i < stations.Length && !found; i++)
            {
                if (stations[i].IsStationTouched(x, y))
                {
                    if (diceValue is null)
                    {
                        if (stations[i].IsAvailableFrom)
                            found = true;
                    }
                    else if (stations[i].IsAvailableTo)
                        found = true;
                }
            }
            if (found)
            {
                if (diceValue is null)
                    fromIndex = i - 1;
                else 
                {
                    int removeValue;
                    if (!removing)
                    {
                        toIndex = i - 1;
                        if (fromIndex == FREEING_STONE)
                        {
                            if (toIndex - 1 > BASE_INDEX + 1)
                                removeValue = stations.Length - toIndex;
                            else
                                removeValue = toIndex + 1;
                        }
                        else
                            removeValue = Math.Abs(toIndex - fromIndex);
                    }
                    else
                    {
                        toIndex = REMOVE_STONE;
                        i = REMOVE_STONE + 1;
                        removeValue = FindDiceValueToRemove(diceValue);
                    }
                    diceValue.Remove(removeValue);
                }
                Moves.Add(i - 1);
            }
            return found;
        }

        /// <summary>
        /// Finds the dice value to remove based on the current move.
        /// </summary>
        /// <param name="diceValue">The list of available dice values.</param>
        /// <returns>The value of the dice to remove.</returns>
        private int FindDiceValueToRemove(JavaList<int> diceValue)
        {
            int i, removeValue;
            bool foundValue = false;
            for (i = 0; i < diceValue.Count && !foundValue; i++)
            {
                if (fromIndex - diceValue[i] == -1 || fromIndex + diceValue[i] == STATIONS_NUMBER)
                    foundValue = true;
            }
            if (diceValue.Count > 1)
                removeValue = foundValue ? diceValue[i - 1] : Math.Max(diceValue[0], diceValue[1]);
            else
                removeValue = diceValue[0];
            return removeValue;
        }

        /// <summary>
        /// Clears the highlight from all stations.
        /// </summary>
        public void ClearHighlight()
        {
            foreach (Station s in stations)
            {
                s.IsAvailableTo = false;
                s.IsAvailableFrom = false;
            }
            currHighlight = null;
        }

        /// <summary>
        /// Cancels the current move by clearing the destenation stations highlight highlights.
        /// </summary>
        public void CanceledMove()
        {
            foreach (Station s in stations)
                s.IsAvailableTo = false;
            currHighlight = null;
        }

        /// <summary>
        /// Moves the stone according to the player's choice to the destination and presents a moving animation.
        /// </summary>
        /// <param name="playerColor">The color of the player</param>
        /// <param name="freeing">Specifies if the current player is freeing a captured piece</param>
        /// <returns>True if during the move a piece has been captured; false otherwise.</returns>
        public bool Move(StoneColor playerColor, bool freeing)
        {
            isCapturing = stations[toIndex].AmountOfStones == 1 && stations[toIndex].StationColor != playerColor;
            LinearFunction capture = null;
            StoneSpace capturedSpace = null;
            if (isCapturing)
            {
                StoneSpace spCaptured = stations[toIndex].RemoveStone();
                capturedSpace = playerColor == StoneColor.Black ? capturedSpaceWhite : capturedSpaceBlack;
                capture = new LinearFunction(spCaptured.X, spCaptured.Y, capturedSpace.X, capturedSpace.Y);
                animationStone2.Paint = spCaptured.Paint;
            }
            StoneSpace spFinish = stations[toIndex].GetEmptySpace(), spStart;
            if (freeing)
            {
                spStart = playerColor == StoneColor.White ? capturedSpaceWhite : capturedSpaceBlack;
                spStart.StoneNum--;
            }
            else
                spStart = stations[fromIndex].RemoveStone();
            LinearFunction lf = new LinearFunction(spStart.X, spStart.Y, spFinish.X, spFinish.Y);
            animationStone1.Paint = spStart.Paint;
            isAnimationRunning = true;
            for (int i = 0; i < ANIMATION_MOVEMENT_COUNT; i++)
            {
                animationStone1.X = lf.GetX();
                animationStone1.Y = lf.GetY();
                if (isCapturing)
                {
                    animationStone2.X = capture.GetX();
                    animationStone2.Y = capture.GetY();
                }
                Thread.Sleep(ANIMATION_SLEEP);
            }
            isAnimationRunning = false;
            if (isCapturing)
                capturedSpace.StoneNum++;
            if (stations[toIndex].IsEmpty)
                stations[toIndex].StationColor = spStart.Paint.Color == Color.Black ? StoneColor.Black : StoneColor.White;
            stations[toIndex].InsertStone();
            bool result = isCapturing;
            isCapturing = false;
            return result;
        }

        /// <summary>
        /// Loads the animation for the move based on the provided moves and opponent's stone color.
        /// </summary>
        /// <param name="moves">The list of moves to be loaded.</param>
        /// <param name="opponentColor">The stone color of the opponent.</param>
        /// <returns>True if during the move a stone was eaten; false otherwise.</returns>
        public bool LoadAnimation(JavaList moves, StoneColor opponentColor)
        {
            fromIndex = int.Parse(moves[(int)Dice.Die.Left].ToString());
            toIndex = stations.Length - 1 - int.Parse(moves[(int)Dice.Die.Right].ToString());
            if (fromIndex != FREEING_STONE)
                fromIndex = stations.Length - 1 - fromIndex;
            return Move(opponentColor, fromIndex == FREEING_STONE);
        }

        /// <summary>
        /// Loads the animation for moving a stone out of the board based on the provided moves.
        /// </summary>
        /// <param name="moves">The list of moves to be loaded.</param>
        public void LoadAnimation(JavaList moves)
        {
            fromIndex = stations.Length - 1 - int.Parse(moves[0].ToString());
            MoveStoneOut();
        }

        /// <summary>
        /// Shows available actions on the board based on the current game state and player color.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw.</param>
        /// <param name="state">The current state of the game.</param>
        /// <param name="playerColor">The color of the player.</param>
        public void ShowAvailableActions(Canvas canvas, BackgammonGame.States state, StoneColor playerColor)
        {
            foreach (Station s in stations)
                if (state == BackgammonGame.States.ChoosingStone && s.IsAvailableFrom)
                    s.FromHighlight.Draw(canvas);
                else if (state == BackgammonGame.States.ChoosingStation && s.IsAvailableTo)
                    s.ToHighlight.Draw(canvas);
            if (state == BackgammonGame.States.ChoosingStone)
            {
                if (playerColor == StoneColor.White && capturedSpaceWhite.StoneNum > 0)
                    capturedSpaceWhite.Highlight.Draw(canvas);
                else if (playerColor == StoneColor.Black && capturedSpaceBlack.StoneNum > 0)
                    capturedSpaceBlack.Highlight.Draw(canvas);
            }
        }

        /// <summary>
        /// Checks if there are available stones to move based on the given dice values and player color.
        /// </summary>
        /// <param name="diceValue">The values of the dice.</param>
        /// <param name="playerColor">The color of the player.</param>
        /// <returns><c>true</c> if there are available stones to move; otherwise, <c>false</c>.</returns>
        public bool CheckAvailableStones(JavaList<int> diceValue, StoneColor playerColor)
        {
            bool canMove = false;
            int movement;
            if (AllInBase(playerColor))
                canMove = CheckRemoveStones(diceValue, playerColor);
            else
            {
                for (int i = 0; i < stations.Length; i++)
                {
                    stations[i].IsAvailableFrom = false;
                    stations[i].Movement.Clear();
                    if (stations[i].IsAvailable(playerColor) && !stations[i].IsEmpty)
                    {
                        for (int j = 0; j < diceValue.Count; j++)
                        {
                            movement = i + diceValue[j] * General.NEGATIVE;
                            if (IsSpotAvailble(movement, playerColor))
                            {
                                stations[i].Movement.Add(diceValue[j]);
                                stations[i].IsAvailableFrom = true;
                                canMove = true;
                            }
                        }
                    }
                }
            }
            return canMove;
        }

        /// <summary>
        /// Checks if stones can be removed from the board based on the given dice values and player color.
        /// </summary>
        /// <param name="diceValue">The values of the dice.</param>
        /// <param name="playerColor">The color of the player.</param>
        /// <returns><c>true</c> if stones can be removed; otherwise, <c>false</c>.</returns>
        private bool CheckRemoveStones(JavaList<int> diceValue, StoneColor playerColor)
        {
            int movement;
            bool[] diceMove = new bool[diceValue.Count];
            bool canMove = false;
            for (int index = BASE_INDEX; index != General.NEGATIVE; index--)
            {
                stations[index].Movement.Clear();
                if (stations[index].IsAvailable(playerColor) && !stations[index].IsEmpty)
                {
                    for (int j = 0; j < diceMove.Length; j++)
                    {
                        movement = index + diceValue[j] * General.NEGATIVE;
                        if (movement == General.NEGATIVE)
                        {
                            diceMove[j] = true;
                            stations[index].Movement.Add(diceValue[j]);
                            stations[index].IsAvailableFrom = true;
                            canMove = true;
                        }
                        else if (movement >= 0)
                        {
                            diceMove[j] = true;
                            if (IsSpotAvailble(movement, playerColor))
                            {
                                stations[index].Movement.Add(diceValue[j]);
                                stations[index].IsAvailableFrom = true;
                                canMove = true;
                            }
                        }
                        else if (!diceMove[j])
                        {
                            canMove = true;
                            stations[index].Movement.Add(diceValue[j]);
                            stations[index].IsAvailableFrom = true;
                            diceMove[j] = true;
                        }
                    }
                }
            }
            return canMove;
        }

        /// <summary>
        /// Shows available moves based on the current position of the stone.
        /// </summary>
        public void ShowMove()
        {
            for (int i = 0; i < stations[fromIndex].Movement.Count; i++)
            {
                try
                {
                    stations[fromIndex + stations[fromIndex].Movement[i] * General.NEGATIVE].IsAvailableTo = true;
                }
                catch
                {
                    currHighlight = exitHighlight;
                }
            }
        }

        /// <summary>
        /// Checks if a spot on the board is available for the specified movement and player color.
        /// </summary>
        /// <param name="movement">The movement on the board.</param>
        /// <param name="playerColor">The color of the player.</param>
        /// <returns><c>true</c> if the spot is available; otherwise, <c>false</c>.</returns>
        public bool IsSpotAvailble(int movement, StoneColor playerColor)
        {
            return movement < stations.Length && movement >= 0 &&
                (stations[movement].IsAvailable(playerColor) ||
                stations[movement].IsEmpty || stations[movement].AmountOfStones == 1);
        }

        /// <summary>
        /// Checks if a stone in the captured space is touched.
        /// </summary>
        /// <param name="e">The MotionEvent containing the touch event.</param>
        /// <param name="playerColor">The color of the player.</param>
        /// <returns><c>true</c> if a stone in the captured space is touched; otherwise, <c>false</c>.</returns>
        public bool CheckCapturedTouch(MotionEvent e, StoneColor playerColor)
        {
            Moves.Clear();
            fromIndex = FREEING_STONE;
            Moves.Add(fromIndex);
            StoneSpace captureSpace = playerColor == StoneColor.Black ? capturedSpaceBlack : capturedSpaceWhite;
            return captureSpace.CheckStoneTouch(e.GetX(), e.GetY());
        }

        /// <summary>
        /// Checks if the freeing space action is possible based on the dice value and player color.
        /// </summary>
        /// <param name="diceValue">The list of dice values.</param>
        /// <param name="playerColor">The color of the player.</param>
        /// <returns><c>true</c> if the freeing space action is possible; otherwise, <c>false</c>.</returns>
        public bool FreeingSpace(JavaList<int> diceValue, StoneColor playerColor)
        {
            bool free = false;
            int movement;
            int startPos = stations.Length;
            for (int i = 0; i < diceValue.Count; i++)
            {
                movement = startPos + diceValue[i] * General.NEGATIVE;
                if (IsSpotAvailble(movement, playerColor))
                {
                    free = true;
                    stations[movement].IsAvailableTo = true;
                }
            }
            return free;
        }

        /// <summary>
        /// Checks if the player pressed the outline of the board.
        /// </summary>
        /// <param name="x">The x-coordinate of the touch event.</param>
        /// <returns><c>true</c> if a stone in the capturing space is touched; otherwise, <c>false</c>.</returns>
        private bool CheckRemoveStoneTouch(float x)
        {
            return x > Dimensions.ScreenWidth - BOARD_OUTLINE;
        }

        /// <summary>
        /// Creates an animation for removing a stone from the board
        /// </summary>
        public void MoveStoneOut()
        {
            StoneSpace spStart = stations[fromIndex].RemoveStone();
            float difference = Dimensions.ScreenWidth - spStart.X;
            difference /= ANIMATION_MOVEMENT_COUNT;
            animationStone1.Paint = spStart.Paint;
            animationStone1.X = spStart.X;
            animationStone1.Y = spStart.Y;
            isAnimationRunning = true;
            for (int i = 0; i < ANIMATION_MOVEMENT_COUNT; i++)
            {
                Thread.Sleep(ANIMATION_SLEEP);
                animationStone1.X += difference;
            }
            isAnimationRunning = false;
        }

        /// <summary>
        /// Checks if all the stones of the players are in his base.
        /// </summary>
        /// <param name="playerColor">The color of the current player</param>
        /// <returns>True if all the stones are in the base: false otherwise</returns>
        public bool AllInBase(StoneColor playerColor)
        {
            int count = 0;
            for (int i = 0 ; i <= BASE_INDEX; i++)
            {
                if (stations[i].StationColor == playerColor)
                    count += stations[i].AmountOfStones;
            }
            return count == StonesLeft;
        }

        /// <summary>
        /// Gets the pip (score) of the player according to the player color.
        /// </summary>
        /// <param name="playerColor">The color of the player</param>
        /// <param name="isOpponent">Specifies if the player is the opponent</param>
        /// <returns></returns>
        public int GetPip(StoneColor playerColor, bool isOpponent)
        {
            int pip = 0;
            if (isOpponent)
            {
                for (int i = 0; i < stations.Length; i++)
                    if (playerColor == stations[i].StationColor)
                        pip += stations[i].AmountOfStones * (stations.Length - i);
            }
            else
                for (int i = 0; i < stations.Length; i++)
                    if (playerColor == stations[i].StationColor)
                        pip += stations[i].AmountOfStones * (i + 1);
            return pip;
        }

        /// <summary>
        /// Restarts the board to the initial position.
        /// </summary>
        /// <param name="isHost"></param>
        public void RebuildBoard(bool isHost)
        {
            isAnimationRunning = false;
            stations.Initialize();
            foreach (Station station in stations)
                station.ClearStones();
            StartPosition(isHost);
            capturedSpaceBlack.StoneNum = 0;
            capturedSpaceWhite.StoneNum = 0;
            StonesLeft = AMOUNT_OF_STONES;
        }
    }
}