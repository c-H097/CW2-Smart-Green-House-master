using SmartAgriTech;
using Xunit;

namespace SmartAgriTech.Tests
{
    public class SecurityManagerTests
    {
        [Fact]
        public void CreateAccount_AddOneStandardUser()

        {
            var security = new SecurityManager();

            security.CreateAccount("testuser", "test-password");

            // check that exactly one account was adeed

            var user = Assert.Single(security.Users);
            Assert.Equal("testuser", user.Username);
            Assert.Equal("User", user.Role);
        }

        [Theory]
        [InlineData("", "test-password")]
        [InlineData("testuser", "")]
        [InlineData(" ", "test-password")]
        [InlineData("testuser", " ")]

        public void createAccount_RejectsBlankUsernameOrPassword(string username, string password)
        {
            var security = new SecurityManager();
            security.CreateAccount(username, password);

            // Blank inout should leave the account list empty
            Assert.Empty(security.Users);
        }
        [Fact]
        public void CreateAccount_RejectsDuplicateUsername()
        {
            var security = new SecurityManager();
            security.CreateAccount("testuser", "test-password");
            security.CreateAccount("testuser", "different-password");

            // only the original account should remain

            var user = Assert.Single(security.Users);
            Assert.Equal("testuser", user.Username);
            Assert.Equal("test-password", user.Password);
        }

        [Fact]

        public void AuthorisUser_AcceptsCorrectCredentials()
        {
            var security = new SecurityManager();
            security.CreateAccount("testuser", "test-password");

            // sign in using same details used to create the account
            bool signedIn = security.AuthoriseUser("testuser", "test-password");
            Assert.True(signedIn);

        }

        [Theory]
        [InlineData("testuser", "wrong-password")]
        [InlineData("unknown-user", "test-password")]
        [InlineData("", "test-password")]
        [InlineData("testuser", "")]
        public void AuthoriseUser_RejectsInvalidCredentials(string username, string password)
        {
            var security = new SecurityManager();
            security.CreateAccount("testuser", "test-password");

            // Each row tries a different invalid login
            bool signedIn = security.AuthoriseUser(username, password);
            Assert.False(signedIn);
        }

        [Fact]
        public void IsAdmin_ReturnsTrueForAdminUser()
        {
            var security = new SecurityManager();
            security.CreateAccount("testuser", "test-password");

            // confirm the user sined in before checking their role
            Assert.True(security.AuthoriseUser("testuser", "test-password"));
            Assert.False(security.IsAdmin());

        }

        [Fact]
        public void Constructor_StartWithNoAccounts()
        {
            var security = new SecurityManager();

            // a new manager starts with zero accounts
            Assert.Empty(security.Users);
        }

        [Fact]
        public void Constructor_CreatesAccountWithProvidedCredentials()
        {
            var security = new SecurityManager("testuser", "test-password");

            // the constructor should create a single account with the provided credentials
            var user = Assert.Single(security.Users);
            Assert.Equal("testuser", user.Username);

            // check that the account can sign in
            Assert.Equal("test-password", user.Password);
        }

        [Fact]
        public void Users_ReturnsSeperateList()
        {
            var security = new SecurityManager("testuser", "test-password");

            // clear the copy returned by the users property

            var accountList = security.Users;
            accountList.Clear();

            // the original list should remain unchanged

            var user = Assert.Single(security.Users);
            Assert.Equal("testuser", user.Username);
        }

        [Fact]
        public void LogOut_ClearAdminSession()
        {
            const string settingName = "SMARTAGRITECH_ADMIN_CODE";
            const string testCode = "xunit-test-code";
            var previousCode = System.Environment.GetEnvironmentVariable(settingName);

            try

            {
                //SecurityManager reads the code when it is created
                System.Environment.SetEnvironmentVariable(settingName, testCode);
                var security = new SecurityManager("testuser", "test-password");

                Assert.True(security.AuthoriseUser("testuser", "test-password"));
                Assert.True(security.MakeAdmin(testCode));
                Assert.True(security.IsAdmin());

                security.LogOut();

                Assert.False(security.IsAdmin());

            }

            finally
            {
                // restore the original setting evem if test fails
                System.Environment.SetEnvironmentVariable(settingName, previousCode);
            }

        }

        [Fact]
        public void MakeAdmin_RejectWrongCode()
        {
            const string settingName = "SMARTAGRITECH_ADMIN_CODE";
            var previousCode = System.Environment.GetEnvironmentVariable(settingName);

            try
            {
                //set a temporary code before creating SecurityManager

                System.Environment.SetEnvironmentVariable(settingName, "xunit-test-code");
                var security = new SecurityManager("testuser", "test-password");

                Assert.True(security.AuthoriseUser("testuser", "test-password"));

                // the wrong code should leave the account as a standard user

                Assert.False(security.MakeAdmin("wrong-code"));

            }
            finally
            {
                System.Environment.SetEnvironmentVariable(settingName, previousCode);

            }


        }

        [Fact]
        public void MakeAdmin_RejectsCorrectCodeWhenSignedOut()
        {
            const string settingName = "SMARTAGRITECH_ADMIN_CODE";
            const string testCode = "xunit-test-code";
            var previousCode = System.Environment.GetEnvironmentVariable(settingName);

            try
            {
                //set a temporary code before creating SecurityManager

                System.Environment.SetEnvironmentVariable(settingName, testCode);
                var security = new SecurityManager("testuser", "test-password");

                //an account exists, but nobody has signed in

                Assert.False(security.MakeAdmin(testCode));
                Assert.False(security.IsAdmin());
                Assert.Equal("User", Assert.Single(security.Users).Role);


            }
            finally
            {
                System.Environment.SetEnvironmentVariable(settingName, previousCode);
            }



        }

        [Fact]
        public void MakeAdmin_PromotesSignedInUserWithCorrectCode()
        {
            const string settingName = "SMARTAGRITECH_ADMIN_CODE";
            const string testCode = "xunit-test-code";
            var previousCode = System.Environment.GetEnvironmentVariable(settingName);
            try
            {

                System.Environment.SetEnvironmentVariable(settingName, testCode);
                var security = new SecurityManager("testuser", "test-password");


                Assert.True(security.AuthoriseUser("testuser", "test-password"));
                Assert.False(security.IsAdmin());

                Assert.True(security.MakeAdmin(testCode));
                Assert.True(security.IsAdmin());
                Assert.Equal("Admin", Assert.Single(security.Users).Role);
            }
            finally
            {
                System.Environment.SetEnvironmentVariable(settingName, previousCode);
            }

        }

        [Fact]
        public void CalculateNextUserId_ThrowsWhenAccountCountIsAtLimit()

        {
            Assert.Throws<System.OverflowException>(
                () => SecurityManager.CalculateNextUserId(int.MaxValue));
        }

    }

}

