using SmartAgriTech;
using Xunit;

namespace SmartAgriTech.Tests

{
    public class UserTests
    {
        [Fact]
        public void Constructor_StoresAllFourValues()
        {
            // create a test account with 4 known values
            var user = new User(1, "testuser", "test-password", "user");

            // check that the constructor saved each value

            Assert.Equal(1, user.UserId);
            Assert.Equal("testuser", user.Username);
            Assert.Equal("test-password", user.Password);
            Assert.Equal("user", user.Role);


        }
        [Fact]
        public void properties_CanBeReadAndUpdated()
        {
            // create a test account with 4 known values
            var user = new User(1, "testuser", "test-password", "user");
            // update each property to a new value
            user.UserId = 2;
            user.Username = "updateduser";
            user.Password = "updated-test-password";
            user.Role = "Admin";
            // check that the new values were saved correctly
            Assert.Equal(2, user.UserId);
            Assert.Equal("updateduser", user.Username);
            Assert.Equal("updated-test-password", user.Password);
            Assert.Equal("Admin", user.Role);
        }

        [Fact]
        public void Constructor_RejectsZeroUserId()
        {
            // check that the constructor throws an exception for a zero ID
            Assert.Throws<System.ArgumentOutOfRangeException>(
            
                () => new User(0, "testuser", "test-password", "User"));
            }
        }

    }


