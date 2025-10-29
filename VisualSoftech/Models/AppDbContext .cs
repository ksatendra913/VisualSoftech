using Microsoft.EntityFrameworkCore;

namespace VisualSoftech.Models
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<StudentMaster> StudentMasters { get; set; }
        public DbSet<StudentDetail> StudentDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentDetail>()
                .HasOne(d => d.Student)
                .WithMany(s => s.Subjects)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
