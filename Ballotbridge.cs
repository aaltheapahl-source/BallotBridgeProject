using System.Globalization;

using System;
using System.Collections.Generic;
using System.Linq;
using Spectre.Console;

namespace BallotBridge
{
    public class BallotBridge
    {

        private List<Candidate> candidates;
        private List<Voter> voters;
        private List<Vote> votes;
        private UserManager userManager;
        private List<Announcement> announcements;

        private FileManager fileManager = new FileManager();

        public BallotBridge()
        {
            candidates = fileManager.LoadCandidates();
            voters = fileManager.LoadVoters();
            votes = fileManager.LoadVotes();
            RecalculateVoteCounts();
            userManager = new UserManager(fileManager.LoadUsers());
            announcements = fileManager.LoadAnnouncements();

            SyncVoterVotingStatus();
            InitializeDefaultAccounts();
            AddSampleCandidatesIfNeeded();

            SaveAllData();
        }

        // votes.txt is the source of truth; rebuild each candidate's total from it
        private void RecalculateVoteCounts()
        {
            foreach (Candidate candidate in candidates)
            {
                candidate.SetVoteCount(votes.Count(v =>
                    v.CandidateId == candidate.CandidateId &&
                    v.Position.Equals(
                        candidate.Position,
                        StringComparison.OrdinalIgnoreCase)));
            }
        }

        private void SyncVoterVotingStatus()
        {
            foreach (Vote vote in votes)
            {
                Voter voter = voters.FirstOrDefault(v =>
                    v.StudentId.Equals(
                        vote.VoterId,
                        StringComparison.OrdinalIgnoreCase));

                if (voter == null)
                {
                    Student? student = userManager.Users.OfType<Student>()
                        .FirstOrDefault(s =>
                            s.StudentId.Equals(
                                vote.VoterId,
                                StringComparison.OrdinalIgnoreCase));

                    string name = student != null
                        ? student.Name
                        : vote.VoterId;

                    voter = new Voter(vote.VoterId, name);
                    voters.Add(voter);
                }

                voter.LoadVotedPositions(vote.Position);
            }
        }

        private void InitializeDefaultAccounts()
        {
         
            EnsureStaffAccount(new Admin(
                "admin", "admin123", "Organization President"));

            EnsureStaffAccount(new Officer(
                "officer", "officer123", "Election Officer"));

            EnsureStaffAccount(new Adviser(
                "adviser", "adviser123", "Election Adviser"));

            foreach (Student student in userManager.Users.OfType<Student>())
            {
                bool exists = voters.Any(v =>
                    v.StudentId.Equals(
                        student.StudentId,
                        StringComparison.OrdinalIgnoreCase));

                if (!exists)
                {
                    voters.Add(new Voter(
                        student.StudentId, student.Name));
                }
            }

            SaveAllData();
        }

        private void EnsureStaffAccount(User account)
        {
            if (!userManager.UsernameExists(account.Username))
                userManager.TryAdd(account, out _);
        }

        private void AddSampleCandidatesIfNeeded()
        {
            string[] oldNames =
            {
                "Sample Candidate A",
                "Sample Candidate B",
                "Sample Candidate C"
            };

            string[] newNames =
            {
                "Adrian Reyes",
                "Bianca Santos",
                "Carlos Mendoza"
            };

            string[] newBiographies =
            {
                "Aims to strengthen student leadership and create meaningful opportunities for students.",
                "Promotes student involvement, inclusivity, and collaborative decision-making.",
                "Committed to improving student activities and representing student concerns."
            };

            bool hasChanges = false;

            for (int i = 0; i < oldNames.Length; i++)
            {
                Candidate oldCandidate = candidates.FirstOrDefault(c =>
                    c.Name.Equals(oldNames[i],
                        StringComparison.OrdinalIgnoreCase) &&
                    c.Position.Equals("President",
                        StringComparison.OrdinalIgnoreCase));

                if (oldCandidate != null)
                {
                    oldCandidate.UpdateProfile(
                        newNames[i], newBiographies[i]);

                    hasChanges = true;
                }
            }

            var sampleCandidates = new[]
            {
                new
                {
                    Name = "Adrian Reyes",
                    Position = "President",
                    Biography = "Aims to strengthen student leadership and create meaningful opportunities for students."
                },
                new
                {
                    Name = "Bianca Santos",
                    Position = "President",
                    Biography = "Promotes student involvement, inclusivity, and collaborative decision-making."
                },
                new
                {
                    Name = "Carlos Mendoza",
                    Position = "President",
                    Biography = "Committed to improving student activities and representing student concerns."
                },
                new
                {
                    Name = "Daniel Cruz",
                    Position = "Vice President",
                    Biography = "Dedicated to improving student services and communication."
                },
                new
                {
                    Name = "Ella Garcia",
                    Position = "Vice President",
                    Biography = "Wants to encourage student participation and teamwork."
                },
                new
                {
                    Name = "Francis Lim",
                    Position = "Vice President",
                    Biography = "Committed to supporting student organizations."
                },
                new
                {
                    Name = "Gabrielle Flores",
                    Position = "Secretary",
                    Biography = "Values organization and transparent documentation."
                },
                new
                {
                    Name = "Hannah Torres",
                    Position = "Secretary",
                    Biography = "Aims to improve records management and communication."
                },
                new
                {
                    Name = "Ivan Ramos",
                    Position = "Secretary",
                    Biography = "Interested in maintaining accurate student records."
                },
                new
                {
                    Name = "Julia Navarro",
                    Position = "Treasurer",
                    Biography = "Promotes responsible financial management."
                },
                new
                {
                    Name = "Kyle Bautista",
                    Position = "Treasurer",
                    Biography = "Wants to maintain transparent financial records."
                },
                new
                {
                    Name = "Lara Villanueva",
                    Position = "Treasurer",
                    Biography = "Committed to accountability in handling funds."
                }
            };

            int nextId = candidates.Count == 0
                ? 1
                : candidates.Max(c => c.CandidateId) + 1;

            foreach (var group in sampleCandidates.GroupBy(c => c.Position))
            {
                int existingCount = candidates.Count(c =>
                    c.Position.Equals(group.Key,
                        StringComparison.OrdinalIgnoreCase));

                foreach (var sample in group)
                {
                    if (existingCount >= 3)
                        break;

                    bool alreadyExists = candidates.Any(c =>
                        c.Name.Equals(sample.Name,
                            StringComparison.OrdinalIgnoreCase) &&
                        c.Position.Equals(sample.Position,
                            StringComparison.OrdinalIgnoreCase));

                    if (alreadyExists)
                        continue;

                    candidates.Add(new Candidate(
                        nextId++,
                        sample.Name,
                        sample.Position,
                        sample.Biography));

                    existingCount++;
                    hasChanges = true;
                }
            }

            if (hasChanges)
                fileManager.SaveCandidates(candidates);
        }

        public void Run()
        {
            while (true)
            {
                int choice = WelcomeScreen();

                switch (choice)
                {
                    case 1:
                        User? loggedInUser = Login();

                        if (loggedInUser == null)
                            break;

                        if (loggedInUser is Admin admin)
                            AdminDashboard(admin);

                        else if (loggedInUser is Officer officer)
                            OfficerDashboard(officer);

                        else if (loggedInUser is Adviser adviser)
                            AdviserDashboard(adviser);

                        else if (loggedInUser is CandidateUser candidate)
                            CandidateDashboard(candidate);

                        else if (loggedInUser is Student student)
                            StudentDashboard(student);

                        break;

                    case 2:
                        DisplayAbout();
                        break;

                    case 3:
                        DisplayCandidates();
                        break;

                    case 4:
                        AnsiConsole.Clear();

                        AnsiConsole.Write(
                            new Rule("[bold cyan]THANK YOU FOR USING BALLOTBRIDGE[/]"));

                        AnsiConsole.MarkupLine(
                            "\n[bold green]Goodbye! Have a great day![/]");

                        return;
                }
            }
        }

       
        private int WelcomeScreen()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]WELCOME TO[/]"));

            AnsiConsole.Write(
                new FigletText("BALLOTBRIDGE")
                    .Centered()
                    .Color(Color.Cyan1));

            AnsiConsole.Write(
                new Rule("[bold cyan]STUDENT ELECTION MANAGEMENT SYSTEM[/]"));

            var welcomePanel = new Panel(
                "[bold white]Your Voice. Your Vote. Your Future.[/]\n\n" +
                "BallotBridge is a student election management system " +
                "designed to make elections organized, transparent, " +
                "and accessible.\n\n" +
                "Explore candidate profiles, participate in elections, " +
                "and monitor election results.");

            welcomePanel.Header = new PanelHeader(
                "[bold cyan]ABOUT BALLOTBRIDGE[/]");

            welcomePanel.Border = BoxBorder.Rounded;
            welcomePanel.Padding = new Padding(2, 1, 2, 1);

            AnsiConsole.Write(welcomePanel);

            AnsiConsole.WriteLine();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold yellow]MAIN MENU[/]")
                    .PageSize(5)
                    .HighlightStyle(new Style(Color.Cyan1))
                    .AddChoices(
                        "1. Login to Your Account",
                        "2. About BallotBridge",
                        "3. View Election Candidates",
                        "4. Exit Program"));

            switch (choice)
            {
                case "1. Login to Your Account":
                    return 1;

                case "2. About BallotBridge":
                    return 2;

                case "3. View Election Candidates":
                    return 3;

                default:
                    return 4;
            }
        }

       
        private void DisplayAbout()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]ABOUT BALLOTBRIDGE[/]"));

            var aboutPanel = new Panel(
                "[bold cyan]BallotBridge[/]\n\n" +
                "BallotBridge is a Student Election and Candidate " +
                "Information Management System.\n\n" +
                "[bold yellow]SYSTEM FEATURES[/]\n\n" +
                "• Candidate Profile Management\n" +
                "• Student Voting System\n" +
                "• Election Results Monitoring\n" +
                "• Candidate Vote Distribution\n" +
                "• Voter Participation Statistics\n" +
                "• Announcement Management\n\n" +
                "[bold green]Our goal is to support organized, " +
                "transparent, and accessible student elections.[/]");

            aboutPanel.Border = BoxBorder.Rounded;
            aboutPanel.Padding = new Padding(2, 1, 2, 1);

            AnsiConsole.Write(aboutPanel);

            Pause();
        }

      
        private User? Login()
        {
            while (true)
            {
                AnsiConsole.Clear();

                AnsiConsole.Write(
                    new Rule("[bold cyan]BALLOTBRIDGE LOGIN[/]"));

                string username = AnsiConsole.Prompt(
                    new TextPrompt<string>("[cyan]Username:[/]")).Trim();

                string password = AnsiConsole.Prompt(
                    new TextPrompt<string>("[cyan]Password:[/]")
                        .Secret());

                User? loggedInUser =
                    userManager.Authenticate(username, password);

                if (loggedInUser != null)
                {
                    AnsiConsole.MarkupLine(
                        "\n[bold green]Login successful![/]");

                    loggedInUser.DisplayRole();

                    System.Threading.Thread.Sleep(900);
                    return loggedInUser;
                }

                AnsiConsole.MarkupLine(
                    "\n[bold red]Invalid username or password.[/]");

                bool tryAgain = AnsiConsole.Confirm(
                    "Would you like to try again?", true);

                if (!tryAgain)
                    return null;
            }
        }

      
        private void AdminDashboard(Admin admin)
        {
            int choice = 0;

            do
            {
                ShowDashboardHeader(admin, "ADMIN DASHBOARD");

                choice = ShowMenu(
                    "ADMIN MENU",
                    admin.ThemeColor,
                    "1. View Candidate Profiles",
                    "2. Add New Candidate",
                    "3. Create Officer Account",
                    "4. Create Candidate Account",
                    "5. Create Student Account",
                    "6. View System User Accounts",
                    "7. View Registered Students",
                    "8. View Voting Records",
                    "9. View Election Results",
                    "10. Candidate Vote Distribution",
                    "11. Voter Participation Chart",
                    "12. Votes per Position",
                    "13. View Announcements",
                    "14. Logout");

                switch (choice)
                {
                    case 1:
                        DisplayCandidates();
                        break;

                    case 2:
                        AddCandidate();
                        break;

                    case 3:
                        CreateOfficerAccount();
                        break;

                    case 4:
                        CreateCandidateAccount();
                        break;

                    case 5:
                        CreateStudentAccount();
                        break;

                    case 6:
                        DisplayUserAccounts();
                        break;

                    case 7:
                        DisplayVoters();
                        break;

                    case 8:
                        DisplayVotingRecords();
                        break;

                    case 9:
                        ShowResults();
                        break;

                    case 10:
                        ShowStatistics();
                        break;

                    case 11:
                        ShowVoterParticipation();
                        break;

                    case 12:
                        ShowPositionResults();
                        break;

                    case 13:
                        DisplayAnnouncements();
                        break;

                    case 14:
                        AnsiConsole.MarkupLine(
                            "[yellow]Logging out...[/]");
                        break;

                    default:
                        AnsiConsole.MarkupLine(
                            "[red]Invalid choice.[/]");
                        Pause();
                        break;
                }

            } while (choice != 14);
        }

       
        private void AdviserDashboard(Adviser adviser)
        {
            int choice = 0;

            do
            {
                ShowDashboardHeader(adviser, "ADVISER DASHBOARD");

                choice = ShowMenu(
                    "ADVISER MENU",
                    adviser.ThemeColor,
                    "1. View Candidate Profiles",
                    "2. View Election Results",
                    "3. Candidate Vote Distribution",
                    "4. Voter Participation Chart",
                    "5. Votes per Position",
                    "6. View Voting Records",
                    "7. View Announcements",
                    "8. Logout");

                switch (choice)
                {
                    case 1:
                        DisplayCandidates();
                        break;

                    case 2:
                        ShowResults();
                        break;

                    case 3:
                        ShowStatistics();
                        break;

                    case 4:
                        ShowVoterParticipation();
                        break;

                    case 5:
                        ShowPositionResults();
                        break;

                    case 6:
                        DisplayVotingRecords();
                        break;

                    case 7:
                        DisplayAnnouncements();
                        break;

                    case 8:
                        AnsiConsole.MarkupLine(
                            "[yellow]You have successfully logged out![/]");
                        break;

                    default:
                        AnsiConsole.MarkupLine(
                            "[red]Invalid choice.[/]");
                        Pause();
                        break;
                }

            } while (choice != 8);
        }

        private void OfficerDashboard(Officer officer)
        {
            int choice = 0;

            do
            {
                ShowDashboardHeader(officer, "OFFICER DASHBOARD");

                choice = ShowMenu(
                    "OFFICER MENU",
                    officer.ThemeColor,
                    "1. View Candidate Profiles",
                    "2. View Registered Students",
                    "3. Monitor Voting Records",
                    "4. View Election Results",
                    "5. Candidate Vote Distribution",
                    "6. Voter Participation Chart",
                    "7. Votes per Position",
                    "8. Post Announcement",
                    "9. View Announcements",
                    "10. Logout");

                switch (choice)
                {
                    case 1:
                        DisplayCandidates();
                        break;
                    case 2:
                        DisplayVoters();
                        break;
                    case 3:
                        DisplayVotingRecords();
                        break;
                    case 4:
                        ShowResults();
                        break;
                    case 5:
                        ShowStatistics();
                        break;
                    case 6:
                        ShowVoterParticipation();
                        break;
                    case 7:
                        ShowPositionResults();
                        break;
                    case 8:
                        PostAnnouncement(officer);
                        break;
                    case 9:
                        DisplayAnnouncements();
                        break;
                    case 10:
                        AnsiConsole.MarkupLine(
                            "[yellow]Logging out...[/]");
                        break;
                    default:
                        AnsiConsole.MarkupLine(
                            "[red]Invalid choice.[/]");
                        Pause();
                        break;
                }

            } while (choice != 10);
        }

       
        private void StudentDashboard(Student student)
        {
            int choice = 0;

            do
            {
                ShowDashboardHeader(student, "STUDENT DASHBOARD");

                choice = ShowMenu(
                    "STUDENT MENU",
                    student.ThemeColor,
                    "1. View Candidate Profiles",
                    "2. Cast Vote",
                    "3. View Election Results",
                    "4. View Announcements",
                    "5. Logout");

                switch (choice)
                {
                    case 1:
                        DisplayCandidates();
                        break;
                    case 2:
                        CastVote(student);
                        Pause();
                        break;
                    case 3:
                        ShowResults();
                        break;
                    case 4:
                        DisplayAnnouncements();
                        break;
                    case 5:
                        AnsiConsole.MarkupLine(
                            "[yellow]Logging out...[/]");
                        break;
                    default:
                        AnsiConsole.MarkupLine(
                            "[red]Invalid choice.[/]");
                        Pause();
                        break;
                }

            } while (choice != 5);
        }

        private void CandidateDashboard(CandidateUser candidateUser)
        {
            int choice = 0;

            do
            {
                ShowDashboardHeader(candidateUser, "CANDIDATE DASHBOARD");

                choice = ShowMenu(
                    "CANDIDATE MENU",
                    candidateUser.ThemeColor,
                    "1. View My Candidate Profile",
                    "2. Monitor Election Statistics",
                    "3. View Election Results",
                    "4. View Announcements",
                    "5. Logout");

                switch (choice)
                {
                    case 1:
                        DisplayMyCandidateProfile(candidateUser);
                        break;
                    case 2:
                        ShowCandidateStatistics(candidateUser);
                        break;
                    case 3:
                        ShowCandidatePositionResults(candidateUser);
                        break;
                    case 4:
                        DisplayAnnouncements();
                        break;
                    case 5:
                        AnsiConsole.MarkupLine(
                            "[yellow]Logging out...[/]");
                        break;
                    default:
                        AnsiConsole.MarkupLine(
                            "[red]Invalid choice.[/]");
                        Pause();
                        break;
                }

            } while (choice != 5);
        }

      
        private void CreateOfficerAccount()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]CREATE OFFICER ACCOUNT[/]"));

            string username = AnsiConsole.Prompt(
                new TextPrompt<string>("Officer Username:"));

            if (userManager.UsernameExists(username.Trim()))
            {
                AnsiConsole.MarkupLine(
                    "[red]Username already exists.[/]");
                Pause();
                return;
            }

            string password = AnsiConsole.Prompt(
                new TextPrompt<string>("Officer Password:")
                    .Secret());

            string name = AnsiConsole.Prompt(
                new TextPrompt<string>("Officer Full Name:"));

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(name))
            {
                AnsiConsole.MarkupLine(
                    "[red]All fields are required.[/]");
                Pause();
                return;
            }

            if (!userManager.TryAdd(
                new Officer(username.Trim(), password, name.Trim()),
                out string officerError))
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(officerError)}[/]");
                Pause();
                return;
            }

            if (SaveAllData())
            {
                AnsiConsole.MarkupLine(
                    "\n[bold green]Officer account created and saved successfully![/]");
            }

            Pause();
        }

       
        private void CreateCandidateAccount()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]CREATE CANDIDATE ACCOUNT[/]"));

            if (candidates.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No candidates available.[/]");
                Pause();
                return;
            }

            var orderedCandidates = candidates
                .OrderBy(c => PositionRank(c.Position))
                .ThenBy(c => c.CandidateId)
                .ToList();

            var table = new Table();

            table.AddColumn("NO.");
            table.AddColumn("Candidate");
            table.AddColumn("Position");
            table.Border(TableBorder.Rounded);

            int number = 1;

            foreach (Candidate candidate in orderedCandidates)
            {
                table.AddRow(
                    number.ToString(),
                    Markup.Escape(candidate.Name),
                    Markup.Escape(candidate.Position));

                number++;
            }

            AnsiConsole.Write(table);

            int choice = AnsiConsole.Prompt(
                new TextPrompt<int>("\n[cyan]Enter Candidate No.:[/]")
                    .ValidationErrorMessage("[red]Please enter a valid number.[/]")
                    .Validate(n => n >= 1 && n <= orderedCandidates.Count
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Choose a number from the list.[/]")));

            Candidate selected = orderedCandidates[choice - 1];
            int candidateId = selected.CandidateId;

            bool accountExists =
                userManager.CandidateAccountExists(candidateId);

            if (accountExists)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]This candidate already has an account.[/]");
                Pause();
                return;
            }

            string username = AnsiConsole.Prompt(
                new TextPrompt<string>("Candidate Username:"));

            if (userManager.UsernameExists(username.Trim()))
            {
                AnsiConsole.MarkupLine(
                    "[red]Username already exists.[/]");
                Pause();
                return;
            }

            string password = AnsiConsole.Prompt(
                new TextPrompt<string>("Candidate Password:")
                    .Secret());

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                AnsiConsole.MarkupLine(
                    "[red]Username and password are required.[/]");
                Pause();
                return;
            }

            if (!userManager.TryAdd(
                new CandidateUser(
                    username.Trim(),
                    password,
                    selected.Name,
                    selected.CandidateId),
                out string candidateError))
            {
                AnsiConsole.MarkupLine($"[red]{Markup.Escape(candidateError)}[/]");
                Pause();
                return;
            }

            if (SaveAllData())
            {
                AnsiConsole.MarkupLine(
                    "\n[bold green]Candidate account created and saved successfully![/]");
            }

            AnsiConsole.MarkupLine(
                $"[green]Candidate: {Markup.Escape(selected.Name)}[/]");

            Pause();
        }

       
        private void CreateStudentAccount()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]CREATE STUDENT ACCOUNT[/]"));

            string username = PromptRequired("Student Username:");

            if (userManager.UsernameExists(username))
            {
                AnsiConsole.MarkupLine(
                    "\n[bold red]Username already exists.[/]");
                Pause();
                return;
            }

            string password = PromptRequired("Student Password:", true);
            string name = PromptRequired("Student Full Name:");
            string studentId = PromptRequired("Student ID:");

            if (userManager.StudentIdExists(studentId) ||
                voters.Any(v => v.StudentId.Equals(
                    studentId, StringComparison.OrdinalIgnoreCase)))
            {
                AnsiConsole.MarkupLine(
                    "\n[bold red]Student ID already exists.[/]");
                Pause();
                return;
            }

            Student newStudent = new Student(
                username, password, name, studentId);

            if (!userManager.TryAdd(newStudent, out string error))
            {
                AnsiConsole.MarkupLine(
                    $"\n[bold red]{Markup.Escape(error)}[/]");
                Pause();
                return;
            }

            voters.Add(new Voter(studentId, name));

            if (SaveAllData())
            {
                var summary = new Table();
                summary.Border(TableBorder.Rounded);
                summary.BorderColor(Color.Green);
                summary.AddColumn("[bold cyan]INFORMATION[/]");
                summary.AddColumn("[bold cyan]DETAILS[/]");
                summary.AddRow("Username", Markup.Escape(username));
                summary.AddRow("Full Name", Markup.Escape(name));
                summary.AddRow("Student ID", Markup.Escape(studentId));

                AnsiConsole.WriteLine();
                AnsiConsole.Write(summary);

                AnsiConsole.MarkupLine(
                    "\n[bold green]Student account created and saved successfully![/]");
            }

            Pause();
        }

      
        private void DisplayUserAccounts()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]SYSTEM USER ACCOUNTS[/]"));

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.AddColumn("USERNAME");
            table.AddColumn("NAME");
            table.AddColumn("ROLE");

            foreach (User user in userManager.Users)
            {
                string role = $"[{user.ThemeColor}]{user.Role}[/]";

                table.AddRow(
                    Markup.Escape(user.Username),
                    Markup.Escape(user.Name),
                    role);
            }

            AnsiConsole.Write(table);

            Pause();
        }

       
        private void PostAnnouncement(Officer officer)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]POST ANNOUNCEMENT[/]"));

            string title = AnsiConsole.Prompt(
                new TextPrompt<string>("Announcement Title:"));

            string message = AnsiConsole.Prompt(
                new TextPrompt<string>("Announcement Message:"));

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(message))
            {
                AnsiConsole.MarkupLine(
                    "[red]Title and message are required.[/]");
                Pause();
                return;
            }

            int newId = announcements.Count == 0
                ? 1
                : announcements.Max(a => a.AnnouncementId) + 1;

            Announcement announcement = new Announcement(
                newId,
                title,
                message,
                officer.Name,
                DateTime.Now);

            announcements.Add(announcement);

            fileManager.SaveAnnouncements(announcements);

            AnsiConsole.MarkupLine(
                "\n[bold green]Announcement posted successfully![/]");

            Pause();
        }

     
        private void DisplayAnnouncements()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]ANNOUNCEMENTS[/]"));

            if (announcements.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No announcements available.[/]");
                Pause();
                return;
            }

            foreach (Announcement announcement in announcements
                .OrderByDescending(a => a.DatePosted))
            {
                var panel = new Panel(
                    Markup.Escape(announcement.Message));

                panel.Header = new PanelHeader(
                    Markup.Escape(announcement.Title));

                panel.Border = BoxBorder.Rounded;

                AnsiConsole.Write(panel);

                AnsiConsole.MarkupLine(
                    $"[grey]Posted by: {Markup.Escape(announcement.PostedBy)}[/]");

                AnsiConsole.MarkupLine(
                    $"[grey]Date: {announcement.DatePosted.ToString("dd/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture).ToLowerInvariant()}[/]\n");
            }

            Pause();
        }

        private void AddCandidate()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]ADD NEW CANDIDATE[/]"));

            string name = PromptRequired("Candidate Name:");

            const string otherPosition = "Other (type a position)";

            string position = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("\n[cyan]Select the position:[/]")
                    .HighlightStyle(new Style(Color.Cyan1))
                    .AddChoices(
                        "President",
                        "Vice President",
                        "Secretary",
                        "Treasurer",
                        otherPosition));

            if (position == otherPosition)
                position = PromptRequired("Position:");

            string biography = PromptRequired("Biography:");

            int newId = candidates.Count == 0
                ? 1
                : candidates.Max(c => c.CandidateId) + 1;

            Candidate candidate = new Candidate(
                newId, name, position, biography);

            candidates.Add(candidate);

            if (SaveAllData())
            {
                AnsiConsole.MarkupLine(
                    "\n[bold green]Candidate added successfully![/]");

                AnsiConsole.MarkupLine(
                    "[yellow]You can now create this candidate's login account using option 4.[/]");
            }

            Pause();
        }

       
        public void DisplayCandidates()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]CANDIDATE PROFILES[/]"));

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Blue);

            table.AddColumn(
                new TableColumn("[bold cyan]NO.[/]").Centered());

            table.AddColumn("[bold cyan]NAME[/]");
            table.AddColumn("[bold cyan]POSITION[/]");
            table.AddColumn("[bold cyan]BIOGRAPHY[/]");

            var orderedCandidates = candidates
                .OrderBy(c => PositionRank(c.Position))
                .ThenBy(c => c.CandidateId)
                .ToList();

            int number = 1;

            foreach (Candidate candidate in orderedCandidates)
            {
                table.AddRow(
                    number.ToString(),
                    Markup.Escape(candidate.Name),
                    Markup.Escape(candidate.Position),
                    Markup.Escape(candidate.Biography));

                number++;
            }

            if (orderedCandidates.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No candidates available.[/]");
            }
            else
            {
                AnsiConsole.Write(table);
            }

            Pause();
        }

      
        private void DisplayMyCandidateProfile(
            CandidateUser candidateUser)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]MY CANDIDATE PROFILE[/]"));

            Candidate candidate = candidates.FirstOrDefault(
                c => c.CandidateId == candidateUser.CandidateId);

            if (candidate == null)
            {
                AnsiConsole.MarkupLine(
                    "[red]Your candidate profile could not be found.[/]");
                Pause();
                return;
            }

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.AddColumn("INFORMATION");
            table.AddColumn("DETAILS");

            table.AddRow(
                "Candidate ID",
                candidate.CandidateId.ToString());

            table.AddRow(
                "Name",
                Markup.Escape(candidate.Name));

            table.AddRow(
                "Position",
                Markup.Escape(candidate.Position));

            table.AddRow(
                "Biography",
                Markup.Escape(candidate.Biography));

            AnsiConsole.Write(table);

            Pause();
        }

      
        private void CastVote(Student student)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]CAST YOUR VOTE[/]"));

            Voter? voter = voters.FirstOrDefault(
                v => v.StudentId.Equals(
                    student.StudentId,
                    StringComparison.OrdinalIgnoreCase));

            if (voter == null)
            {
                voter = new Voter(
                    student.StudentId, student.Name);

                voters.Add(voter);
            }

            if (candidates.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]There are no candidates available.[/]");
                return;
            }

            foreach (Vote savedVote in votes.Where(v =>
                v.VoterId.Equals(
                    student.StudentId,
                    StringComparison.OrdinalIgnoreCase)))
            {
                voter.LoadVotedPositions(savedVote.Position);
            }

         
            List<string> positions = GetOrderedPositions();

            var positionTable = new Table();

            positionTable.Border(TableBorder.Rounded);
            positionTable.BorderColor(Color.Green);
            positionTable.AddColumn(
                new TableColumn("[bold cyan]ORDER[/]").Centered());
            positionTable.AddColumn("[bold cyan]POSITION[/]");
            positionTable.AddColumn("[bold cyan]VOTING STATUS[/]");

            int order = 1;

            foreach (string position in positions)
            {
                string status = voter.HasVotedFor(position)
                    ? "[green]Already Voted[/]"
                    : "[yellow]Not Yet Voted[/]";

                positionTable.AddRow(
                    order.ToString(),
                    Markup.Escape(position),
                    status);

                order++;
            }

            AnsiConsole.Write(positionTable);

            List<string> pending = positions
                .Where(p => !voter.HasVotedFor(p))
                .ToList();

            if (pending.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "\n[red]You have completed voting for all available positions.[/]");
                return;
            }

            AnsiConsole.MarkupLine(
                "\n[grey]You will vote one position at a time. " +
                "[/]");

            AnsiConsole.MarkupLine("\n[grey]Press any key to start voting...[/]");
            Console.ReadKey(true);

            int step = 0;
            int recorded = 0;
            bool finished = true;

            foreach (string position in pending)
            {
                step++;

                if (!VoteForPosition(
                    student, voter, position, step, pending.Count))
                {
                    finished = false;
                    break;
                }

                recorded++;
            }

            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]VOTING SUMMARY[/]"));

            if (finished)
            {
                AnsiConsole.MarkupLine(
                    "\n[bold green]Thank you! You have voted for every position.[/]");
            }
            else
            {
                AnsiConsole.MarkupLine(
                    $"\n[yellow]Voting paused. Votes recorded this session: {recorded}.[/]");

                AnsiConsole.MarkupLine(
                    "[grey]Your saved votes are kept. Choose Cast Vote again to continue with the next position.[/]");
            }
        }

        private bool VoteForPosition(
    Student student,
    Voter voter,
    string position,
    int step,
    int totalSteps)
        {
            const string stopChoice = "Stop voting and return to menu";

            List<Candidate> positionCandidates = candidates
                .Where(c => c.Position.Equals(
                    position,
                    StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.CandidateId)
                .ToList();

            if (positionCandidates.Count == 0)
                return true;

            while (true)
            {
                AnsiConsole.Clear();

                AnsiConsole.Write(
                    new Rule($"[bold green]BALLOT: {Markup.Escape(position.ToUpperInvariant())}[/]"));

                AnsiConsole.MarkupLine(
                    $"[grey]Position {step} of {totalSteps}[/]\n");

                var table = new Table();

                table.Border(TableBorder.Rounded);
                table.BorderColor(Color.Green);
                table.AddColumn(
                    new TableColumn("[bold cyan]NO.[/]").Centered());
                table.AddColumn("[bold cyan]CANDIDATE[/]");
                table.AddColumn("[bold cyan]BIOGRAPHY[/]");

                var labelMap = new Dictionary<string, Candidate>();

                // Numbering restarts at 1 for every position
                int number = 1;

                foreach (Candidate candidate in positionCandidates)
                {
                    table.AddRow(
                        number.ToString(),
                        Markup.Escape(candidate.Name),
                        Markup.Escape(candidate.Biography));

                    labelMap[$"{number}. {candidate.Name}"] = candidate;

                    number++;
                }

                AnsiConsole.Write(table);

                List<string> choices = labelMap.Keys.ToList();
                choices.Add(stopChoice);

                string selected = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title($"\n[cyan]Vote for {Markup.Escape(position)}:[/]")
                        .HighlightStyle(new Style(Color.Green))
                        .AddChoices(choices));

                if (selected == stopChoice)
                    return false;

                Candidate selectedCandidate = labelMap[selected];

                bool confirmed = AnsiConsole.Confirm(
                    $"Confirm your vote for [bold]{Markup.Escape(selectedCandidate.Name)}[/] as {Markup.Escape(position)}?",
                    true);

                if (!confirmed)
                    continue;

                bool alreadyRecorded = votes.Any(v =>
                    v.VoterId.Equals(
                        student.StudentId,
                        StringComparison.OrdinalIgnoreCase) &&
                    v.Position.Equals(
                        selectedCandidate.Position,
                        StringComparison.OrdinalIgnoreCase));

                if (alreadyRecorded ||
                    voter.HasVotedFor(selectedCandidate.Position))
                {
                    AnsiConsole.MarkupLine(
                        "[red]You have already voted for this position.[/]");
                    System.Threading.Thread.Sleep(900);
                    return true;
                }

                Vote vote = new Vote(
                    student.StudentId,
                    selectedCandidate.CandidateId,
                    selectedCandidate.Position);

                if (!vote.ValidateVote(selectedCandidate))
                {
                    AnsiConsole.MarkupLine("[red]Invalid vote.[/]");
                    System.Threading.Thread.Sleep(900);
                    return false;
                }

                if (!voter.Vote(selectedCandidate.Position))
                {
                    AnsiConsole.MarkupLine(
                        "[red]You have already voted for this position.[/]");
                    System.Threading.Thread.Sleep(900);
                    return true;
                }

                votes.Add(vote);
                selectedCandidate.AddVote();

                SaveAllData();

                AnsiConsole.MarkupLine(
                    $"\n[bold green]Your vote for {Markup.Escape(position)} has been recorded![/]");

                System.Threading.Thread.Sleep(900);
                return true;
            }
        }

        private void DisplayVoters()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]REGISTERED STUDENTS[/]"));

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Blue);

            table.AddColumn("[bold cyan]STUDENT ID[/]");
            table.AddColumn("[bold cyan]NAME[/]");
            table.AddColumn("[bold cyan]VOTING STATUS[/]");

            List<string> ballotPositions = GetOrderedPositions();

            foreach (Voter voter in voters)
            {
                int done = ballotPositions.Count(p => voter.HasVotedFor(p));

                string status;

                if (done == 0)
                    status = "[yellow]Not Voted[/]";
                else if (done >= ballotPositions.Count)
                    status = "[green]Voted[/]";
                else
                    status = $"[cyan]Partial ({done}/{ballotPositions.Count})[/]";

                table.AddRow(
                    Markup.Escape(voter.StudentId),
                    Markup.Escape(voter.Name),
                    status);
            }

            if (voters.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No registered students found.[/]");
            }
            else
            {
                AnsiConsole.Write(table);
            }

            AnsiConsole.MarkupLine(
                $"\n[bold cyan]Total Registered Students:[/] {voters.Count}");

            Pause();
        }

     
        private void DisplayVotingRecords()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]VOTING RECORDS[/]"));

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Blue);

            table.AddColumn("[bold cyan]STUDENT ID[/]");
            table.AddColumn("[bold cyan]CANDIDATE ID[/]");
            table.AddColumn("[bold cyan]POSITION[/]");

            foreach (Vote vote in votes)
            {
                table.AddRow(
                    Markup.Escape(vote.VoterId),
                    vote.CandidateId.ToString(),
                    Markup.Escape(vote.Position));
            }

            if (votes.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No voting records available.[/]");
            }
            else
            {
                AnsiConsole.Write(table);
            }

            AnsiConsole.MarkupLine(
                $"\n[bold cyan]Total Votes Recorded:[/] {votes.Count}");

            Pause();
        }

        public void ShowResults()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]ELECTION RESULTS[/]"));

            if (candidates.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No election results available.[/]");
                AnsiConsole.MarkupLine(
                    $"\n[bold cyan]Total Votes Cast:[/] {votes.Count}");
                Pause();
                return;
            }

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Blue);

            table.AddColumn(
                new TableColumn("[bold cyan]RANK[/]").Centered());
            table.AddColumn("[bold cyan]CANDIDATE[/]");
            table.AddColumn("[bold cyan]POSITION[/]");
            table.AddColumn(
                new TableColumn("[bold cyan]VOTES[/]").RightAligned());
            table.AddColumn("[bold cyan]STATUS[/]");

            var groups = candidates
                .GroupBy(c => c.Position, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => PositionRank(g.Key));

            foreach (var group in groups)
            {
                var ordered = group
                    .OrderByDescending(c => c.VoteCount)
                    .ThenBy(c => c.CandidateId)
                    .ToList();

                int topVotes = ordered[0].VoteCount;
                int topCount = ordered.Count(c => c.VoteCount == topVotes);

                int rank = 0;
                int previousVotes = -1;
                int index = 0;

                foreach (Candidate candidate in ordered)
                {
                    index++;

                    if (candidate.VoteCount != previousVotes)
                        rank = index;

                    previousVotes = candidate.VoteCount;

                    string status = "";

                    if (topVotes > 0 && candidate.VoteCount == topVotes)
                    {
                        status = topCount > 1
                            ? "[yellow]TIE[/]"
                            : "[bold green]LEADING[/]";
                    }

                    table.AddRow(
                        rank.ToString(),
                        Markup.Escape(candidate.Name),
                        Markup.Escape(candidate.Position),
                        candidate.VoteCount.ToString(),
                        status);
                }

                table.AddEmptyRow();
            }

            AnsiConsole.Write(table);

            AnsiConsole.MarkupLine(
                $"\n[bold cyan]Total Votes Cast:[/] {votes.Count}");

            Pause();
        }
        private void ShowStatistics()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]ELECTION STATISTICS[/]"));

            if (candidates.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No candidates available.[/]");
                Pause();
                return;
            }

            var chart = new BarChart()
                .Width(70)
                .Label("[bold yellow]Candidate Vote Distribution[/]")
                .CenterLabel();

            foreach (Candidate candidate in candidates
                .OrderBy(c => PositionRank(c.Position))
                .ThenBy(c => c.CandidateId))
            {
                chart.AddItem(
                    Markup.Escape(candidate.Name),
                    candidate.VoteCount,
                    Color.Green);
            }

            AnsiConsole.Write(chart);

            AnsiConsole.MarkupLine(
                $"\n[bold cyan]Total Votes:[/] {votes.Count}");

            Pause();
        }

       
        private void ShowVoterParticipation()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]VOTER PARTICIPATION[/]"));

            List<string> ballotPositions = GetOrderedPositions();

            int voted = voters.Count(v =>
                ballotPositions.Count > 0 &&
                ballotPositions.All(p => v.HasVotedFor(p)));
            int notVoted = voters.Count(v =>
                !ballotPositions.Any(p => v.HasVotedFor(p)));
            int partial = voters.Count - voted - notVoted;

            if (voters.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No registered voter records available.[/]");

                Pause();
                return;
            }

            var chart = new BreakdownChart()
                .Width(60)
                .ShowPercentage();

            chart.AddItem("Voted (all positions)", voted, Color.Green);

            if (partial > 0)
                chart.AddItem("Partially Voted", partial, Color.Aqua);

            chart.AddItem("Not Yet Voted", notVoted, Color.Yellow);

            AnsiConsole.Write(chart);

            AnsiConsole.MarkupLine(
                $"\n[bold cyan]Total Registered Voters:[/] {voters.Count}");

            AnsiConsole.MarkupLine(
                $"[green]Voted (all positions): {voted}[/]");

            if (partial > 0)
                AnsiConsole.MarkupLine(
                    $"[cyan]Partially Voted: {partial}[/]");

            AnsiConsole.MarkupLine(
                $"[yellow]Not Yet Voted: {notVoted}[/]");

            Pause();
        }

       
        private void ShowPositionResults()
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]VOTES PER POSITION[/]"));

            var positionResults = candidates
                .GroupBy(c => c.Position)
                .Select(g => new
                {
                    Position = g.Key,
                    TotalVotes = g.Sum(c => c.VoteCount)
                })
                .OrderBy(r => PositionRank(r.Position))
                .ToList();

            if (positionResults.Count == 0)
            {
                AnsiConsole.MarkupLine(
                    "[yellow]No election results available.[/]");
                Pause();
                return;
            }

            var chart = new BarChart()
                .Width(70)
                .Label("[bold yellow]Vote Distribution by Position[/]")
                .CenterLabel();

            foreach (var result in positionResults)
            {
                chart.AddItem(
                    Markup.Escape(result.Position),
                    result.TotalVotes,
                    Color.Blue);
            }

            AnsiConsole.Write(chart);

            Pause();
        }

       
        private void ShowCandidateStatistics(
            CandidateUser candidateUser)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]MY ELECTION STATISTICS[/]"));

            Candidate candidate = candidates.FirstOrDefault(
                c => c.CandidateId == candidateUser.CandidateId);

            if (candidate == null)
            {
                AnsiConsole.MarkupLine(
                    "[red]Candidate profile not found.[/]");
                Pause();
                return;
            }

            List<Candidate> samePosition = candidates
                .Where(c => c.Position.Equals(
                    candidate.Position,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            int positionTotal = samePosition.Sum(c => c.VoteCount);

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.AddColumn("STATISTIC");
            table.AddColumn("VALUE");

            table.AddRow(
                "Candidate",
                Markup.Escape(candidate.Name));

            table.AddRow(
                "Position",
                Markup.Escape(candidate.Position));

            table.AddRow(
                "My Votes",
                candidate.VoteCount.ToString());

            table.AddRow(
                "Total Votes for Position",
                positionTotal.ToString());

            double percentage = positionTotal == 0
                ? 0
                : (double)candidate.VoteCount / positionTotal * 100;

            table.AddRow(
                "Vote Share",
                percentage.ToString("F2") + "%");

            AnsiConsole.Write(table);

            var chart = new BarChart()
                .Width(65)
                .Label("[bold yellow]Voting Results for My Position[/]")
                .CenterLabel();

            foreach (Candidate other in samePosition)
            {
                chart.AddItem(
                    Markup.Escape(other.Name),
                    other.VoteCount,
                    other.CandidateId == candidate.CandidateId
                        ? Color.Green
                        : Color.Blue);
            }

            AnsiConsole.Write(chart);

            Pause();
        }

     
        private void ShowCandidatePositionResults(
            CandidateUser candidateUser)
        {
            AnsiConsole.Clear();

            AnsiConsole.Write(
                new Rule("[bold cyan]MY POSITION RESULTS[/]"));

            Candidate candidate = candidates.FirstOrDefault(
                c => c.CandidateId == candidateUser.CandidateId);

            if (candidate == null)
            {
                AnsiConsole.MarkupLine(
                    "[red]Candidate profile not found.[/]");
                Pause();
                return;
            }

            var table = new Table();

            table.Border(TableBorder.Rounded);
            table.AddColumn("CANDIDATE");
            table.AddColumn("POSITION");
            table.AddColumn("TOTAL VOTES");

            foreach (Candidate other in candidates
                .Where(c => c.Position.Equals(
                    candidate.Position,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(c => c.VoteCount))
            {
                table.AddRow(
                    Markup.Escape(other.Name),
                    Markup.Escape(other.Position),
                    other.VoteCount.ToString());
            }

            AnsiConsole.Write(table);

            Pause();
        }

     
        private bool SaveAllData()
        {
            try
            {
                fileManager.SaveCandidates(candidates);
                fileManager.SaveVoters(voters);
                fileManager.SaveVotes(votes);
                fileManager.SaveUsers(userManager.Users);
                fileManager.SaveAnnouncements(announcements);
                return true;
            }
            catch (Exception ex) when (
                ex is IOException || ex is UnauthorizedAccessException)
            {
                AnsiConsole.MarkupLine(
                    $"\n[bold red]Could not save data: {Markup.Escape(ex.Message)}[/]");
                return false;
            }
        }

        private static readonly string[] StandardPositions =
        {
            "President",
            "Vice President",
            "Secretary",
            "Treasurer"
        };

        private static int PositionRank(string position)
        {
            string name = (position ?? string.Empty).Trim();

            for (int i = 0; i < StandardPositions.Length; i++)
            {
                if (StandardPositions[i].Equals(
                    name, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return StandardPositions.Length;
        }
        private List<string> GetOrderedPositions()
        {
            return candidates
                .Select(c => c.Position)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select((position, index) => new { position, index })
                .OrderBy(x => PositionRank(x.position))
                .ThenBy(x => x.index)
                .Select(x => x.position)
                .ToList();
        }
        private static Color ThemeToColor(string theme)
        {
            switch (theme)
            {
                case "yellow": return Color.Yellow;
                case "blue": return Color.Blue;
                case "white": return Color.White;
                case "green": return Color.Green;
                default: return Color.Cyan1;
            }
        }

        private void ShowDashboardHeader(User user, string title)
        {
            AnsiConsole.Clear();

            Color color = ThemeToColor(user.ThemeColor);

            Rule rule = new Rule(
                $"[bold {user.ThemeColor}]{title}[/]");
            rule.Style = new Style(color);
            AnsiConsole.Write(rule);

            Panel welcome = new Panel(
                $"[bold]Welcome, {Markup.Escape(user.Name)}[/]\n" +
                $"[grey]{Markup.Escape(user.RoleDescription)}[/]");

            welcome.Border = BoxBorder.Rounded;
            welcome.BorderStyle = new Style(color);
            welcome.Padding = new Padding(2, 0, 2, 0);

            AnsiConsole.Write(welcome);
            AnsiConsole.WriteLine();
        }
        private int ShowMenu(string title, string themeColor, params string[] options)
        {
            string selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"[bold {themeColor}]{title}[/]")
                    .PageSize(Math.Min(options.Length, 10))
                    .HighlightStyle(new Style(ThemeToColor(themeColor)))
                    .AddChoices(options));

            return Array.IndexOf(options, selected) + 1;
        }

        private static string PromptRequired(string label, bool secret = false)
        {
            TextPrompt<string> prompt = new TextPrompt<string>($"[cyan]{label}[/]")
                .Validate(value =>
                    string.IsNullOrWhiteSpace(value) || value.Contains('|')
                        ? ValidationResult.Error(
                            "[red]This field is required and cannot contain the '|' character.[/]")
                        : ValidationResult.Success());

            if (secret)
                prompt = prompt.Secret();

            string result = AnsiConsole.Prompt(prompt);

            return secret ? result : result.Trim();
        }

        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }
}
