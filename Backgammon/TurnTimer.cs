using Android.App;
using Android.OS;
using Android.Widget;

namespace Backgammon
{
    /// <summary>
    /// Represents a turn timer for the game.
    /// </summary>
    public class TurnTimer : CountDownTimer
    {
        private const int MINUTE_AS_SECONDS = 60, TEN_SECONDS = 10;
        private readonly TextView tvTimeRemaining;
        private readonly GameView gv;
        private readonly string format;
        public bool IsPlaying { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TurnTimer"/> class with the specified parameters.
        /// </summary>
        /// <param name="millisInFuture">The number of milliseconds in the future when the timer will finish.</param>
        /// <param name="countDownInterval">The interval at which to receive OnTick callbacks.</param>
        /// <param name="tvTimeRemaining">The TextView for displaying the remaining time.</param>
        /// <param name="gv">The GameView associated with the timer.</param>
        public TurnTimer(long millisInFuture, long countDownInterval, TextView tvTimeRemaining, GameView gv) : base(millisInFuture, countDownInterval)
        {
            this.tvTimeRemaining = tvTimeRemaining;
            this.gv = gv;
            format = Application.Context.GetString(Resource.String.time_format);
            IsPlaying = true;
        }

        /// <summary>
        /// Called when the countdown timer finishes.
        /// </summary>
        public override void OnFinish()
        {
            if (IsPlaying)
#pragma warning disable CS0612 // Type or member is obsolete
                gv.TimeRanOut();
#pragma warning restore CS0612 // Type or member is obsolete
        }

        /// <summary>
        /// Restarts the timer.
        /// </summary>
        public void RestartTimer()
        {
            Cancel();
            IsPlaying = !IsPlaying;
            Start();
        }

        /// <summary>
        /// Called on regular interval ticks during the countdown.
        /// </summary>
        /// <param name="millisUntilFinished">The remaining time in milliseconds until the countdown is finished.</param>
        public override void OnTick(long millisUntilFinished)
        {
            int seconds = (int)(millisUntilFinished / General.MILIS_IN_SEC);
            string format = string.Empty;
            if (seconds >= MINUTE_AS_SECONDS)
            {
                format += this.format;
                seconds -= MINUTE_AS_SECONDS;
                if (seconds < TEN_SECONDS)
                    format += 0;
            }
            format += seconds;
            tvTimeRemaining.Text = format;
        }
    }
}