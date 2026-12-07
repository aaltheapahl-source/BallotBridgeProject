using System;

namespace BallotBridge
{
    public class Admin : User
    {
        public Admin(string username, string password, string name)
            : base(username, password, name)
        {
        }

        public override string Role
        {
            get { return "Admin"; }
        }

        public override string RoleDescription
        {
            get { return "Administrator - Organization President"; }
        }

        public override string ThemeColor
        {
            get { return "yellow"; }
        }
    }
}
