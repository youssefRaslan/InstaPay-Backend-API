using InstaPay.Models;
using Microsoft.AspNetCore.Identity;
using System.Text.RegularExpressions;

namespace instapay.model
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; private set; }
        public Customer? Customer { get; private set; }

        public BankAccount? BankAccount { get; private set; }

        public void SetFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name cannot be empty.");

            if (fullName.Trim().Length < 3)
                throw new ArgumentException("Full name must be at least 3 characters.");

            FullName = fullName.Trim();
        }

        public void SetPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number is required.");

            if (!Regex.IsMatch(phoneNumber, @"^01[0125]\d{8}$"))
                throw new ArgumentException("Phone number must start with 010, 011, 012, or 015 and be 11 digits.");

            PhoneNumber = phoneNumber;
        }

    }
}