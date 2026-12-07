using System;
using Spectre.Console;

namespace BallotBridge
{
    public abstract class User
    {
        private readonly string password;

        public string Username { get; private set; }
        public string Name { get; private set; }

        protected User(string username, string password, string name)
        {
            Username = username ?? string.Empty;
            this.password = password ?? string.Empty;
            Name = name ?? string.Empty;
        }

        public abstract string Role { get; }

        public abstract string RoleDescription { get; }

        public virtual string ThemeColor
        {
            get { return "cyan"; }
        }
        public virtual string ExtraData
        {
            get { return string.Empty; }
        }

        public bool CheckPassword(string input)
        {
            return password == input;
        }

        internal string GetStoredPassword()
        {
            return password;
        }

        public virtual void DisplayRole()
        {
            AnsiConsole.MarkupLine(
                $"[bold {ThemeColor}]{Markup.Escape(RoleDescription)}[/]");
        }
    }
}
