using Android.App;
using Android.Graphics.Drawables;
using Android.Media;
using Android.Views.Animations;
using Android.Widget;
using System;
using System.Threading;

namespace Backgammon
{
    /// <summary>
    /// Represents a character in the game that provides visual and audio feedback.
    /// </summary>
    public class GameCharacter
    {
        private const int SPEAKING_PACE = 75, NEW_LINE_LETTERS = 20, TURN_DEGREES = 45, ANIMATION_DURAION = 3000,
            MIN_VOLUME = 0, MAX_VOLUME = 1;
        private const float ANIMATION_PIVOT = 0.5f;
        public bool IsMuted
        {
            get
            {
                return isMuted;
            }
            set 
            {
                if (value)
                    speakingSound.SetVolume(MIN_VOLUME, MIN_VOLUME);
                else
                    speakingSound.SetVolume(MAX_VOLUME, MAX_VOLUME);
                string text = value ? activity.GetString(Resource.String.muted) : activity.GetString(Resource.String.unmuted);
                Toast.MakeText(activity, text, ToastLength.Short).Show();
                isMuted = value;
            }
        }
        private bool isMuted;
        private readonly TextView tvCharacterSpeech;
        private readonly Random rand;
        private readonly AnimationDrawable speakingAnimation;
        private readonly string[] normalMoves;
        private readonly string[] turnStart;
        private readonly string[] captured;
        private Thread thread;
        private readonly Activity activity;
        private readonly MediaPlayer speakingSound;

        /// <summary>
        /// Initializes a new instance of the GameCharacter class.
        /// </summary>
        /// <param name="ivCharacter">The ImageView for the character.</param>
        /// <param name="tvCharacterSpeech">The TextView to display character speech.</param>
        public GameCharacter(ImageView ivCharacter, TextView tvCharacterSpeech, Activity activity)
        {
            this.tvCharacterSpeech = tvCharacterSpeech;
            this.activity = activity;
            normalMoves = activity.Resources.GetStringArray(Resource.Array.normal_moves);
            turnStart = activity.Resources.GetStringArray(Resource.Array.turn_start);
            captured = activity.Resources.GetStringArray(Resource.Array.captured);
            speakingAnimation = (AnimationDrawable)Application.Context.Resources.GetDrawable(Resource.Drawable.speech_animation, null);
            ivCharacter.SetImageDrawable(speakingAnimation);
            thread = new Thread(new ParameterizedThreadStart(GenerateText));
            rand = new Random();
            speakingSound = MediaPlayer.Create(activity, Resource.Raw.speaking_sound_1);
            isMuted = false;
            Animation defaultAnimation = new RotateAnimation(General.NEGATIVE * TURN_DEGREES, TURN_DEGREES, Dimension.RelativeToSelf, ANIMATION_PIVOT, Dimension.RelativeToSelf, ANIMATION_PIVOT)
            {
                Duration = ANIMATION_DURAION,
                RepeatCount = Animation.Infinite,
                RepeatMode = RepeatMode.Reverse
            };
            ivCharacter.StartAnimation(defaultAnimation);
        }

        /// <summary>
        /// Generates text for a normal move and displays it.
        /// </summary>
        public void NormalMove()
        {
            string text = normalMoves[rand.Next(General.START_INDEX, normalMoves.Length)];
            StartGenerateTextThread(text);
        }

        /// <summary>
        /// Generates text for the start of a turn and displays it.
        /// </summary>
        public void TurnStart()
        {
            string text = turnStart[rand.Next(General.START_INDEX, turnStart.Length)];
            StartGenerateTextThread(text);
        }

        /// <summary>
        /// Generates text for a captured stone and displays it.
        /// </summary>
        public void Captured()
        {
            string text = captured[rand.Next(General.START_INDEX, captured.Length)];
            StartGenerateTextThread(text);
        }

        /// <summary>
        /// Generates text for a double dice and displays it.
        /// </summary>
        public void Double()
        {
            StartGenerateTextThread(activity.GetString(Resource.String.double_dice));
        }

        /// <summary>
        /// Starts the character's speech for the beginning of the game.
        /// </summary>
        /// <param name="names">The names of the players.</param>
        public void GameStart(string names)
        {
            tvCharacterSpeech.Text = names;
            StartGenerateTextThread(names);
        }

        /// <summary>
        /// Starts a new thread to generate text for the character's speech.
        /// </summary>
        /// <param name="text">The text to generate.</param>
        private void StartGenerateTextThread(string text)
        {
            thread.Abort();
            ParameterizedThreadStart ts = new ParameterizedThreadStart(GenerateText);
            thread = new Thread(ts);
            thread.Start(text);
        }

        /// <summary>
        /// Generates the animation for the character's speech.
        /// </summary>
        /// <param name="obj">The text to generate.</param>
        private void GenerateText(object obj)
        {
            string text = obj as string, currText = string.Empty;
            int index = General.START_INDEX, characters = 0;
            speakingAnimation.Start();
            if (!IsMuted)
                speakingSound.Start();
            while (index < text.Length)
            {
                Thread.Sleep(SPEAKING_PACE);
                if (characters++ >= NEW_LINE_LETTERS && text[index] == General.SPACE)
                {
                    currText += Application.Context.GetString(Resource.String.line_down);
                    characters = 0;
                }
                currText += text[index++];
                activity.RunOnUiThread( () => { tvCharacterSpeech.Text = currText; });
            }
            speakingSound.Pause();
            speakingAnimation.Stop();
            speakingAnimation.SelectDrawable(General.START_INDEX);
        }
    }
}