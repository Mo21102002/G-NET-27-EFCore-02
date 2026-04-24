using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using G_NET_27_EFCore_02.Models;

namespace G_NET_27_EFCore_02.Fluent_API
{
    // ================================
    // 🏢 Organizer Configuration
    // ================================
    public class OrganizerConfiguration : IEntityTypeConfiguration<Organizer>
    {
        public void Configure(EntityTypeBuilder<Organizer> builder)
        {
            // 🔑 Primary Key
            builder.HasKey(o => o.Id);

            // 📌 Required + Max Length
            builder.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(100);

            // 🔗 One-to-One Relationship (Organizer ↔ Profile)
            builder.HasOne(o => o.Profile)
                .WithOne(p => p.Organizer)
                .HasForeignKey<Profile>(p => p.OrganizerId) // FK في Profile
                .OnDelete(DeleteBehavior.Cascade); // حذف الكل لو Organizer اتحذف

            // 🔗 One-to-Many Relationship (Organizer → Events)
            builder.HasMany(o => o.Events)
                .WithOne(e => e.Organizer)
                .HasForeignKey(e => e.OrganizerId);
        }
    }

    // ================================
    // 🧾 Profile Configuration
    // ================================
    public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
    {
        public void Configure(EntityTypeBuilder<Profile> builder)
        {
            // 🔑 Primary Key
            builder.HasKey(p => p.Id);

            // 📝 Bio column config
            builder.Property(p => p.Bio)
                .HasMaxLength(500);

            // 🌐 Website column config
            builder.Property(p => p.Website)
                .HasMaxLength(200);

            // 🖼 Logo URL column config
            builder.Property(p => p.LogoUrl)
                .HasMaxLength(200);
        }
    }

    // ================================
    // 🎫 Event Configuration
    // ================================
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            // 🔑 Primary Key
            builder.HasKey(e => e.Id);

            // 📌 Title required
            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            // 📄 Description optional
            builder.Property(e => e.Description)
                .HasMaxLength(1000);

            // 🔄 Self-Referencing Relationship
            // Event (Parent) → Sessions (Children)
            builder.HasOne(e => e.ParentEvent)
                   .WithMany(e => e.Sessions)
                   .HasForeignKey(e => e.ParentEventId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .IsRequired(false); // منع الحذف التلقائي
        }
    }

    // ================================
    // 👤 Attendee Configuration
    // ================================
    public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            // 🔑 Primary Key
            builder.HasKey(a => a.Id);

            // 📌 Full Name required
            builder.Property(a => a.FullName)
                .IsRequired()
                .HasMaxLength(100);

            // 📧 Email required
            builder.Property(a => a.Email)
                .IsRequired()
                .HasMaxLength(100);

            // 🏠 Owned Entity (Address داخل Attendee)
            builder.OwnsOne(a => a.Address, address =>
            {
                // Street configuration
                address.Property(x => x.Street)
                    .IsRequired()
                    .HasMaxLength(100);

                // City configuration
                address.Property(x => x.City)
                    .IsRequired()
                    .HasMaxLength(50);

                // Country configuration
                address.Property(x => x.Country)
                    .IsRequired()
                    .HasMaxLength(50);

                // Postal Code configuration
                address.Property(x => x.PostalCode)
                    .HasMaxLength(20);
            });
        }
    }

    // ================================
    // 🔗 Registration Configuration
    // (Many-to-Many + Payload)
    // ================================
    public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {
        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            // 🔑 Composite Primary Key
            builder.HasKey(r => new { r.AttendeeId, r.EventId });

            // 🔗 Relationship: Registration → Attendee
            builder.HasOne(r => r.Attendee)
                .WithMany(a => a.Registrations)
                .HasForeignKey(r => r.AttendeeId);

            // 🔗 Relationship: Registration → Event
            builder.HasOne(r => r.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(r => r.EventId);

            // 📅 Payload: Registration Date
            builder.Property(r => r.RegistrationDate)
                .IsRequired();

            // 📝 Optional Note
            builder.Property(r => r.Note)
                .HasMaxLength(500);
        }
    }
}