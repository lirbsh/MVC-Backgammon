using Android.App;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Speech.Tts;
using Android.Views;
using Android.Widget;
using Android.Runtime;
using TextToSpeech = Android.Speech.Tts.TextToSpeech;
using System.Threading;
using Xamarin.Essentials;
using AndroidX.Annotations;
using System.Collections;

namespace Backgammon
{
    [Activity(Label = "RulesActivity", MainLauncher = false)]
    public class RulesActivity : Activity, TextToSpeech.IOnInitListener
    {
        private const float TTS_PITCH = 0.1f;
        Button btnBack;
        ImageView ivSpeechAnimation;
        TextView tvChooseExplanation, tvExplanation;
        AnimationDrawable speechAnimation;
        TextToSpeech tts;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_rules);
            InitObjects();
            InitViews();
        }

        private void InitObjects()
        {
            tts = new TextToSpeech(this, this);
            tts.SetPitch(TTS_PITCH);
        }

        private void InitViews()
        {
            ivSpeechAnimation = FindViewById<ImageView>(Resource.Id.ivSpeechAnimation);
            tvChooseExplanation = FindViewById<TextView>(Resource.Id.tvChooseExplanation);
            tvExplanation = FindViewById<TextView> (Resource.Id.tvExplanation);
            btnBack = FindViewById<Button>(Resource.Id.btnBack);
            RegisterForContextMenu(tvChooseExplanation);
            speechAnimation = (AnimationDrawable)Resources.GetDrawable(Resource.Drawable.speech_animation, Theme);
            ivSpeechAnimation.SetImageDrawable(speechAnimation);
        }

        public override void OnCreateContextMenu(IContextMenu menu, View v, IContextMenuContextMenuInfo menuInfo)
        {
            MenuInflater.Inflate(Resource.Menu.rules_menu, menu);
            base.OnCreateContextMenu(menu, v, menuInfo);
        }

        public override bool OnContextItemSelected(IMenuItem item)
        {
            if (item.ItemId == Resource.Id.mnuEquipment)
                CreateSpeech(GetString(Resource.String.equipment_explanation));
            return base.OnContextItemSelected(item);
        }

        private void CreateSpeech(string speech)
        {
            
        }

        private void ResetAnimation()
        {
            speechAnimation.Stop();
            speechAnimation.SelectDrawable(0);
        }

        public void OnInit([GeneratedEnum] OperationResult status)
        {
            
        }

        public void OnUtteranceCompleted(string utteranceId)
        {
            throw new System.NotImplementedException();
        }
    }
}