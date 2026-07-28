using instapay.model;
using System.Text.RegularExpressions;

namespace instapay.model
{
    public class Customer
    {
        public int Id { get; private set; }

        public DateTime DateOfBirth { get; private set; }

        // Age بقت computed مش مخزنة
        public int Age =>
            DateTime.Today.Year - DateOfBirth.Year -
            (DateTime.Today.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);

        public string NationalId { get; private set; }

        public string? Address { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public string AppUserId { get; private set; }

        public AppUser AppUser { get; private set; }

        // EF Core محتاج constructor فاضي (protected عشان محدش يستخدمه غير الـ ORM)
        protected Customer() { }

        public Customer(AppUser appUser, DateTime dateOfBirth, string nationalId, string? address = null)
        {
            SetAppUser(appUser);
            SetDateOfBirth(dateOfBirth);
            SetNationalId(nationalId);
            SetAddress(address);
            CreatedAt = DateTime.UtcNow;
        }

        private void SetAppUser(AppUser appUser)
        {
            AppUser = appUser ?? throw new ArgumentException("AppUser is required.");
            AppUserId = appUser.Id;
        }

        public void SetDateOfBirth(DateTime dateOfBirth)
        {
            if (dateOfBirth >= DateTime.Today)
                throw new ArgumentException("Date of birth must be in the past.");

            var age = DateTime.Today.Year - dateOfBirth.Year -
                (DateTime.Today.DayOfYear < dateOfBirth.DayOfYear ? 1 : 0);

            if (age < 18)
                throw new ArgumentException("Customer must be at least 18 years old.");

            DateOfBirth = dateOfBirth;
        }

        public void SetNationalId(string nationalId)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("National ID is required.");

            if (!Regex.IsMatch(nationalId, @"^\d{14}$"))
                throw new ArgumentException("National ID must be exactly 14 digits.");

            NationalId = nationalId;
        }

        public void SetAddress(string? address)
        {
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
        }

    
    }
}