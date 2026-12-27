using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace UniversityLab
{
    public sealed class App
    {
        private readonly University university = new University();

        public App() {}

        public static void Main(string[] args)
        {
            Console.Title = "Университетская информационная система";
            Console.InputEncoding = new UTF8Encoding(false);
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length == 1 && args[0] == "--demo")
            {
                Console.Write(Demo());
                return;
            }
            try
            {
                new App().Run();
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("\nВвод завершён.");
            }
        }

        private void Run()
        {
            Console.WriteLine("Университетская информационная система");
            while (true)
            {
                Console.WriteLine(@"
1. Зарегистрировать сотрудника
2. Создать факультет
3. Добавить кафедру
4. Прикрепить сотрудника к кафедре
5. Зарегистрировать проект
6. Добавить участника проекта
7. Зарегистрировать курс
8. Показать сводку
9. Показать готовый учебный пример
0. Выход");
                try
                {
                    switch (RequiredLine("Команда"))
                    {
                        case "0":
                            Console.WriteLine("Работа завершена.");
                            return;
                        case "1":
                            RegisterEmployee();
                            break;
                        case "2":
                            university.AddFaculty(RequiredLine("Факультет"), RequiredLine("Код декана"));
                            Console.WriteLine("Факультет создан.");
                            break;
                        case "3":
                            university.AddInstitute(RequiredLine("Факультет"), RequiredLine("Кафедра"),
                                RequiredLine("Адрес"));
                            Console.WriteLine("Кафедра добавлена.");
                            break;
                        case "4":
                            university.AttachResearcher(RequiredLine("Код сотрудника"), RequiredLine("Кафедра"));
                            Console.WriteLine("Сотрудник прикреплён к кафедре.");
                            break;
                        case "5":
                            RegisterProject();
                            break;
                        case "6":
                            RegisterParticipation();
                            break;
                        case "7":
                            RegisterCourse();
                            break;
                        case "8":
                            Console.WriteLine("\n" + university.Describe());
                            break;
                        case "9":
                            Console.WriteLine("\nГотовый учебный пример\n");
                            Console.WriteLine(Demo());
                            break;
                        default:
                            Console.WriteLine("Введите номер от 0 до 9.");
                            break;
                    }
                }
                catch (ArgumentException error)
                {
                    Console.WriteLine("Ошибка: " + error.Message);
                }
            }
        }

        private void RegisterEmployee()
        {
            Console.WriteLine("1 — декан, 2 — административный сотрудник, 3 — научный сотрудник, 4 — преподаватель");
            string role = RequiredLine("Роль");
            if (role != "1" && role != "2" && role != "3" && role != "4")
                throw new ArgumentException("Номер роли должен быть от 1 до 4.");
            string code = RequiredLine("Социальный код");
            string name = RequiredLine("Имя");
            string email = RequiredLine("Электронный адрес");
            Employee employee;
            if (role == "1")
                employee = new Dean(code, name, email);
            else if (role == "2")
                employee = new AdministrativeStaff(code, name, email);
            else
            {
                string area = RequiredLine("Область исследований");
                Institute firstInstitute = university.FindInstitute(RequiredLine("Основная кафедра"));
                employee = role == "3"
                    ? new Researcher(code, name, email, area, firstInstitute)
                    : new Lecturer(code, name, email, area, firstInstitute);
            }
            university.RegisterEmployee(employee);
            Console.WriteLine("Сотрудник зарегистрирован.");
        }

        private void RegisterProject()
        {
            string name = RequiredLine("Проект");
            DateTime start = Date("Начало");
            DateTime end = Date("Окончание");
            university.RegisterProject(new Project(name, start, end));
            Console.WriteLine("Проект зарегистрирован.");
        }

        private void RegisterParticipation()
        {
            string code = RequiredLine("Код сотрудника");
            string projectName = RequiredLine("Проект");
            int hours = PositiveNumber("Часы участия");
            university.RegisterParticipation(code, projectName, hours);
            Console.WriteLine("Участие в проекте сохранено.");
        }

        private void RegisterCourse()
        {
            int id = PositiveNumber("Номер курса");
            string name = RequiredLine("Название курса");
            int weeklyDuration = PositiveNumber("Часы в неделю");
            string lecturerCode = RequiredLine("Код преподавателя");
            university.RegisterCourse(id, name, weeklyDuration, lecturerCode);
            Console.WriteLine("Курс зарегистрирован.");
        }

        private string RequiredLine(string prompt)
        {
            Console.Write(prompt + ": ");
            string input = Console.ReadLine();
            if (input == null)
                throw new EndOfStreamException();
            string value = input.Trim();
            if (value.Length == 0)
                throw new ArgumentException("Заполните поле «" + prompt + "».");
            return value;
        }

        private int PositiveNumber(string prompt)
        {
            int number;
            if (!int.TryParse(RequiredLine(prompt), out number) || number <= 0)
                throw new ArgumentException("Поле «" + prompt + "» требует положительного целого числа.");
            return number;
        }

        private DateTime Date(string prompt)
        {
            DateTime date;
            if (!DateTime.TryParseExact(RequiredLine(prompt + " (ДД.ММ.ГГГГ)"), "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new ArgumentException("Введите существующую дату в формате ДД.ММ.ГГГГ.");
            return date;
        }

        private static string Demo()
        {
            var instance = new University();
            instance.RegisterEmployee(new Dean("D001", "Ирина Соколова", "dean@example.org"));
            instance.AddFaculty("Факультет ИТ", "D001");
            instance.AddInstitute("Факультет ИТ", "Информационные системы", "Учебный корпус 1");
            instance.AddInstitute("Факультет ИТ", "Прикладная информатика", "Учебный корпус 2");
            instance.RegisterEmployee(new AdministrativeStaff("A001", "Олег Громов", "office@example.org"));
            instance.RegisterEmployee(new Researcher("R001", "Анна Белова", "research@example.org",
                "Моделирование процессов", instance.FindInstitute("Прикладная информатика")));
            instance.RegisterEmployee(new Lecturer("L001", "Иван Орлов", "lecturer@example.org",
                "Проектирование ИС", instance.FindInstitute("Информационные системы")));
            instance.AttachResearcher("L001", "Прикладная информатика");
            instance.RegisterProject(new Project("Цифровой кампус",
                new DateTime(2026, 9, 1), new DateTime(2026, 12, 31)));
            instance.RegisterParticipation("L001", "Цифровой кампус", 48);
            instance.RegisterCourse(101, "UML-моделирование", 4, "L001");
            return instance.Describe();
        }
    }
}
