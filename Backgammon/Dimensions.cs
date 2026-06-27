using Android.App;
using Android.Graphics;

namespace Backgammon
{
    /// <summary>
    /// Provides dimensions and measurements for the game.
    /// </summary>
    public static class Dimensions
    {
        private const int STONE_OUTLINE_DIVIDER = 6;
        public static int ScreenWidth { get; private set; }
        public static int ScreenHeight { get; private set; }
        public static float BoardWidth { get; private set; }
        public static float BoardHeight { get; private set; }
        public static float StoneRadius { get; private set; }
        public static float StationHeight { get; private set; }
        public static float StationWidth { get; private set; }
        public static float StoneOutline { get; private set; }
        public static float StoneSpacesGap { get; private set; }
        public static Paint BlackText { get; private set; }
        public static Paint WhiteText { get; private set; }

        /// <summary>
        /// Sets the dimensions based on the screen width and height.
        /// </summary>
        /// <param name="width">The width of the screen.</param>
        /// <param name="height">The height of the screen.</param>
        public static void SetDimensions(int width, int height)
        {
            ScreenWidth = width;
            ScreenHeight = height;
            BoardWidth = width - (2 * Board.BOARD_OUTLINE);
            BoardHeight = height - (2 * Board.BOARD_OUTLINE);
            StationWidth = BoardWidth / (Board.STATIONS_NUMBER / 2 + 1);
            StationHeight = StationWidth * 5;
            StoneRadius = StationWidth / 2;
            StoneOutline = StoneRadius;
            StoneRadius -= StoneOutline / STONE_OUTLINE_DIVIDER;
            StoneSpacesGap = StationHeight / Station.STONE_CAPACITY;
            BlackText = new Paint()
            {
                Color = Color.Black,
                TextSize = Application.Context.Resources.GetDimension(Resource.Dimension.stone_space_counter_size)
            };
            WhiteText = new Paint()
            {
                Color = Color.White,
                TextSize = Application.Context.Resources.GetDimension(Resource.Dimension.stone_space_counter_size)
            };
        }
    }
}