using Android.App;
using Android.Content;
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
    [Activity(Label = "GameHistoryActivity")]
    public class GameHistoryActivity : Activity, View.IOnClickListener
    {
        Button btnBack;
        ListView lvGameHistory;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_game_history);
            InitViews();
        }

        private void InitViews()
        {
            btnBack = FindViewById<Button>(Resource.Id.btnBack);
            lvGameHistory = FindViewById<ListView>(Resource.Id.lvGameHistory);
            btnBack.SetOnClickListener(this);
        }

        public void OnClick(View v)
        {
            Finish();
        }
    }
}