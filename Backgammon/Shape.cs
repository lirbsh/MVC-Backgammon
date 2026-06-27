using Android.Graphics;

namespace Backgammon
{
    /// <summary>
    /// Represents a shape that is drawn on the canvas.
    /// </summary>
    public abstract class Shape
    {
        public float X { get; set; } 
        public float Y { get; set; }
        public Paint Paint { get; set; }
        protected Paint OutlinePaint { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Shape"/> class with the specified coordinates and paint <see cref="object"/>.
        /// </summary>
        /// <param name="x">The x-coordinate of the shape.</param>
        /// <param name="y">The y-coordinate of the shape.</param>
        /// <param name="paint">The paint used to draw the shape.</param>
        protected Shape(float x, float y, Paint paint)
        {
            X = x;
            Y = y;
            Paint = paint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Shape"/> class.
        /// </summary>
        public Shape() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="Shape"/> class with the specified coordinates.
        /// </summary>
        /// <param name="x">The x-coordinate of the shape.</param>
        /// <param name="y">The y-coordinate of the shape.</param>
        protected Shape(float x, float y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Draws the shape on the specified canvas.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the shape.</param>
        public abstract void Draw(Canvas canvas);
    }
}