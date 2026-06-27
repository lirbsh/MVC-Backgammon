using Android.Graphics;
using System.Collections.Generic;

namespace Backgammon
{
    /// <summary>
    /// Represents a station on the backgammon board where stones can be placed.
    /// </summary>
    public class Station : Shape
    {
        public const int STONE_CAPACITY = 5;
        private const int HIGHLIGHT_DOT_DISTANCE = 40;
        public StoneSpace.StoneColor StationColor { get; set; }
        public int AmountOfStones { get; set; }
        public bool IsAvailableFrom { get; set; }
        public bool IsAvailableTo { get; set; }
        public  MoveHighlight FromHighlight { get; }
        public  MoveHighlight ToHighlight { get; }
        private readonly StoneSpace[] stones;
        private readonly bool isOnTop;
        public  Paint StonesPaint { get; }
        public  List<int> Movement { get; }
        public int LastStoneIndex
        {
            get
            {
                int index = AmountOfStones - 1;
                while (index >= STONE_CAPACITY)
                    index -= STONE_CAPACITY;
                return index;
            }
        }
        public int AvailableSpaceIndex
        {
            get
            {
                int index = AmountOfStones;
                while (index >= STONE_CAPACITY)
                    index -= STONE_CAPACITY;
                return index;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return AmountOfStones == 0;
            }
        }

        /// <summary>
        /// Initializes a new instance of the Station class with specified parameters.
        /// </summary>
        /// <param name="x">The x-coordinate of the station.</param>
        /// <param name="y">The y-coordinate of the station.</param>
        /// <param name="paint">The paint for drawing the station.</param>
        /// <param name="isOnTop">Indicates whether the station is on the top side of the board.</param>
        /// <param name="boardPaint">The paint for drawing the board.</param>
        /// <param name="fromHighlightPaint">The paint for drawing the highlight dot indicating movement from the station.</param>
        /// <param name="toHighlightPaint">The paint for drawing the highlight dot indicating movement to the station.</param>
        public Station(float x, float y, Paint paint, bool isOnTop, Paint boardPaint, Paint fromHighlightPaint, Paint toHighlightPaint) : base (x, y , paint)
        {
            this.isOnTop = isOnTop;
            stones = new StoneSpace[STONE_CAPACITY];
            AmountOfStones = 0;
            StonesPaint = new Paint();
            Movement = new List<int>();
            float highlightDotX = x + Dimensions.StationWidth / 2;
            float highlightDotY = isOnTop ? y + Dimensions.StationHeight + HIGHLIGHT_DOT_DISTANCE : y - Dimensions.StationHeight - HIGHLIGHT_DOT_DISTANCE;
            FromHighlight = new MoveHighlight(highlightDotX, highlightDotY, boardPaint, fromHighlightPaint);
            ToHighlight = new MoveHighlight(highlightDotX, highlightDotY, boardPaint, toHighlightPaint);
        }

        /// <summary>
        /// Draws the station and initializes stone spaces within it.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the station.</param>
        public override void Draw(Canvas canvas)
        {
            float stationPoint = isOnTop ? Dimensions.StationHeight : -Dimensions.StationHeight;
            Path station = new Path();
            station.MoveTo(X, Y);
            station.RLineTo(Dimensions.StationWidth, 0);
            station.RLineTo(-Dimensions.StationWidth / 2, stationPoint);
            station.Close();
            canvas.DrawPath(station, Paint);
            float stationCenterX = X + (Dimensions.StationWidth / 2);
            InitStoneSpaces(stationCenterX);
        }

        /// <summary>
        /// Initializes stone spaces within the station.
        /// </summary>
        /// <param name="stationCenterX">The x-coordinate of the center of the station.</param>
        private void InitStoneSpaces(float stationCenterX)
        {
            float gap = Dimensions.StoneSpacesGap;
            float currYPos = Y + Dimensions.StoneOutline;
            if (!isOnTop)
            {
                gap = -gap;
                currYPos = Y - Dimensions.StoneOutline;
            }
            for (int i = 0; i < stones.Length; i++) 
            {
                stones[i] = new StoneSpace(stationCenterX, currYPos)
                {
                    Paint = StonesPaint
                };
                currYPos += gap;
            }
        }

        /// <summary>
        /// Initializes the station with a specified number of stones and color.
        /// </summary>
        /// <param name="amount">The number of stones to initialize the station with.</param>
        /// <param name="color">The color of the stones.</param>
        public void InitStation(int amount, StoneSpace.StoneColor color)
        {
            AmountOfStones = amount;
            StationColor = color;
            if (color == StoneSpace.StoneColor.White)
                StonesPaint.Color = Color.White;
            else
                StonesPaint.Color = Color.Black;
            for (int i = 0; i < amount; i++)
            {
                stones[i].StoneNum = 1;
            }
        }

        /// <summary>
        /// Draws the stones within the station on the canvas.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the stones.</param>
        public void DrawStones(Canvas canvas)
        {
            for (int i = 0; i < stones.Length; i++)
                stones[i].Draw(canvas);
        }

        /// <summary>
        /// Removes a stone from the station and returns it.
        /// </summary>
        /// <returns>The stone that was removed from the station.</returns>
        public StoneSpace RemoveStone()
        {
            stones[LastStoneIndex].StoneNum--;
            StoneSpace sp = stones[LastStoneIndex];
            AmountOfStones--;
            return sp;
        }

        /// <summary>
        /// Gets the next empty space within the station.
        /// </summary>
        /// <returns>The empty space within the station.</returns>
        public StoneSpace GetEmptySpace()
        {
            int index = LastStoneIndex + 1;
            if (index == STONE_CAPACITY)
                index = 0;
            return stones[index];
        }

        /// <summary>
        /// Checks if the station is touched at the specified coordinates.
        /// </summary>
        /// <param name="x">The x-coordinate of the touch.</param>
        /// <param name="y">The y-coordinate of the touch.</param>
        /// <returns>True if the station is touched; otherwise, false.</returns>
        public bool IsStationTouched(float x, float y)
        {
            bool isTouched = x >= this.X;
            isTouched = isTouched && x <= this.X + Dimensions.StationWidth;
            if (isOnTop)
            {
                isTouched = isTouched && y >= this.Y;   
                isTouched = isTouched && y <= this.Y + Dimensions.StationHeight + HIGHLIGHT_DOT_DISTANCE + MoveHighlight.HIGHLIGHT_CIRCLE_RADIUS;   
            }
            else
            {
                isTouched = isTouched && y <= this.Y;   
                isTouched = isTouched && y >= this.Y - Dimensions.StationHeight - HIGHLIGHT_DOT_DISTANCE - MoveHighlight.HIGHLIGHT_CIRCLE_RADIUS;   
            }
            return isTouched;
        }

        /// <summary>
        /// Inserts a stone into the station.
        /// </summary>
        public void InsertStone()
        {
            if (IsEmpty)
                StonesPaint.Color = StationColor == StoneSpace.StoneColor.White ? Color.White : Color.Black;
            stones[AvailableSpaceIndex].StoneNum++;
            AmountOfStones++;
        }

        /// <summary>
        /// Checks if the station is available for stones of the specified color.
        /// </summary>
        /// <param name="color">The color of the stones.</param>
        /// <returns>True if the station is available for stones of the specified color; otherwise, false.</returns>
        public bool IsAvailable(StoneSpace.StoneColor color)
        {
            return  StationColor == color;
        }

        /// <summary>
        /// Remove the stones from the station.
        /// </summary>
        public void ClearStones()
        {
            AmountOfStones = 0;
            foreach (StoneSpace s in stones)
                s.StoneNum = 0;
        }
    }
}