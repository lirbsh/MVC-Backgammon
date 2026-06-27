using Android.App;
using Android.Content;

namespace Backgammon
{
    /// <summary>
    /// Provides methods for storing and retrieving string data using SharedPreferences.
    /// </summary>
    public class SpData
    {
        private const string FILE_NAME = "sp.data";
        private readonly ISharedPreferences sp;
        private readonly ISharedPreferencesEditor editor;

        /// <summary>
        /// Initializes a new instance of the <see cref="SpData"/> class.
        /// </summary>
        public SpData()
        {
            sp = Application.Context.GetSharedPreferences(FILE_NAME, FileCreationMode.Private);
            editor = sp.Edit();
        }

        /// <summary>
        /// Stores a string value with the specified key.
        /// </summary>
        /// <param name="key">The key to associate with the value.</param>
        /// <param name="value">The string value to store.</param>
        /// <returns><c>true</c> if the value was successfully committed; otherwise, false.</returns>
        public bool PutString(string key, string value)
        {
            editor.PutString(key, value);
            return editor.Commit();
        }

        /// <summary>
        /// Retrieves a string value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the desired value.</param>
        /// <param name="defValue">The default value to return if the key does not exist.</param>
        /// <returns>The string value associated with the specified key, or <paramref name="defValue"/> if the key does not exist.</returns>
        public string GetString(string key, string defValue)
        {
            return sp.GetString(key, defValue);
        }
    }
}