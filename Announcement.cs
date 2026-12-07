
using System;
using System.Globalization;

namespace BallotBridge
{
    public class Announcement
    {
        public int AnnouncementId { get; private set; }
        public string Title { get; private set; }
        public string Message { get; private set; }
        public string PostedBy { get; private set; }
        public DateTime DatePosted { get; private set; }

        public Announcement(
            int announcementId,
            string title,
            string message,
            string postedBy,
            DateTime datePosted)
        {
            AnnouncementId = announcementId;
            Title = title;
            Message = message;
            PostedBy = postedBy;
            DatePosted = datePosted;
        }

        public void DisplayAnnouncement()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Message: {Message}");
            Console.WriteLine($"Posted by: {PostedBy}");
            Console.WriteLine($"Date: {DatePosted.ToString("dd/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture).ToLowerInvariant()}");
            Console.WriteLine("--------------------------------");
        }
    }
}
