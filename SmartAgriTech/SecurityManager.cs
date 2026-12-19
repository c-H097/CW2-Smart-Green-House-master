using System;
using System.Collections.Generic;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("SmartAgriTech.Tests")]



namespace SmartAgriTech
{
    public class SecurityManager
    {
        //store accounts created while app is runnning
        private readonly List<User> users = new List<User>();

        //holds the signed in employee. null means nobody is signed in

        private User? currentUser;

        // read the admin code from the app's enviroment settings

        private readonly string adminCode =

            Environment.GetEnvironmentVariable("SMARTAGRITECH_ADMIN_CODE") ?? "";

        // return a copy co callers cannot add or remove accounts
        // from original list.
        public List<User> Users => new List<User>(users);

        //Start with an empty account 
        public SecurityManager()

        {


        }



        public SecurityManager(string user, string pass)
        {
            CreateAccount(user, pass);

        }
        // create a new employee account 

        public bool CreateAccount(string username, string password)
        {
            // skip blank usernames and passwords
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {

                return false;
            }

            username = username.Trim();

            // each username can only be used once

            if (users.Exists(user => user.Username == username))
            {
                return false;
            }

            int nextUserId = CalculateNextUserId(users.Count);
            users.Add(new User(nextUserId, username, password, "User"));
            return true;

        }

        //throw an exception if the next id exceedes the largest int

        internal static int CalculateNextUserId(int accountCount)
        {
            return checked(accountCount + 1);

        }


        public bool AuthoriseUser(string username, string password)
        {

            // clear the previous login before checking the new one
            currentUser = null;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;


            }
            username = username.Trim();

            // save the matching account as the signed-in user

            currentUser = users.Find(user => user.Username == username && user.Password == password);

            return currentUser != null;

        }
        //sign out the current user
        public void LogOut()
        {
            currentUser = null;
        }

        //check whether the signed in user has the admin role
        public bool IsAdmin()
        {
            return currentUser?.Role == "Admin";
        }

        // promote the signed in user when they provide the confirmed admin code
        public bool MakeAdmin(string Code)
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(adminCode) || Code != adminCode)
            {
                return false;
            }

            currentUser.Role = "Admin";
            return true;

        }




    }

} 




