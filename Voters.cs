using System;
using System.Collections.Generic;
using System.Linq;

namespace BallotBridge
{
    public class Voter
    {
        public string StudentId { get; private set; }
        public string Name { get; private set; }

        private HashSet<string> votedPositions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public bool HasVoted
        {
            get { return votedPositions.Count > 0; }
        }

        public Voter(string studentId, string name)
        {
            StudentId = studentId;
            Name = name;
        }

        public bool HasVotedFor(string position)
        {
            return votedPositions.Contains(position);
        }

        public bool Vote(string position)
        {
            if (HasVotedFor(position))
                return false;

            votedPositions.Add(position);
            return true;
        }

        public List<string> GetVotedPositions()
        {
            return votedPositions.ToList();
        }

        public void LoadVotedPositions(string positions)
        {
            if (string.IsNullOrWhiteSpace(positions))
                return;

            foreach (string position in positions.Split(';'))
            {
                if (!string.IsNullOrWhiteSpace(position))
                    votedPositions.Add(position.Trim());
            }
        }

        public bool Vote()
        {
            return Vote("President");
        }
    }
}
