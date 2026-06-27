using Android.Gms.Tasks;
using Java.Util;

namespace Backgammon
{
    /// <summary>
    /// Represents a user in the app, handling authentication and user data.
    /// </summary>
    public class User
    {
        public enum EnterStates
        {
            Login,
            Register
        }
        private readonly FirebaseData fbd;
        private readonly SpData spd;
        private HashMap Hm
        {
            get
            {
                HashMap hm = new HashMap();
                hm.Put(General.USERNAME_FIELD, Name);
                return hm;
            }
        }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public EnterStates EnterState { get; set; }
        public string Id => fbd.GetUserId();
        public bool HasLoggedIn => Email != string.Empty;


        /// <summary>
        /// Initializes a new instance of the User class with default values.
        /// </summary>
        public User() 
        {
            fbd = new FirebaseData();
            spd = new SpData();
            Email = spd.GetString(General.KEY_EMAIL, string.Empty);
            Password = spd.GetString(General.KEY_PASSWORD, string.Empty);
            EnterState = EnterStates.Register;
        }

        /// <summary>
        /// Initializes a new instance of the User class with a specified name.
        /// </summary>
        /// <param name="name">The user's name.</param>
        public User(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Saves user information locally in Shared Preference and, if in registration state, to Firebase.
        /// </summary>
        public void SaveInformation()
        {
            if (EnterState == EnterStates.Register)
                fbd.SetDocument(General.USERNAMES_COLLECTION, Id, Hm);
            spd.PutString(General.KEY_EMAIL, Email);
            spd.PutString(General.KEY_PASSWORD, Password);
        }

        /// <summary>
        /// Changes the current state for entering the app between Login and Register.
        /// </summary>
        public void ChangeEnterState()
        {
            EnterState = EnterState == EnterStates.Login ? EnterStates.Register : EnterStates.Login;
        }

        /// <summary>
        /// Registers the user on Firebase.
        /// </summary>
        /// <returns>A task representing the asynchronous registration process.</returns>
        private Task RegisterUser()
        {
            return fbd.Register(Email, Password);
        }

        /// <summary>
        /// Logs in the user on Firebase.
        /// </summary>
        /// <returns>A task representing the asynchronous login process.</returns>
        private Task LoginUser() 
        {
            return fbd.Login(Email, Password);
        }

        /// <summary>
        /// Gets the user's name from Firebase.
        /// </summary>
        /// <returns>A task representing the asynchronous process of retrieving the username.</returns>
        public Task GetName()
        {
            return fbd.GetDocument(General.USERNAMES_COLLECTION, Id);
        }

        /// <summary>
        /// Initiates the process of resetting the user's password on Firebase.
        /// </summary>
        /// <returns>A task representing the asynchronous process of resetting the password.</returns>
        public Task ResetPassword()
        {
            return fbd.ResetPassword(Email);
        }

        /// <summary>
        /// Initiates the process of entering the app by either logging in or registering the user on Firebase.
        /// </summary>
        /// <returns>A task representing the asynchronous process of entering the app.</returns>
        public Task EnterApp()
        {
            Task task;
            if (EnterState == EnterStates.Login)
                task = LoginUser();
            else
                task = RegisterUser();
            return task;
        }
        /// <summary>
        /// Saves the user's name in the Shared Preferences
        /// </summary>
        public void SaveName()
        {
            spd.PutString(General.KEY_NAME, Name);
        }
    }
}