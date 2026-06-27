using Android.Content;
using Android.Gms.Tasks;
using Firebase.Firestore;
using System;
using System.Collections.Generic;

namespace Backgammon
{
    /// <summary>
    /// Represents a collection of available games in the app.
    /// </summary>
    public class Games
    {
        private readonly FirebaseData fbd;
        private IListenerRegistration listener;
        public GamesAdapter Adapter { get; }
        public bool DoubleEnabled { get; set; }
        public bool EnteredFromNotification { set; get; }

        public bool NoGames => Adapter.Count == 0;

        public Game this[int position] => Adapter[position];

        /// <summary>
        /// Initializes a new instance of the <see cref="Games"/> class with the specified context.
        /// </summary>
        /// <param name="context">The context used for initializing the adapter.</param>
        public Games(Context context)
        {
            Adapter = new GamesAdapter(context);
            fbd = new FirebaseData();
            DoubleEnabled = true;
            EnteredFromNotification = false;
        }

        /// <summary>
        /// Generates a new game with the specified host name and adds it to Firebase Firestore.
        /// </summary>
        /// <param name="hostName">The host name of the new game.</param>
        /// <returns>The Id of the Firestore document representing the newly created game.</returns>
        public string GenerateGame(string hostName)
        {
            Game game = new Game(hostName, DoubleEnabled);
            fbd.SetDocument(General.GAMES_COLLECTION, out string id, game.GameHashMap);
            return id;
        }

        /// <summary>
        /// Adds games to the adapter based on the provided list of document snapshots.
        /// </summary>
        /// <param name="documents">The list of document snapshots containing game data.</param>
        public void AddGames(IList<DocumentSnapshot> documents)
        {
            Adapter.ClearAdapter();
            string hostName, id;
            DateTime creationTime;
            bool doublingEnabled;
            Game game;
            foreach(DocumentSnapshot ds in documents)
            {
                hostName = ds.GetString(General.HOST_NAME_FIELD);
                creationTime = FirebaseData.FirestoreTimestampToDateTime(ds.GetTimestamp(General.CREATION_TIME_FIELD));
                doublingEnabled = ds.GetBoolean(General.DOUBLE_SCORE_ENABLED_FIELD).BooleanValue();
                id = ds.Id;
                game = new Game(hostName, creationTime,doublingEnabled,  id);
                Adapter.AddGame(game);
            }
        }

        /// <summary>
        /// Retrieves available games from the database.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task GetAvailableGames()
        {
            return fbd.GetEqualToDocs(General.GAMES_COLLECTION, General.NUMBER_OF_PLAYERS_FIELD, 1);
        }

        /// <summary>
        /// Removes the listener from the database.
        /// </summary>
        public void RemoveListener()
        {
            listener?.Remove();
        }

        /// <summary>
        /// Adds a listener to the database for monitoring changes.
        /// </summary>
        /// <param name="context">The context of the application.</param>
        public void AddListener(Context context)
        {
            listener = fbd.AddSnapshotListener((Firebase.Firestore.IEventListener)context, General.GAMES_COLLECTION);
        }

        /// <summary>
        /// Increments the player count for the game at the specified position.
        /// </summary>
        /// <param name="position">The position of the game in the adapter.</param>
        public void IncrementPlayerCount(int position)
        {
            fbd.IncrementField(General.GAMES_COLLECTION, Adapter[position].Id, General.NUMBER_OF_PLAYERS_FIELD, 1);
        }

        /// <summary>
        /// Sets the guest name for the game at the specified position.
        /// </summary>
        /// <param name="position">The position of the game in the adapter.</param>
        /// <param name="name">The guest name to set.</param>
        public void SetGuestName(int position, string name)
        {
            fbd.UpdateDocument(General.GAMES_COLLECTION, Adapter[position].Id, General.GUEST_NAME_FIELD, name);
        }

        /// <summary>
        /// Removes the document with the specified ID from the database.
        /// </summary>
        /// <param name="id">The ID of the document to remove.</param>
        public void RemoveDocument(string id)
        {
            fbd.DeleteDocument(General.GAMES_COLLECTION, id);
        }
    }
}