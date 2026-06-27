using Java.Util;
using System;

namespace Backgammon
{
    /// <summary>
    /// Represents a game in the app, and handles creating and joining games.
    /// </summary>
    public class Game
    {
        public string Id { get; set; }
        public DateTime CreationTime { get; }
        public string HostName { get; }
        public bool DoublingEnabled { get; }
        
        public HashMap GameHashMap
        {
            get
            {
                HashMap hm = new HashMap();
                hm.Put(General.HOST_NAME_FIELD, HostName);
                hm.Put(General.NUMBER_OF_PLAYERS_FIELD, 1);
                Java.Sql.Timestamp creationTime = FirebaseData.DateTimeToFirestoreTimestamp(CreationTime);
                hm.Put(General.CREATION_TIME_FIELD, creationTime);
                hm.Put(General.DOUBLE_SCORE_ENABLED_FIELD, DoublingEnabled);
                hm.Put(General.CURRENT_PLAYER_FIELD, (int)StoneSpace.StoneColor.White);
                hm.Put(General.CURRENT_STATE_FIELD, (int)BackgammonGame.States.ChoosingStone);
                hm.Put(General.ANIMATION_VALUE_FIELD, true);
                hm.Put(General.REPLAY_FIELD, 0);
                hm.Put(General.OPPONENT_TIME_RAN_OUT_FIELD, false);
                hm.Put(General.DOUBLE_REQUEST_FIELD, false);
                hm.Put(General.DOUBLE_ACCEPTED_FIELD, false);
                hm.Put(General.DOUBLE_DECLINE_FIELD, false);
                return hm;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Game"/> class with the specified host name.
        /// </summary>
        /// <param name="hostName">The host name of the game.</param>
        /// <param name="doublingEnabled">A boolean indicating whether doubling score is enabled or not</param>
        public Game(string hostName, bool doublingEnabled)
        {
            HostName = hostName;
            CreationTime = DateTime.Now;
            DoublingEnabled = doublingEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Game"/> class with the Id of the Firestore document representing the game, and the creation time.
        /// </summary>
        /// <param name="hostName">The host name of the game.</param>
        /// <param name="creationTime">The creation time of the game.</param>
        /// /// <param name="doublingEnabled">A boolean indicating whether doubling score is enabled or not</param>
        /// <param name="id">The Id of the Firestore document representing the game.</param>
        public Game(string hostName, DateTime creationTime, bool doublingEnabled, string id)
        {
            HostName = hostName;
            CreationTime = creationTime;
            DoublingEnabled = doublingEnabled;
            Id = id;
        }

        /// <summary>
        /// Deletes the game document from Firebase Firestore.
        /// </summary>
        public void DeleteDocument()
        {
            FirebaseData fbd = new FirebaseData();
            fbd.DeleteDocument(General.GAMES_COLLECTION, Id);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Game"/> class.
        /// </summary>
        public Game() { }
    }
}