using System;
using Spectre.Console;

namespace BallotBridge
{
    public class Student : User
    {
        public string StudentId { get; private set; }

        public Student(string username, string password,
                       string name, string studentId)
            : base(username, password, name)
        {
            StudentId = studentId ?? string.Empty;
        }

        public override string Role
        {
            get { return "Student"; }
        }

        public override string RoleDescription
        {
            get { return "Student Account"; }
        }

        public override string ThemeColor
        {
            get { return "green"; }
        }

        public override string ExtraData
        {
            get { return StudentId; }
        }

        public override void DisplayRole()
        {
            base.DisplayRole();
            AnsiConsole.MarkupLine(
                $"[grey]Student ID: {Markup.Escape(StudentId)}[/]");
        }
    }
}
