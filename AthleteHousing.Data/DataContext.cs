using AthleteHousing.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AthleteHousing.Data;

public sealed class DataContext(string connectionString) : DbContext
{
    public const string ConnectionStringVariable = "ATHLETE_HOUSING_CONNECTION_STRING";
    public const string DefaultConnectionString =
        "Host=localhost;Port=5432;Database=athlete_housing;Username=postgres";

    public DbSet<Athlete> Athletes => Set<Athlete>();
    public DbSet<SportType> SportTypes => Set<SportType>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<HotelType> HotelTypes => Set<HotelType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Placement> Placements => Set<Placement>();

    public DbSet<CheckInOperation> CheckIns => Set<CheckInOperation>();
    public DbSet<CheckOutOperation> CheckOuts => Set<CheckOutOperation>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseNpgsql(connectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SportType>().HasIndex(sport => sport.Name).IsUnique();
        modelBuilder.Entity<HotelType>().HasIndex(type => type.Name).IsUnique();

        modelBuilder.Entity<Athlete>()
            .HasOne(athlete => athlete.SportType).WithMany().HasForeignKey(athlete => athlete.SportTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Hotel>()
            .HasOne<HotelType>().WithMany().HasForeignKey(hotel => hotel.HotelTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Room>()
            .HasOne<Hotel>().WithMany().HasForeignKey(room => room.HotelId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Room>().HasIndex(room => new { room.HotelId, room.Number }).IsUnique();
        modelBuilder.Entity<Room>().ToTable(table =>
            table.HasCheckConstraint("CK_Rooms_Type", "\"Type\" IN (1, 2, 3)"));

        modelBuilder.Entity<CheckInOperation>().HasNoKey().ToView("CheckIns");
        modelBuilder.Entity<CheckOutOperation>().HasNoKey().ToView("CheckOuts");

        // Placement is the association between athletes and rooms and carries the stay dates.
        modelBuilder.Entity<Placement>()
            .HasOne<Athlete>().WithMany().HasForeignKey(placement => placement.AthleteId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Placement>()
            .HasOne<Room>().WithMany().HasForeignKey(placement => placement.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Placement>().HasIndex(placement => new { placement.AthleteId, placement.CheckIn });
        modelBuilder.Entity<Placement>().HasIndex(placement => new { placement.RoomId, placement.CheckIn });
        modelBuilder.Entity<Placement>().ToTable(table =>
            table.HasCheckConstraint("CK_Placements_Dates", "check_out > check_in"));
    }
}
