using System;
using System.Text.RegularExpressions;

namespace UniversityLab
{
    public abstract class Employee
    {
        private readonly string socialSecurityNumber;
        private readonly string name;
        private readonly string email;

        protected Employee(string socialSecurityNumber, string name, string email)
        {
            if (!Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                throw new ArgumentException("Введите корректный электронный адрес.");
            this.socialSecurityNumber = socialSecurityNumber;
            this.name = name;
            this.email = email;
        }

        public string SocialSecurityNumber()
        {
            return socialSecurityNumber;
        }

        public virtual string Describe()
        {
            return string.Format("{0} [{1}], {2}", name, socialSecurityNumber, email);
        }
    }
}
