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
    /// <summary>
    /// Represents a player in the game.
    /// </summary>
    public class Player : User
    {
        private const int START_PIP = 167;
        public StoneSpace.StoneColor PlayerColor { get; set; }
        public int Score { get; set; }
        public int Pip { get; set; }
        public int WinCount { get; set; }
        public bool HasWon => Score == Board.AMOUNT_OF_STONES;
        public bool HasRemovedStone => Score != 0; 

        /// <summary>
        /// Initializes a new instance of the <see cref="Player"/> class with the specified name and stone color.
        /// </summary>
        /// <param name="name">The name of the player.</param>
        /// <param name="playerColor">The color of the player's stones.</param>
        public Player(string name, StoneSpace.StoneColor playerColor) : base(name) 
        {
            PlayerColor = playerColor;
            WinCount = 0;
            InitData();
        }

        /// <summary>
        /// Sets the player's data to its initial state
        /// </summary>
        public void InitData()
        {
            Score = 0;
            Pip = START_PIP;
        }
    }
}