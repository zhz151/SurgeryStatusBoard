using Microsoft.EntityFrameworkCore;
using SurgeryStatusBoard.Models;

namespace SurgeryStatusBoard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<HallRecord> HallRecords { get; set; }
        public DbSet<OperationRoomRecord> OperationRoomRecords { get; set; }
        public DbSet<SurgeryFinishedRecord> SurgeryFinishedRecords { get; set; }
    }
}
