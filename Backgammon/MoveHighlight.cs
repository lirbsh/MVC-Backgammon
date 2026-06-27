using Android.Graphics;
using Java.Lang;

namespace Backgammon
{
    /// <summary>
    /// A class that represents a highlight for possible moves on the board.
    /// </summary>
    public class MoveHighlight : Shape
    {
        public const int HIGHLIGHT_CIRCLE_RADIUS = 18, FPS = 24;
        private long lastFrameMilis;
        private float currHighlighRadius;

        /// <summary>
        /// The constructor for the class.
        /// </summary>
        /// <param name="x">The x coordinate of the highlight.</param>
        /// <param name="y">The x coordinate of the highlight.</param>
        /// <param name="boardPaint">The paint of the board.</param>
        /// <param name="highlightPaint">The paint of the highlight.</param>
        public MoveHighlight(float x, float y, Paint boardPaint, Paint highlightPaint) : base(x, y)
        {
            Paint = boardPaint;
            OutlinePaint = highlightPaint;
            lastFrameMilis = 0;
            currHighlighRadius = 0;
        }

        /// <summary>
        /// Draws the highlight on the canvas, changing the state of the highlight to create an animation.
        /// </summary>
        /// <param name="canvas">The canvas that is used to draw the highlight.</param>
        public override void Draw(Canvas canvas)
        {
            if (JavaSystem.NanoTime() / General.NANOSECONDS_IN_SEC - lastFrameMilis > 1f / FPS * General.MILIS_IN_SEC)
            {
                lastFrameMilis = JavaSystem.NanoTime() / General.NANOSECONDS_IN_SEC;
                currHighlighRadius++;
                if (currHighlighRadius == HIGHLIGHT_CIRCLE_RADIUS)
                {
                    currHighlighRadius = 0;
                    (OutlinePaint, Paint) = (Paint, OutlinePaint);
                }
            }
            canvas.DrawCircle(X, Y, HIGHLIGHT_CIRCLE_RADIUS, OutlinePaint);
            canvas.DrawCircle(X, Y, currHighlighRadius, Paint);
        }
    }
}