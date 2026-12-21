

namespace FinVault.User.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; }

        public string FirstName { get; private set; }

        public string LastName { get; private set; }

        public string Email { get; private set; }

        public string PhoneNumber { get; private set; }

        public DateOnly DateOfBirth { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public Customer(
            string firstName,
            string lastName,
            string email,
            string phoneNumber,
            DateOnly dateOfBirth)
        {
            ValidateFirstName(firstName);
            ValidateLastName(lastName);
            ValidateEmail(email);
            ValidatePhoneNumber(phoneNumber);

            if (dateOfBirth == default ||
                dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new ArgumentException(
                    "Invalid date of birth.",
                    nameof(dateOfBirth));
            }

            Id = Guid.NewGuid();
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim();
            PhoneNumber = phoneNumber.Trim();
            DateOfBirth = dateOfBirth;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void UpdatePhoneNumber(string newPhoneNumber)
        {
            ValidatePhoneNumber(newPhoneNumber);
            PhoneNumber = newPhoneNumber.Trim();

        }

        public void UpdateProfile(
  string firstName,
  string lastName,
  string email,
  string phoneNumber)
        {
            // Validate all inputs
            ValidateFirstName(firstName);
            ValidateLastName(lastName);
            ValidateEmail(email);
            ValidatePhoneNumber(phoneNumber);

            // Update customer state
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim();
            PhoneNumber = phoneNumber.Trim();
        }

        private static void ValidateFirstName(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException(
                    "First name is required.",
                    nameof(firstName));
            }
        }

        private static void ValidateLastName(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException(
                    "Last name is required.",
                    nameof(lastName));
            }
        }

        private static void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException(
                    "Email is required.",
                    nameof(email));
            }
        }
        private static void ValidatePhoneNumber(
  string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new ArgumentException(
                    "Phone number is required.",
                    nameof(phoneNumber));
            }
        }

    }
}
