
using System;

namespace BallotBridge
{
    public class Candidate
    {
        public int CandidateId { get; private set; }
        public string Name { get; private set; }
        public string Position { get; private set; }
        public string Biography { get; private set; }
        public int VoteCount { get; private set; }

        public Candidate(int candidateId, string name,
                         string position, string biography)
        {
            CandidateId = candidateId;
            Name = name;
            Position = position;
            Biography = biography;
            VoteCount = 0;
        }

       
        public void UpdateProfile(string name, string biography)
        {
            Name = name;
            Biography = biography;
        }

        public void DisplayProfile()
        {
            Console.WriteLine($"ID: {CandidateId}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Position: {Position}");
            Console.WriteLine($"Biography: {Biography}");
        }

        public void SetVoteCount(int count)
        {
            VoteCount = count < 0 ? 0 : count;
        }

        public void AddVote()
        {
            VoteCount++;
        }
    }
}
