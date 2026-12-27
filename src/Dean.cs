using System;

namespace UniversityLab
{
    public sealed class Dean : Employee
    {
        public Dean(string socialSecurityNumber, string name, string email)
            : base(socialSecurityNumber, name, email) {}
    }
}
