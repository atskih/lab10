using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityLab
{
    public sealed class Faculty
    {
        private readonly string name;
        private readonly Dean dean;
        private readonly Dictionary<string, Institute> institutes = new Dictionary<string, Institute>();

        public Faculty(string name, Dean dean)
        {
            this.name = name;
            this.dean = dean;
        }

        public Dean Dean()
        {
            return dean;
        }

        public void AddInstitute(Institute institute)
        {
            institutes.Add(institute.Name(), institute);
        }

        public Institute FindInstitute(string name)
        {
            Institute institute;
            institutes.TryGetValue(name, out institute);
            return institute;
        }

        public string Describe()
        {
            var text = new StringBuilder(name + ". Декан: " + dean.Describe());
            foreach (Institute institute in institutes.Values)
                text.AppendLine().Append("    Кафедра: ").Append(institute.Describe());
            return text.ToString();
        }
    }
}
