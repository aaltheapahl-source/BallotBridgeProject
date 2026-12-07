using System;

namespace BallotBridge
{
    public class Officer : User
    {
        public Officer(string username, string password, string name)
            : base(username, password, name)
        {
        }

        public override string Role
        {
            get { return "Officer"; }
        }

        public override string RoleDescription
        {
            get { return "Election Officer"; }
        }

        public override string ThemeColor
        {
            get { return "blue"; }
        }
    }
}
