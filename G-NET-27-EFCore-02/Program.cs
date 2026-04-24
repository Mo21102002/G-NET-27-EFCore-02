using G_NET_27_EFCore_02.Models;
using G_NET_27_EFCore_02.Data;
using G_NET_27_EFCore_02.Data;
using System;

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();

        // ==============================
        // 🏢 Organizer + Profile (1-1)
        // ==============================
        var organizer = new Organizer
        {
            Name = "Tech Corp",
            CompanyName = "Tech Solutions",
            IsVerified = true,
            Profile = new Profile
            {
                Bio = "Leading Tech Events Company",
                Website = "https://techcorp.com",
                LogoUrl = "logo.png"
            }
        };

        // ==============================
        // 🎯 Main Event (Parent)
        // ==============================
        var mainEvent = new Event
        {
            Title = "Tech Conference 2026",
            Description = "Main Conference Event",
            Organizer = organizer
        };

        // ==============================
        // 🔄 Session (Child Event)
        // ==============================
        var session = new Event
        {
            Title = "AI Workshop",
            Description = "AI Deep Learning Session",
            Organizer = organizer,

            // 🔥 أهم سطر
            ParentEvent = mainEvent
        };

        // لازم نربطها في الـ collection كمان
        mainEvent.Sessions = new List<Event>
        {
            session
        };

        // ==============================
        // 👤 Attendee + Owned Address
        // ==============================
        var attendee = new Attendee
        {
            FullName = "Ahmed Ali",
            Email = "ahmed@example.com",
            Address = new Address
            {
                Street = "Tahrir St",
                City = "Cairo",
                Country = "Egypt",
                PostalCode = "11511"
            }
        };

        // ==============================
        // 🔗 Registration (M-M + Payload)
        // ==============================
        var registration = new Registration
        {
            Attendee = attendee,
            Event = mainEvent,
            RegistrationDate = DateTime.Now,
            Note = "Excited to join!"
        };

        // ==============================
        // 💾 SAVE ALL (IMPORTANT ORDER)
        // ==============================
        context.Add(organizer);
        context.Add(mainEvent);
        context.Add(attendee);
        context.Add(registration);

        context.SaveChanges();

        Console.WriteLine("✅ Data saved successfully with Self-Relationship!");
    }
}