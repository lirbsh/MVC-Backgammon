using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Media;
using Android.Runtime;
using Java.Lang;
using System;
using System.Collections.Generic;
using Object = Java.Lang.Object;

namespace Backgammon
{
    /// <summary>
    /// Represents a pair of dice in the game.
    /// </summary>
    public class Dice : Shape
    {
        public enum Die
        {
            Left, Right
        }
        private const int DICE_WIDTH = 175;
        public const int DICE_DISTANCE = 1000;
        public const int FPS = 35, DICE_SIDES = 6, AMOUNT_OF_ROLLING_FRAMES = 50, CENTER_POS_DIVIDER = 4;
        private readonly int[] diceImages = new int[] { Resource.Drawable.dice_animation_1, Resource.Drawable.dice_animation_2,
        Resource.Drawable.dice_animation_3, Resource.Drawable.dice_animation_4, Resource.Drawable.dice_animation_5,
        Resource.Drawable.dice_animation_6, Resource.Drawable.dice_animation_7, Resource.Drawable.dice_animation_8,
        Resource.Drawable.dice_animation_9, Resource.Drawable.dice_animation_10, Resource.Drawable.dice_animation_11,
        Resource.Drawable.dice_animation_12, Resource.Drawable.dice_animation_13, Resource.Drawable.dice_animation_14,
        Resource.Drawable.dice_animation_15, Resource.Drawable.dice_animation_16, Resource.Drawable.dice_animation_17,
        Resource.Drawable.dice_animation_18, Resource.Drawable.dice_1, Resource.Drawable.dice_2, Resource.Drawable.dice_3,
        Resource.Drawable.dice_4, Resource.Drawable.dice_5, Resource.Drawable.dice_6};
        private int amounOfFrames;
        private readonly MediaPlayer diceRollSound;
        private readonly List<Rect> rects;
        private readonly Random rnd1;
        private readonly Random rnd2;
        private Bitmap dice1;
        private Bitmap dice2;
        private long lastUpdateMilis;
        private int currImageIndex;
        public  JavaList<int> DiceValue { get; }
        public bool IsDouble => DiceValue[(int)Die.Left] == DiceValue[(int)Die.Right];
        
        public IDictionary<string, Object> DiceData
        {
            get
            {
                IDictionary<string, Object> data = new Dictionary<string, Object>
                {
                    { General.LAST_DICE_ROLL_FIELD, DiceValue },
                    { General.CURRENT_STATE_FIELD, (int)BackgammonGame.States.RollingDice },
                    {General.DOUBLE_ACCEPTED_FIELD, false }
                };
                return data;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Dice"/> class.
        /// </summary>
        /// <param name="activity">The activity associated with the dice.</param>
        public Dice(Activity activity) 
        {
            dice1 = BitmapFactory.DecodeResource(Application.Context.Resources, diceImages[General.START_INDEX]);
            X = dice1.Width;
            Y = dice1.Height;
            dice2 = BitmapFactory.DecodeResource(Application.Context.Resources, diceImages[General.START_INDEX]);
            rects = new List<Rect> { new Rect(0, 0, DICE_WIDTH, DICE_WIDTH) , new Rect(DICE_WIDTH, 0, DICE_WIDTH * 2, DICE_WIDTH) };
            currImageIndex = General.START_INDEX;
            rnd1 = new Random();
            rnd2 = new Random();
            DiceValue = new JavaList<int>();
            diceRollSound = MediaPlayer.Create(activity, Resource.Raw.dice_roll);
        }

        /// <summary>
        /// Changes the position of the dice.
        /// </summary>
        public void ChangePosition()
        {
            rects[(int)Die.Left].OffsetTo((int)X - rects[(int)Die.Left].Width(), (int)Y - rects[(int)Die.Left].Height() / 2);
            rects[(int)Die.Right].OffsetTo((int)X, (int)Y - rects[(int)Die.Right].Height() / 2);
        }

        /// <summary>
        /// Draws the dice on the canvas.
        /// </summary>
        /// <param name="canvas">The canvas to draw on.</param>
        public override void Draw(Canvas canvas)
        {
            canvas.DrawBitmap(dice1, null, rects[(int)Die.Left], null);
            canvas.DrawBitmap(dice2, null, rects[(int)Die.Right], null);
        }

        /// <summary>
        /// Rolls the dice.
        /// </summary>
        /// <returns>True if the rolling animation is finished, otherwise false.</returns>
        public bool Roll()
        {
            bool isFinished = false;
            if (JavaSystem.NanoTime() / General.NANOSECONDS_IN_SEC - lastUpdateMilis > 1f / FPS * General.MILIS_IN_SEC)
            {
                amounOfFrames++;
                lastUpdateMilis = JavaSystem.NanoTime() / General.NANOSECONDS_IN_SEC;
                dice1 = ((BitmapDrawable)Application.Context.GetDrawable(diceImages[currImageIndex])).Bitmap;
                dice2 = ((BitmapDrawable)Application.Context.GetDrawable(diceImages[diceImages.Length - DICE_SIDES - 1 - currImageIndex++])).Bitmap;
                if (amounOfFrames >= AMOUNT_OF_ROLLING_FRAMES)
                {
                    isFinished = true;
                    MoveToBoardCenter();
                    DisplayResult();
                }
                if (currImageIndex == diceImages.Length - DICE_SIDES - 1)
                    currImageIndex = 0;
            }
            return isFinished;
        }

        /// <summary>
        /// Displays the result of the dice roll.
        /// </summary>
        private void DisplayResult()
        {
            dice1 = ((BitmapDrawable)Application.Context.GetDrawable(diceImages[diceImages.Length - DICE_SIDES + DiceValue[(int)Die.Left] - 1])).Bitmap;
            dice2 = ((BitmapDrawable)Application.Context.GetDrawable(diceImages[diceImages.Length - DICE_SIDES + DiceValue[(int)Die.Right] - 1])).Bitmap;
            diceRollSound.Start();
        }

        /// <summary>
        /// Generates random numbers for the dice.
        /// </summary>
        public void GenerateNumbers()
        {
            DiceValue.Clear();
            amounOfFrames = 0;
            DiceValue.Add(rnd1.Next(1, DICE_SIDES + 1));
            DiceValue.Add(rnd2.Next(1, DICE_SIDES + 1));
            if (DiceValue[(int)Die.Left] == DiceValue[(int)Die.Right])
            {
                DiceValue.Add(DiceValue[General.START_INDEX]);
                DiceValue.Add(DiceValue[General.START_INDEX]);
            }
        }

        /// <summary>
        /// Loads the opponent's roll from the provided list.
        /// </summary>
        /// <param name="javaList">The list representing the opponent's roll.</param>
        public void LoadOpponentRoll(JavaList javaList)
        {
            amounOfFrames = 0;
            DiceValue.Clear();
            DiceValue.Add(int.Parse(javaList[(int)Die.Left].ToString()));
            DiceValue.Add(int.Parse(javaList[(int)Die.Right].ToString()));
        }

        /// <summary>
        /// Moves the dice to the center of the board.
        /// </summary>
        public void MoveToBoardCenter()
        {
            rects[(int)Die.Left].OffsetTo(Dimensions.ScreenWidth / CENTER_POS_DIVIDER - rects[(int)Die.Left].Width() / 2, Dimensions.ScreenHeight / 2 - rects[(int)Die.Left].Height() / 2);
            rects[(int)Die.Right].OffsetTo(Dimensions.ScreenWidth / CENTER_POS_DIVIDER * 3 - rects[(int)Die.Right].Width() / 2, Dimensions.ScreenHeight / 2 - rects[(int)Die.Right].Height() / 2);
        }

        /// <summary>
        /// Enables the dice for rolling.
        /// </summary>
        public void EnableDice()
        {
            rects[(int)Die.Left].OffsetTo(0, 0);
            rects[(int)Die.Right].OffsetTo(DICE_WIDTH, 0);
            dice1 = BitmapFactory.DecodeResource(Application.Context.Resources, diceImages[(int)Die.Left]);
            dice2 = BitmapFactory.DecodeResource(Application.Context.Resources, diceImages[(int)Die.Right]);
        }
    }
}