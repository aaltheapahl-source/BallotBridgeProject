using System;

namespace BallotBridge
{
    public class Adviser : User
    {
        public Adviser(string username, string password, string name)
            : base(username, password, name)
        {
        }

        public override string Role
        {
            get { return "Adviser"; }
        }

        public override string RoleDescription
        {
            get { return "Election Adviser"; }
        }

        public override string ThemeColor
        {
            get { return "white"; }
        }
    }
}
