using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityLab
{
    public class Researcher : Employee
    {
        private readonly string researchArea;
        private readonly List<Institute> institutes = new List<Institute>();
        private readonly Dictionary<Project, ProjectParticipation> participations =
            new Dictionary<Project, ProjectParticipation>();

        public Researcher(string socialSecurityNumber, string name, string email,
                          string researchArea, Institute firstInstitute)
            : base(socialSecurityNumber, name, email)
        {
            this.researchArea = researchArea;
            AddInstitute(firstInstitute);
        }

        public void AddInstitute(Institute institute)
        {
            if (institute == null)
                throw new ArgumentException("Кафедра не найдена.");
            if (institutes.Contains(institute))
                throw new ArgumentException("Сотрудник уже прикреплён к этой кафедре.");
            institutes.Add(institute);
        }

        public void JoinProject(Project project, int hours)
        {
            if (participations.ContainsKey(project))
                throw new ArgumentException("Участие в этом проекте уже зарегистрировано.");
            participations.Add(project, new ProjectParticipation(project, hours));
        }

        public override string Describe()
        {
            var text = new StringBuilder(base.Describe());
            text.AppendLine().Append("    Область: ").Append(researchArea);
            foreach (Institute institute in institutes)
                text.AppendLine().Append("    Кафедра: ").Append(institute.Name());
            foreach (ProjectParticipation participation in participations.Values)
                text.AppendLine().Append("    Проект: ").Append(participation.Describe());
            return text.ToString();
        }
    }
}
