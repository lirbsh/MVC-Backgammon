using Android.App;
using System;
using Firebase.Firestore;
using System.Collections.Generic;
using Firebase.Auth;
using Firebase;
using Android.Gms.Tasks;
using Java.Util;

namespace Backgammon
{
    /// <summary>
    /// Handles interactions with Firebase Authentication and Firestore database in the app.
    /// </summary>
    public class FirebaseData
    {
        private readonly FirebaseAuth auth;
        private readonly FirebaseFirestore firestore;

        /// <summary>
        /// Initializes a new instance of the <see cref="FirebaseData"/> class.
        /// </summary>
        public FirebaseData()
        {
            Firebase.FirebaseApp app = FirebaseApp.InitializeApp(Application.Context);
            if (app is null)
            {
                FirebaseOptions options = GetMyOptions();
                app = Firebase.FirebaseApp.InitializeApp(Application.Context, options);
            }
            auth = FirebaseAuth.Instance;
            firestore = FirebaseFirestore.GetInstance(app);
        }

        /// <summary>
        /// Gets FirebaseOptions with project-specific configuration.
        /// </summary>
        /// <returns>FirebaseOptions with project-specific configuration.</returns>
        private FirebaseOptions GetMyOptions()
        {
            return new FirebaseOptions.Builder()
                    .SetProjectId("backgammon-5d354")
                    .SetApplicationId("1:875494152276:android:a8afd3ac9c2f17b3ae35c1")
                    .SetApiKey("AIzaSyBsTH5qsvSCh9B-wJuoKZdHk9Nc2HNRtu4")
                    .SetStorageBucket("backgammon-5d354.appspot.com")
                    .Build();
        }

        /// <summary>
        /// Registers a new user on Firebase Authentication.
        /// </summary>
        /// <param name="email">User's email.</param>
        /// <param name="password">User's password.</param>
        /// <returns>A task representing the asynchronous registration process.</returns>
        public Task Register(string email, string password)
        {
            return auth.CreateUserWithEmailAndPassword(email, password);
        }

        /// <summary>
        /// Logs in a user on Firebase Authentication.
        /// </summary>
        /// <param name="email">User's email.</param>
        /// <param name="password">User's password.</param>
        /// <returns>A task representing the asynchronous login process.</returns>
        public Task Login(string email, string password)
        {
            return auth.SignInWithEmailAndPassword(email, password);
        }

        /// <summary>
        /// Gets the current user's ID from Firebase Authentication.
        /// </summary>
        /// <returns>The user's ID or an empty string if not authenticated.</returns>
        public string GetUserId()
        {
            return auth.CurrentUser is null ? string.Empty : auth.CurrentUser.Uid;
        }

        /// <summary>
        /// Sends a password reset email to the specified email address using Firebase Authentication.
        /// </summary>
        /// <param name="email">The email address for which to send the password reset email.</param>
        /// <returns>A task representing the asynchronous operation of sending the password reset email.</returns>
        public Task ResetPassword(string email)
        {
            return auth.SendPasswordResetEmail(email);
        }

        /// <summary>
        /// Sets a document in a specified collection with a custom document ID and data.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="docId">The custom document ID.</param>
        /// <param name="hm">The data to set in the document as a HashMap.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task SetDocument(string cName, string docId, HashMap hm)
        {
            return firestore.Collection(cName).Document(docId).Set(hm);
        }

        /// <summary>
        /// Sets a document in a specified collection with data automatically generated document ID.
        /// Returns the new document ID through the out parameter.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="newId">The new document ID (output parameter).</param>
        /// <param name="hm">The data to set in the document as a HashMap.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task SetDocument(string cName, out string newId, HashMap hm)
        {
            Task t;
            DocumentReference dr = firestore.Collection(cName).Document();
            newId = dr.Id;
            t = dr.Set(hm);
            return t;
        }

        /// <summary>
        /// Deletes a document with a specified ID from a collection.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="docId">The ID of the document to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task DeleteDocument(string cName, string docId)
        {
            return firestore.Collection(cName).Document(docId).Delete();
        }

        /// <summary>
        /// Retrieves a document with a specified ID from a collection.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="docId">The ID of the document to retrieve.</param>
        /// <returns>A task representing the asynchronous operation with the retrieved document.</returns>
        public Task GetDocument(string cName, string docId)
        {
            return firestore.Collection(cName).Document(docId).Get();
        }

        /// <summary>
        /// Retrieves all documents from a specified collection.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <returns>A task representing the asynchronous operation with the retrieved collection.</returns>
        public Task GetCollection(string cName)
        {
            return firestore.Collection(cName).Get();
        }

        /// <summary>
        /// Increments the value of a specified field in a document by a given amount.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="docId">The ID of the document containing the field to increment.</param>
        /// <param name="fName">The name of the field to increment.</param>
        /// <param name="incrementBy">The amount to increment the field by.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task IncrementField(string cName, string docId, string fName, double incrementBy)
        {
            return firestore.Collection(cName).Document(docId).Update(fName, FieldValue.Increment(incrementBy));
        }

        /// <summary>
        /// Adds a snapshot listener to a specified collection, registering an activity as the listener.
        /// </summary>
        /// <param name="activity">The activity to register as a snapshot listener.</param>
        /// <param name="cName">The name of the collection.</param>
        /// <returns>An object representing the registration of the snapshot listener.</returns>
        public IListenerRegistration AddSnapshotListener(Firebase.Firestore.IEventListener listener, string cName)
        {
            return firestore.Collection(cName).AddSnapshotListener(listener);
        }

        /// <summary>
        /// Adds a snapshot listener to a specified document in a collection, providing a custom listener.
        /// </summary>
        /// <param name="listener">The custom listener for snapshot events.</param>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="docId">The ID of the document.</param>
        /// <returns>An object representing the registration of the snapshot listener.</returns>
        public IListenerRegistration AddSnapshotListener(Firebase.Firestore.IEventListener listener, string cName, string docId)
        {
            return firestore.Collection(cName).Document(docId).AddSnapshotListener(listener);
        }

        /// <summary>
        /// Gets documents in a collection that match a specified field value.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="fName">The name of the field to filter by.</param>
        /// <param name="fValue">The value to filter documents by.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task GetEqualToDocs(string cName, string fName, Java.Lang.Object fValue)
        {
            return firestore.Collection(cName).WhereEqualTo(fName, fValue).Get();
        }

        /// <summary>
        /// Updates a document in a specified collection with custom data.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="docId">The ID of the document to update.</param>
        /// <param name="data">The dictionary containing updated field-value pairs.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UpdateDocument(string cName, string docId, IDictionary<string, Java.Lang.Object> data)
        {
            return firestore.Collection(cName).Document(docId).Update(data);
        }

        /// <summary>
        /// Updates a document in a specified collection with a new value for a specific field.
        /// </summary>
        /// <param name="cName">The name of the collection.</param>
        /// <param name="docId">The ID of the document to update.</param>
        /// <param name="fName">The name of the field to update.</param>
        /// <param name="fValue">The new value for the specified field.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UpdateDocument(string cName, string docId, string fName, Java.Lang.Object fValue)
        {
            return firestore.Collection(cName).Document(docId).Update(fName, fValue);
        }

        /// <summary>
        /// Converts a DateTime object to a Firestore Timestamp.
        /// </summary>
        /// <param name="dt">The DateTime object to convert.</param>
        /// <returns>A Firestore Timestamp representing the input DateTime.</returns>
        public static Java.Sql.Timestamp DateTimeToFirestoreTimestamp(DateTime dt)
        {
            dt = TimeZoneInfo.ConvertTimeToUtc(dt);
            DateTime ofset = new DateTime(1970, 1, 1);
            TimeSpan ts = dt - new DateTime(ofset.Ticks);
            return new Java.Sql.Timestamp((long)ts.TotalMilliseconds);
        }

        /// <summary>
        /// Converts a Firestore Timestamp to a DateTime object.
        /// </summary>
        /// <param name="ts">The Firestore Timestamp to convert.</param>
        /// <returns>A DateTime object representing the input Firestore Timestamp.</returns>
        public static DateTime FirestoreTimestampToDateTime(Timestamp ts)
        {
            Date d = ts.ToDate();
            DateTime dt = new DateTime(1970, 1, 1);
            dt = dt.AddMilliseconds(d.Time);
            return TimeZoneInfo.ConvertTimeFromUtc(dt, TimeZoneInfo.Local);
        }
    }
}