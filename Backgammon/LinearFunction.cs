using System;

namespace Backgammon
{
    /// <summary>
    /// Represents a linear function for calculating coordinates based on two given points.
    /// </summary>
    public class LinearFunction
    {
        private readonly float incline;
        private readonly float added;
        private float lastX;
        private float lastY;
        private readonly float jumps;
        private readonly bool isSameX;

        /// <summary>
        /// Initializes a new instance of the <see cref="LinearFunction"/> class with two given points.
        /// </summary>
        /// <param name="x1">The x-coordinate of the first point.</param>
        /// <param name="y1">The y-coordinate of the first point.</param>
        /// <param name="x2">The x-coordinate of the second point.</param>
        /// <param name="y2">The y-coordinate of the second point.</param>
        public LinearFunction(float x1, float y1, float x2, float y2)
        {
            float xDiff = x1 - x2;
            if (xDiff == 0)
            {
                isSameX = true;
                jumps = Math.Abs(y2 - y1) / Board.ANIMATION_MOVEMENT_COUNT;
                if (y1 > y2)
                    jumps *= -1;
            }
            else
            {
                isSameX = false;
                incline = (y1 - y2) / xDiff;
                added = y1 - x1 * incline;
                jumps = Math.Abs(x1 - x2) / Board.ANIMATION_MOVEMENT_COUNT;
                if (x1 > x2)
                    jumps *= -1;
            }
            lastX = x1;
            lastY = y1;
        }

        /// <summary>
        /// Gets the x-coordinate based on the linear function.
        /// </summary>
        /// <returns>The calculated x-coordinate.</returns>
        public float GetX()
        {
            float x = lastX;
            if (!isSameX)
                lastX += jumps;
            return x;
        }

        /// <summary>
        /// Gets the y-coordinate based on the linear function.
        /// </summary>
        /// <returns>The calculated y-coordinate.</returns>
        public float GetY()
        {
            float y = lastY;
            if (isSameX)
                lastY += jumps;
            else
                y = incline * lastX + added;
            return y;
        }
    }
}