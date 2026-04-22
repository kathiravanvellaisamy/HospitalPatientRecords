using Microsoft.EntityFrameworkCore;

namespace HospitalPatientRecords.Models
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        public DbSet<Patients> Patients { get; set; }
    }
}
