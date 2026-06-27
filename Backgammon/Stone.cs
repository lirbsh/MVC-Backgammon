using Android.App;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Backgammon
{
    internal class Stone : Shape
    {
        private const float STONE_RADIUS = 50, STONE_OUTLINE = 5;

        public Stone(float x, float y, Paint paint) : base(x, y, paint) { }

        public override void Draw(Canvas canvas, Dimensions dimensions)
        {
            Paint outline = new Paint()
            {
                Color = Color.Gray
            };
            canvas.DrawCircle(x, y, STONE_RADIUS + STONE_OUTLINE, outline);
            canvas.DrawCircle(x, y, STONE_RADIUS, Paint);
        }
    }
}