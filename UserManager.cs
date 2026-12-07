using System;
using System.Collections.Generic;
using System.Linq;

namespace BallotBridge
{
   
    public class UserManager
    {
        private readonly List<User> users = new List<User>();

        public IReadOnlyList<User> Users
        {
            get { return users; }
        }

        public UserManager(IEnumerable<User> existingUsers)
        {
            foreach (User user in existingUsers)
            {
                TryAdd(user, out _);
            }
        }

        public bool UsernameExists(string username)
        {
            return users.Any(u => u.Username.Equals(
                username, StringComparison.OrdinalIgnoreCase));
        }

        public bool StudentIdExists(string studentId)
        {
            return users.OfType<Student>().Any(s => s.StudentId.Equals(
                studentId, StringComparison.OrdinalIgnoreCase));
        }

        public bool CandidateAccountExists(int candidateId)
        {
            return users.OfType<CandidateUser>()
                .Any(c => c.CandidateId == candidateId);
        }

        public User? Authenticate(string username, string password)
        {
            return users.FirstOrDefault(u =>
                u.Username.Equals(
                    username, StringComparison.OrdinalIgnoreCase) &&
                u.CheckPassword(password));
        }

        public bool TryAdd(User user, out string error)
        {
            error = string.Empty;

            if (user == null)
            {
                error = "Invalid account.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.Username) ||
                string.IsNullOrWhiteSpace(user.GetStoredPassword()) ||
                string.IsNullOrWhiteSpace(user.Name))
            {
                error = "Username, password and full name are required.";
                return false;
            }

            if (HasReservedCharacters(user.Username) ||
                HasReservedCharacters(user.GetStoredPassword()) ||
                HasReservedCharacters(user.Name) ||
                HasReservedCharacters(user.ExtraData))
            {
                error = "Fields cannot contain the '|' character.";
                return false;
            }

            if (UsernameExists(user.Username))
            {
                error = "Username already exists.";
                return false;
            }

            if (user is Student student)
            {
                if (string.IsNullOrWhiteSpace(student.StudentId))
                {
                    error = "Student ID is required.";
                    return false;
                }

                if (StudentIdExists(student.StudentId))
                {
                    error = "Student ID already exists.";
                    return false;
                }
            }

            if (user is CandidateUser candidateUser &&
                CandidateAccountExists(candidateUser.CandidateId))
            {
                error = "This candidate already has an account.";
                return false;
            }

            users.Add(user);
            return true;
        }

        private static bool HasReservedCharacters(string value)
        {
            return value.Contains('|') ||
                   value.Contains('\r') ||
                   value.Contains('\n');
        }
    }
}
