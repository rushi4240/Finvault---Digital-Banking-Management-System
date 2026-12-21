using FinVault.User.Domain.Entities;

namespace FinVault.User.Domain.Tests
{
    public class CustomerTests
    {
        [Fact]
        public void Constructor_WithValidData_ShouldCreateCustomer()
        {
            // Arrange
            string firstName = "Rahul";
            string lastName = "Shinde";
            string email = "rahul@example.com";
            string phoneNumber = "9876543210";
            DateOnly dateOfBirth = new DateOnly(1998, 5, 15);

            // Act
            var customer = new Customer(
                firstName,
                lastName,
                email,
                phoneNumber,
                dateOfBirth);

            // Assert
            Assert.NotEqual(Guid.Empty, customer.Id);
            Assert.Equal(firstName, customer.FirstName);
            Assert.Equal(lastName, customer.LastName);
            Assert.Equal(email, customer.Email);
            Assert.Equal(phoneNumber, customer.PhoneNumber);
            Assert.Equal(dateOfBirth, customer.DateOfBirth);
            Assert.True(customer.IsActive);
        }


        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_WithInvalidFirstName_ShouldThrowArgumentException(
    string? firstName)
        {

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                CreateCustomer(firstName: firstName!);
            });

            Assert.Equal("firstName", exception.ParamName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_WithInvalidLastName_ShouldThrowArgumentException(
    string? lastName)
        {
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                CreateCustomer(lastName: lastName!);
            });

            Assert.Equal("lastName", exception.ParamName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_WithInvalidEmail_ShouldThrowArgumentException(
    string? email)
        {
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                CreateCustomer(email: email!);
            });

            Assert.Equal("email", exception.ParamName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_WithInvalidPhoneNumber_ShouldThrowArgumentException(
    string? phoneNumber)
        {
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                CreateCustomer(phoneNumber: phoneNumber!);
            });

            Assert.Equal("phoneNumber", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithFutureDateOfBirth_ShouldThrowArgumentException()
        {
            // Arrange
            var futureDate = DateOnly
                .FromDateTime(DateTime.UtcNow)
                .AddDays(1);

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                CreateCustomer(dateOfBirth: futureDate);
            });

            Assert.Equal("dateOfBirth", exception.ParamName);
        }

        [Fact]
        public void Constructor_WithDefaultDateOfBirth_ShouldThrowArgumentException()
        {
            // Arrange
            DateOnly defaultDate = default;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                CreateCustomer(dateOfBirth: defaultDate);
            });

            Assert.Equal("dateOfBirth", exception.ParamName);
        }



        [Fact]
        public void Deactivate_WhenCustomerIsActive_ShouldSetIsActiveToFalse()
        {
            // Arrange
            var customer = CreateCustomer();

            // Act
            customer.Deactivate();

            // Assert
            Assert.False(customer.IsActive);
        }

        [Fact]
        public void Activate_WhenCustomerIsInactive_ShouldSetIsActiveToTrue()
        {
            // Arrange
            var customer = CreateCustomer();
            customer.Deactivate();

            // Act
            customer.Activate();

            // Assert
            Assert.True(customer.IsActive);
        }

        [Fact]
        public void Deactivate_WhenCalledMultipleTimes_ShouldRemainInactive()
        {
            // Arrange
            var customer = CreateCustomer();

            // Act
            customer.Deactivate();
            customer.Deactivate();
            customer.Deactivate();

            // Assert
            Assert.False(customer.IsActive);
        }

        [Fact]
        public void Activate_WhenCalledMultipleTimes_ShouldRemainActive()
        {
            // Arrange
            var customer = CreateCustomer();
            customer.Deactivate();

            // Act
            customer.Activate();
            customer.Activate();
            customer.Activate();

            // Assert
            Assert.True(customer.IsActive);
        }

        private static Customer CreateCustomer(
 string firstName = "Rahul",
 string lastName = "Shinde",
 string email = "rahul@example.com",
 string phoneNumber = "9876543210",
 DateOnly? dateOfBirth = null)
        {
            return new Customer(
                firstName,
                lastName,
                email,
                phoneNumber,
                dateOfBirth ?? new DateOnly(1998, 5, 15));
        }

        [Fact]
        public void UpdatePhoneNumber_WithValidNumber_ShouldUpdatePhoneNumber()
        {
            // Arrange
            var customer = CreateCustomer();
            string newPhoneNumber = "9123456780";

            // Act
            customer.UpdatePhoneNumber(newPhoneNumber);

            // Assert
            Assert.Equal(newPhoneNumber, customer.PhoneNumber);
        }

        [Fact]
        public void UpdatePhoneNumber_WithLeadingAndTrailingSpaces_ShouldTrimPhoneNumber()
        {
            // Arrange
            var customer = CreateCustomer();
            string newPhoneNumber = "  9123456780  ";

            // Act
            customer.UpdatePhoneNumber(newPhoneNumber);

            // Assert
            Assert.Equal("9123456780", customer.PhoneNumber);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void UpdatePhoneNumber_WithInvalidNumber_ShouldThrowExceptionAndPreserveOriginalNumber(
    string? newPhoneNumber)
        {
            // Arrange
            var customer = CreateCustomer();
            string originalPhoneNumber = customer.PhoneNumber;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                customer.UpdatePhoneNumber(newPhoneNumber!);
            });

            Assert.Equal("phoneNumber", exception.ParamName);
            Assert.Equal(originalPhoneNumber, customer.PhoneNumber);
        }

        [Fact]
        public void UpdateProfile_WithValidData_ShouldUpdateCustomerProfile()
        {
            // Arrange
            var customer = CreateCustomer();

            string firstName = "Amit";
            string lastName = "Patil";
            string email = "amit@example.com";
            string phoneNumber = "9123456780";

            // Act
            customer.UpdateProfile(
                firstName,
                lastName,
                email,
                phoneNumber);

            // Assert
            Assert.Equal(firstName, customer.FirstName);
            Assert.Equal(lastName, customer.LastName);
            Assert.Equal(email, customer.Email);
            Assert.Equal(phoneNumber, customer.PhoneNumber);
        }

        [Fact]
        public void UpdateProfile_WithInvalidPhoneNumber_ShouldPreserveOriginalProfile()
        {
            // Arrange
            var customer = CreateCustomer();

            string originalFirstName = customer.FirstName;
            string originalLastName = customer.LastName;
            string originalEmail = customer.Email;
            string originalPhoneNumber = customer.PhoneNumber;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
            {
                customer.UpdateProfile(
                    "Amit",
                    "Patil",
                    "amit@example.com",
                    "");
            });

            Assert.Equal("phoneNumber", exception.ParamName);

            Assert.Equal(originalFirstName, customer.FirstName);
            Assert.Equal(originalLastName, customer.LastName);
            Assert.Equal(originalEmail, customer.Email);
            Assert.Equal(originalPhoneNumber, customer.PhoneNumber);
        }
    }
}
