using Android.Content;
using Android.Views;
using Android.Widget;
using System.Collections.Generic;

namespace Backgammon
{
    /// <summary>
    /// Adapter for displaying a list of games.
    /// </summary>
    public class GamesAdapter : BaseAdapter<Game>
    {
        private readonly List<Game> lstGames;
        private readonly Context context;

        /// <summary>
        /// Initializes a new instance of the <see cref="GamesAdapter"/> class with the specified context.
        /// </summary>
        /// <param name="context">The context associated with the <see cref="ListView"/> of the adapter.</param>
        public GamesAdapter(Context context)
        {
            this.context = context;
            lstGames = new List<Game>();
        }

        /// <summary>
        /// Adds a game to the adapter and notifies the data set has changed.
        /// </summary>
        /// <param name="game">The game to add.</param>
        public void AddGame(Game game)
        {
            lstGames.Add(game);
            NotifyDataSetChanged();
        }

        /// <summary>
        /// Clears all games from the adapter and notifies the data set has changed.
        /// </summary>
        public void ClearAdapter()
        {
            lstGames.Clear();
            NotifyDataSetChanged();
        }

        public override Game this[int position] => lstGames[position];

        public override int Count => lstGames.Count;

        /// <summary>
        /// Gets the ID of the item at the specified position.
        /// </summary>
        /// <param name="position">The position of the item.</param>
        /// <returns>The ID of the item.</returns>
        public override long GetItemId(int position)
        {
            return position;
        }

        /// <summary>
        /// Gets a View that displays the data at the specified position in the data set.
        /// </summary>
        /// <param name="position">The position of the item within the adapter's data set.</param>
        /// <param name="convertView">Not in use.</param>
        /// <param name="parent">The parent that this view will eventually be attached to.</param>
        /// <returns>A View corresponding to the data at the specified position.</returns>
        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            LayoutInflater li = LayoutInflater.From(context);
            View v = li.Inflate(Resource.Layout.games_item, parent, false);
            TextView tvHostName = v.FindViewById<TextView>(Resource.Id.tvHostName);
            TextView tvCreationTime = v.FindViewById<TextView>(Resource.Id.tvCreationTime);
            CheckBox cbDoubleEnabled = v.FindViewById<CheckBox>(Resource.Id.cbDoubleEnabled);
            tvHostName.Text = lstGames[position].HostName;
            tvCreationTime.Text = lstGames[position].CreationTime.ToString(General.TIME_DISPLAY_FORMAT);
            cbDoubleEnabled.Checked = lstGames[position].DoublingEnabled;
            return v;
        }
    }
}