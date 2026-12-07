using System;
using Spectre.Console;

namespace BallotBridge
{
    public class CandidateUser : User
    {
        public int CandidateId { get; private set; }

        public CandidateUser(
            string username,
            string password,
            string name,
            int candidateId)
            : base(username, password, name)
        {
            CandidateId = candidateId;
        }

        public override string Role
        {
            get { return "Candidate"; }
        }

        public override string RoleDescription
        {
            get { return "Candidate Account"; }
        }

        public override string ThemeColor
        {
            get { return "cyan"; }
        }

        public override string ExtraData
        {
            get { return CandidateId.ToString(); }
        }

        public override void DisplayRole()
        {
            base.DisplayRole();
            AnsiConsole.MarkupLine(
                $"[grey]Candidate ID: {CandidateId}[/]");
        }
    }
}
