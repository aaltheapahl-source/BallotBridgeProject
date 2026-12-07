# BallotBridge

A C# console election system for school organizations. Students, candidates, officers, an adviser and an admin each log in to their own menu. Students vote position by position, and everyone can view results and statistics.

Built with C# (.NET 10) and [Spectre.Console](https://spectreconsole.net/) for the interface. Final project for CPE / OOP1.

## Features

- Role-based login: Admin, Officer, Adviser, Student and Candidate
- Admin: add candidates, create Officer, Candidate and Student accounts, view users, students, voting records and results
- Officer: monitor voters and voting records, view results, post announcements
- Adviser: read-only view of candidates, results, statistics and voting records
- Student: view candidates, cast votes, view results and announcements
- Candidate: view own profile, election statistics and results
- Voting in a fixed order: President, Vice President, Secretary, Treasurer
- One vote per student per position, with the option to pause and continue later
- Results shown as tables and charts (vote distribution, participation, votes per position)
- Data saved in text files, so it stays between runs

## Requirements

- .NET SDK that supports `net10.0`
- Visual Studio or VS Code
- A terminal that supports colors and Unicode

## How to Run

1. Clone or download this repository.
2. Open `BallotBridge.slnx` in Visual Studio and press **F5**, or run in a terminal:
   ```
   dotnet restore
   dotnet run
   ```

## Default Accounts

| Role | Username | Password |
|---|---|---|
| Admin | admin | admin123 |
| Officer | officer | officer123 |
| Adviser | adviser | adviser123 |

Student and candidate accounts are created by the admin from the Admin menu.

## Data Files

All data is stored in the `Data` folder as `|`-separated text files:

| File | Contents |
|---|---|
| `users.txt` | Login accounts |
| `candidates.txt` | Candidate profiles and vote totals |
| `voters.txt` | Registered voters and the positions they voted for |
| `votes.txt` | Every vote cast |
| `announcements.txt` | Officer announcements |

## OOP Concepts Used

- **Inheritance:** `Admin`, `Officer`, `Adviser`, `Student` and `CandidateUser` extend `User`
- **Polymorphism:** each account type overrides `Role`, `RoleDescription`, `ThemeColor` and `DisplayRole()`
- **Abstraction:** `User` is an abstract base class
- **Encapsulation:** private password field, `private set` properties, validation in `UserManager`

## Project Structure

| File | Purpose |
|---|---|
| `Program.cs` | Entry point |
| `Ballotbridge.cs` | Main application: menus, voting, results |
| `User.cs`, `Admin.cs`, `Officer.cs`, `Adviser.cs`, `Student.cs`, `CandidateUser.cs` | Account classes |
| `UserManager.cs` | Authentication and account validation |
| `Candidate.cs`, `Voters.cs`, `Vote.cs`, `Announcement.cs` | Data classes |
| `FileManager.cs` | Reading and writing the data files |

## Limitations

- Passwords are stored as plain text
- Text files are used instead of a database
- A vote cannot be changed after it is cast
