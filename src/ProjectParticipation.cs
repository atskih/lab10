using System;

namespace UniversityLab
{
    public sealed class ProjectParticipation
    {
        private readonly Project project;
        private readonly int hours;

        public ProjectParticipation(Project project, int hours)
        {
            if (hours <= 0)
                throw new ArgumentException("Часы участия должны быть больше нуля.");
            this.project = project;
            this.hours = hours;
        }

        public string Describe()
        {
            return string.Format("{0}, {1} ч", project.Name(), hours);
        }
    }
}
