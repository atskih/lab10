using System;

namespace UniversityLab
{
    public sealed class AdministrativeStaff : Employee
    {
        public AdministrativeStaff(string socialSecurityNumber, string name, string email)
            : base(socialSecurityNumber, name, email) {}
    }
}
