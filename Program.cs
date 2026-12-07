using System;
using System.IO;
using Spectre.Console;

namespace BallotBridge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                BallotBridge app = new BallotBridge();
                app.Run();
            }
            catch (Exception ex) when (
                ex is IOException || ex is UnauthorizedAccessException)
            {
               
                AnsiConsole.MarkupLine(
                    "[bold red]BallotBridge could not read its data files.[/]");
                AnsiConsole.MarkupLine(
                    $"[red]{Markup.Escape(ex.Message)}[/]");
                AnsiConsole.MarkupLine(
                    "[yellow]Close any program that has the Data files open and try again.[/]");
            }
        }
    }
}
