using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityLab
{
    public sealed class University
    {
        private readonly Dictionary<string, Faculty> faculties = new Dictionary<string, Faculty>();
        private readonly Dictionary<string, Employee> employees = new Dictionary<string, Employee>();
        private readonly Dictionary<string, Project> projects = new Dictionary<string, Project>();
        private readonly Dictionary<int, Course> courses = new Dictionary<int, Course>();

        public University() {}

        public void RegisterEmployee(Employee employee)
        {
            string code = employee.SocialSecurityNumber();
            if (employees.ContainsKey(code))
                throw new ArgumentException("Сотрудник с таким социальным кодом уже зарегистрирован.");
            employees.Add(code, employee);
        }

        public void AddFaculty(string name, string deanCode)
        {
            if (faculties.ContainsKey(name))
                throw new ArgumentException("Факультет с таким названием уже существует.");
            Employee employee;
            employees.TryGetValue(deanCode, out employee);
            Dean dean = employee as Dean;
            if (dean == null)
                throw new ArgumentException("По этому коду декан не найден.");
            foreach (Faculty existing in faculties.Values)
                if (existing.Dean() == dean)
                    throw new ArgumentException("Этот декан уже возглавляет другой факультет.");
            faculties.Add(name, new Faculty(name, dean));
        }

        public void AddInstitute(string facultyName, string name, string address)
        {
            Faculty faculty;
            if (!faculties.TryGetValue(facultyName, out faculty))
                throw new ArgumentException("Факультет не найден.");
            if (FindInstitute(name) != null)
                throw new ArgumentException("Кафедра с таким названием уже существует.");
            faculty.AddInstitute(new Institute(name, address));
        }

        public void AttachResearcher(string code, string instituteName)
        {
            Employee employee;
            employees.TryGetValue(code, out employee);
            Researcher researcher = employee as Researcher;
            if (researcher == null)
                throw new ArgumentException("По этому коду научный сотрудник не найден.");
            researcher.AddInstitute(FindInstitute(instituteName));
        }

        public void RegisterProject(Project project)
        {
            if (projects.ContainsKey(project.Name()))
                throw new ArgumentException("Проект с таким названием уже зарегистрирован.");
            projects.Add(project.Name(), project);
        }

        public void RegisterParticipation(string code, string projectName, int hours)
        {
            Employee employee;
            employees.TryGetValue(code, out employee);
            Researcher researcher = employee as Researcher;
            if (researcher == null)
                throw new ArgumentException("По этому коду научный сотрудник не найден.");
            Project project;
            if (!projects.TryGetValue(projectName, out project))
                throw new ArgumentException("Проект не найден.");
            researcher.JoinProject(project, hours);
        }

        public void RegisterCourse(int id, string name, int weeklyDuration, string lecturerCode)
        {
            if (courses.ContainsKey(id))
                throw new ArgumentException("Курс с таким номером уже зарегистрирован.");
            Employee employee;
            employees.TryGetValue(lecturerCode, out employee);
            Lecturer lecturer = employee as Lecturer;
            if (lecturer == null)
                throw new ArgumentException("По этому коду преподаватель не найден.");
            var course = new Course(id, name, weeklyDuration);
            lecturer.AssignCourse(course);
            courses.Add(id, course);
        }

        public Institute FindInstitute(string name)
        {
            foreach (Faculty faculty in faculties.Values)
            {
                Institute institute = faculty.FindInstitute(name);
                if (institute != null)
                    return institute;
            }
            return null;
        }

        public int EmployeeCount()
        {
            return employees.Count;
        }

        public string Describe()
        {
            var text = new StringBuilder();
            text.AppendFormat("Сотрудников: {0}", EmployeeCount()).AppendLine();
            text.AppendFormat("Факультеты ({0}):", faculties.Count).AppendLine();
            foreach (Faculty faculty in faculties.Values)
                text.Append("  ").AppendLine(faculty.Describe());
            text.AppendLine("Сотрудники:");
            foreach (Employee employee in employees.Values)
            {
                string role = "Административный сотрудник";
                if (employee is Dean) role = "Декан";
                else if (employee is Lecturer) role = "Преподаватель";
                else if (employee is Researcher) role = "Научный сотрудник";
                text.Append("  ").Append(role).Append(": ").AppendLine(employee.Describe());
            }
            text.AppendFormat("Проекты ({0}):", projects.Count).AppendLine();
            foreach (Project project in projects.Values)
                text.Append("  ").AppendLine(project.Describe());
            text.AppendFormat("Курсы ({0}):", courses.Count).AppendLine();
            foreach (Course course in courses.Values)
                text.Append("  ").AppendLine(course.Describe());
            return text.ToString();
        }
    }
}
