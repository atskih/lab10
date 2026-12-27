using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityLab
{
    public sealed class Lecturer : Researcher
    {
        private readonly List<Course> courses = new List<Course>();

        public Lecturer(string socialSecurityNumber, string name, string email,
                        string researchArea, Institute firstInstitute)
            : base(socialSecurityNumber, name, email, researchArea, firstInstitute) {}

        public void AssignCourse(Course course)
        {
            courses.Add(course);
        }

        public override string Describe()
        {
            var text = new StringBuilder(base.Describe());
            foreach (Course course in courses)
                text.AppendLine().Append("    Ведёт: ").Append(course.Describe());
            return text.ToString();
        }
    }
}
