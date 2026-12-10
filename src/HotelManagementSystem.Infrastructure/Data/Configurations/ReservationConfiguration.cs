using HotelManagementSystem.Domain.Entities.Guests;
using HotelManagementSystem.Domain.Entities.Hotels;
using HotelManagementSystem.Domain.Entities.Reservations;
using HotelManagementSystem.Domain.Entities.Rooms;
using HotelManagementSystem.Domain.Entities.Rooms.RoomCategories;
using HotelManagementSystem.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelManagementSystem.Infrastructure.Data.Configurations
{
       public sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
       {
              public void Configure(EntityTypeBuilder<Reservation> builder)
              {
                     builder.ToTable("Reservations");

                     builder.HasKey(r => r.Id);

                     builder.HasOne(r => r.Guest)
                             .WithMany()
                             .HasForeignKey(r => r.GuestId)
                             .OnDelete(DeleteBehavior.Restrict);


                     builder.HasOne(r => r.Room)
                         .WithMany()
                         .HasForeignKey(r => r.RoomId)
                         .OnDelete(DeleteBehavior.Restrict);


                     builder.HasOne<Hotel>()
                            .WithMany()
                            .HasForeignKey(s => s.HotelId)
                            .OnDelete(DeleteBehavior.Restrict);


                     builder.HasOne(r => r.RoomCategory)
                            .WithMany()
                            .HasForeignKey(s => s.RoomCategoryId)
                            .OnDelete(DeleteBehavior.Restrict);

                     builder.Property(r => r.GuestId)
                            .IsRequired();

                     builder.Property(r => r.RoomId)
                            .IsRequired(false);

                     builder.Property(r => r.Status)
                            .IsRequired()
                            .HasConversion<string>()
                            .HasMaxLength(20);

                     builder.Property(r => r.CheckInDate)
                            .IsRequired();

                     builder.Property(r => r.CheckOutDate)
                            .IsRequired();

                     builder.ComplexProperty(p => p.BasePricePerNight,
                         m => m.ConfigureMoney("BasePricePerNight_Amount", "BasePricePerNight_Currency"));

                     builder.ComplexProperty(p => p.TotalAmount,
                         m => m.ConfigureMoney("TotalAmount_Amount", "TotalAmount_Currency"));

                     builder.HasIndex(r => new { r.GuestId, r.RoomCategoryId, r.CheckInDate, r.CheckOutDate })
                            .IsUnique()
                            .HasFilter("[Status] IN ('Pending', 'Confirmed', 'CheckedIn')")
                            .HasDatabaseName("IX_Reservations_GuestStay_Unique");

                     builder.HasIndex(r => r.GuestId);
                     builder.HasIndex(r => r.RoomId);
                     builder.HasIndex(r => r.Status);
              }
       }
}
