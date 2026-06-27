using Android.Graphics;
using Math = System.Math;

namespace Backgammon
{
    /// <summary>
    /// Represents a space on the board where a stone can be placed.
    /// </summary>
    public class StoneSpace : Shape
    {
        public enum StoneColor
        {
            Black,
            White
        }
        public int StoneNum { get; set; }
        public MoveHighlight Highlight { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="StoneSpace"/> <see cref="Android.Accounts.AbstractAccountAuthenticatorInvoker"/>class with default properties.
        /// </summary>
        public StoneSpace() 
        {
            OutlinePaint = new Paint()
            {
                Color = Color.Gray
            };
        }

        /// <summary>
        /// Initializes a new instance of the StoneSpace class with specified coordinates.
        /// </summary>
        /// <param name="x">The x-coordinate of the stone space.</param>
        /// <param name="y">The y-coordinate of the stone space.</param>
        public StoneSpace(float x, float y) : base(x , y)
        {
            StoneNum = 0;
            OutlinePaint = new Paint()
            {
                Color = Color.Gray
            };
            Highlight = null;
        }

        /// <summary>
        /// Draws the stone space on the canvas.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the stone space.</param>
        public override void Draw(Canvas canvas)
        {
            if (StoneNum > 0)
            {
                canvas.DrawCircle(X, Y, Dimensions.StoneOutline, OutlinePaint);
                canvas.DrawCircle(X, Y, Dimensions.StoneRadius, Paint);
                if (StoneNum > 1)
                {
                    if (Paint.Color == Color.White)
                        canvas.DrawText(StoneNum.ToString(), X, Y, Dimensions.BlackText);
                    else
                        canvas.DrawText(StoneNum.ToString(), X, Y, Dimensions.WhiteText);
                }  
            }
        }

        /// <summary>
        /// Checks if a touch event occurs within the bounds of the stone space.
        /// </summary>
        /// <param name="x">The x-coordinate of the touch event.</param>
        /// <param name="y">The y-coordinate of the touch event.</param>
        /// <returns>True if the touch event occurs within the stone space; otherwise, false.</returns>
        public bool CheckStoneTouch(float x, float y)
        {
            double distance = Math.Sqrt(Math.Pow(this.X - x, 2) + Math.Pow(this.Y - y, 2));
            return distance <= Dimensions.StoneRadius;
        }
    }
}