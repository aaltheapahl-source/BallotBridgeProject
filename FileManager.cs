using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace BallotBridge
{
    public class FileManager
    {
        private readonly string folderPath = FindDataFolder();

        private static string FindDataFolder()
        {
            string? projectData =
                FindProjectData(AppContext.BaseDirectory) ??
                FindProjectData(Directory.GetCurrentDirectory());

            if (projectData != null)
                return projectData;

            return Path.Combine(AppContext.BaseDirectory, "Data");
        }

        private static string? FindProjectData(string startPath)
        {
            DirectoryInfo? directory = new DirectoryInfo(startPath);

            while (directory != null)
            {
                if (Directory.GetFiles(directory.FullName, "*.csproj").Length > 0)
                    return Path.Combine(directory.FullName, "Data");

                directory = directory.Parent;
            }

            return null;
        }

        private static readonly string[] DataFiles =
        {
            "users.txt",
            "candidates.txt",
            "voters.txt",
            "votes.txt",
            "announcements.txt"
        };

        public FileManager()
        {
            Directory.CreateDirectory(folderPath);

            foreach (string fileName in DataFiles)
            {
                string path = GetPath(fileName);

                if (!File.Exists(path))
                    File.WriteAllText(path, string.Empty);
            }
        }

        private string GetPath(string fileName)
        {
            return Path.Combine(folderPath, fileName);
        }

        private string[] ReadLines(string fileName)
        {
            string path = GetPath(fileName);

            if (!File.Exists(path))
                return new string[0];

            return File.ReadAllLines(path);
        }

        private void WriteLines(string fileName, IEnumerable<string> lines)
        {
            string path = GetPath(fileName);
            string temp = path + ".tmp";

            File.WriteAllLines(temp, lines);
            File.Move(temp, path, true);
        }

        private static string Clean(string? value)
        {
            return (value ?? string.Empty)
                .Replace("|", " ")
                .Replace("\r", " ")
                .Replace("\n", " ");
        }

        public void SaveCandidates(List<Candidate> candidates)
        {
            WriteLines("candidates.txt", candidates.Select(candidate =>
                $"{candidate.CandidateId}|" +
                $"{Clean(candidate.Name)}|" +
                $"{Clean(candidate.Position)}|" +
                $"{Clean(candidate.Biography)}|" +
                $"{candidate.VoteCount}"));
        }

        public List<Candidate> LoadCandidates()
        {
            List<Candidate> candidates = new List<Candidate>();
            foreach (string line in ReadLines("candidates.txt"))
            {
                try
                {
                    string[] data = line.Split('|');

                    if (data.Length != 5 ||
                        !int.TryParse(data[0], out int id) ||
                        !int.TryParse(data[4], out int voteCount))
                        continue;

                    Candidate candidate = new Candidate(
                        id,
                        data[1],
                        data[2],
                        data[3]);

                    for (int i = 0; i < voteCount; i++)
                        candidate.AddVote();

                    candidates.Add(candidate);
                }
                catch
                {
                    continue;
                }
            }

            return candidates;
        }

       
        public void SaveVoters(List<Voter> voters)
        {
            WriteLines("voters.txt", voters.Select(voter =>
                $"{Clean(voter.StudentId)}|" +
                $"{Clean(voter.Name)}|" +
                $"{string.Join(";", voter.GetVotedPositions().Select(Clean))}"));
        }

        public List<Voter> LoadVoters()
        {
            List<Voter> voters = new List<Voter>();
            foreach (string line in ReadLines("voters.txt"))
            {
                try
                {
                    string[] data = line.Split('|');

                    if (data.Length != 3)
                        continue;

                    Voter voter = new Voter(
                        data[0],
                        data[1]);

                    string positions = data[2];

                    if (bool.TryParse(positions, out bool oldHasVoted))
                    {
                        if (oldHasVoted)
                        {
                            voter.LoadVotedPositions(
                                "President;Vice President;Secretary;Treasurer");
                        }
                    }
                    else
                    {
                        voter.LoadVotedPositions(positions);
                    }

                    voters.Add(voter);
                }
                catch
                {
                    continue;
                }
            }

            return voters;
        }

      
        public void SaveVotes(List<Vote> votes)
        {
            WriteLines("votes.txt", votes.Select(vote =>
                $"{Clean(vote.VoterId)}|" +
                $"{vote.CandidateId}|" +
                $"{Clean(vote.Position)}"));
        }

        public List<Vote> LoadVotes()
        {
            List<Vote> votes = new List<Vote>();
            foreach (string line in ReadLines("votes.txt"))
            {
                try
                {
                    string[] data = line.Split('|');

                    if (data.Length == 3 &&
                        int.TryParse(data[1], out int candidateId))
                    {
                        votes.Add(new Vote(
                            data[0],
                            candidateId,
                            data[2]));
                    }
                }
                catch
                {
                    continue;
                }
            }

            return votes;
        }

      

        public void SaveUsers(IEnumerable<User> users)
        {
            WriteLines("users.txt", users.Select(user =>
                $"{user.Role}|" +
                $"{Clean(user.Username)}|" +
                $"{Clean(user.GetStoredPassword())}|" +
                $"{Clean(user.Name)}|" +
                $"{Clean(user.ExtraData)}"));
        }

        public List<User> LoadUsers()
        {
            List<User> users = new List<User>();
            foreach (string line in ReadLines("users.txt"))
            {
                try
                {
                    string[] data = line.Split('|');

                    if (data.Length != 5)
                        continue;

                    string role = data[0];
                    string username = data[1];
                    string password = data[2];
                    string name = data[3];
                    string extraData = data[4];

                    switch (role)
                    {
                        case "Admin":
                            users.Add(new Admin(
                                username, password, name));
                            break;

                        case "Officer":
                            users.Add(new Officer(
                                username, password, name));
                            break;

                        case "Adviser":
                            users.Add(new Adviser(
                                username, password, name));
                            break;

                        case "Student":
                            users.Add(new Student(
                                username, password, name, extraData));
                            break;

                        case "Candidate":
                            if (int.TryParse(
                                extraData, out int candidateId))
                            {
                                users.Add(new CandidateUser(
                                    username,
                                    password,
                                    name,
                                    candidateId));
                            }
                            break;
                    }
                }
                catch
                {
                    continue;
                }
            }

            return users;
        }

        public void SaveAnnouncements(
            List<Announcement> announcements)
        {
            WriteLines("announcements.txt", announcements.Select(a =>
                $"{a.AnnouncementId}|" +
                $"{Clean(a.Title)}|" +
                $"{Clean(a.Message)}|" +
                $"{Clean(a.PostedBy)}|" +
                $"{a.DatePosted.ToString("dd/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture).ToLowerInvariant()}"));
        }

        public List<Announcement> LoadAnnouncements()
        {
            List<Announcement> announcements =
                new List<Announcement>();

            foreach (string line in ReadLines("announcements.txt"))
            {
                try
                {
                    string[] data = line.Split('|');

                    if (data.Length != 5 ||
                        !int.TryParse(data[0], out int id) ||
                        !DateTime.TryParseExact(
                            data[4],
                            "dd/MM/yyyy h:mm:ss tt",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime datePosted))
                        continue;

                    announcements.Add(new Announcement(
                        id,
                        data[1],
                        data[2],
                        data[3],
                        datePosted));
                }
                catch
                {
                    continue;
                }
            }

            return announcements;
        }
    }
}
