
namespace SmartAgriTech
{
    // represents one employee account in the greenhouse app.
    public class User
    {
        // private fields hold details of the user account.
        private int userId;
        private string username;
        private string password;
        private string role;

        // read or update the employee's ID.
        public int UserId
        {
            get { return userId; }
            set { userId = value; }
        }

        // read or update the employee's username.
        public string Username
        {
            get { return username; }
            set { username = value; }
        }

            // read or update the employee's password.
            public string Password
        {
            get { return password; }
            set { password = value; }
        }

        // read or update the employee's role.

        public string Role
        {
            get { return role; }
            set { role = value; }
        }

        // Set the 4 values when a new user is created.

        public User(int id, string name, string pass, string userRole)
        {
            // reject IDs of zero or less
            if (id<=0)

            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(id), "User ID must be greater than zero.");
            }
            this.userId = id;
            this.username = name;
            this.password = pass;
            this.role = userRole;
        }


    }

}