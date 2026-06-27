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
    internal class GameHistoryAdapter : BaseAdapter<GameHistory>
    {
        private readonly List<GameHistory> lstGameHistory;
        Context context;

        public GameHistoryAdapter(Context context)
        {
            this.context = context;
        }

        public override GameHistory this[int position] => lstGameHistory[position];

        public override int Count => lstGameHistory.Count;
        public override long GetItemId(int position)
        {
            return position;
        }

        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            throw new NotImplementedException();
        }
    }
}