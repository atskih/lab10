using System;

namespace UniversityLab
{
    public sealed class Course
    {
        private readonly int id;
        private readonly string name;
        private readonly int weeklyDuration;

        public Course(int id, string name, int weeklyDuration)
        {
            if (id <= 0 || weeklyDuration <= 0)
                throw new ArgumentException("Номер курса и часы в неделю должны быть больше нуля.");
            this.id = id;
            this.name = name;
            this.weeklyDuration = weeklyDuration;
        }

        public string Describe()
        {
            return string.Format("№{0} {1}, {2} ч/нед.", id, name, weeklyDuration);
        }
    }
}
