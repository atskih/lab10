using System;
using System.Globalization;

namespace UniversityLab
{
    public sealed class Project
    {
        private readonly string name;
        private readonly DateTime startingDate;
        private readonly DateTime endDate;

        public Project(string name, DateTime startingDate, DateTime endDate)
        {
            if (endDate < startingDate)
                throw new ArgumentException("Дата окончания должна быть не раньше начала проекта.");
            this.name = name;
            this.startingDate = startingDate;
            this.endDate = endDate;
        }

        public string Name()
        {
            return name;
        }

        public string Describe()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "{0} ({1:dd.MM.yyyy} — {2:dd.MM.yyyy})", name, startingDate, endDate);
        }
    }
}
