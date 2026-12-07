
using System;

namespace BallotBridge
{
    public class Vote
    {
        public string VoterId { get; private set; }
        public int CandidateId { get; private set; }
        public string Position { get; private set; }

        public Vote(string voterId, int candidateId, string position)
        {
            VoterId = voterId;
            CandidateId = candidateId;
            Position = position;
        }

        public bool ValidateVote(Candidate candidate)
        {
            return candidate != null &&
                   candidate.CandidateId == CandidateId &&
                   candidate.Position.Equals(
                       Position,
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
