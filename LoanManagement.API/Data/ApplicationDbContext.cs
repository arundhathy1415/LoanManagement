using LoanManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<LoanOfficer> LoanOfficers => Set<LoanOfficer>();
        public DbSet<LoanType> LoanTypes => Set<LoanType>();
        public DbSet<LoanRequest> LoanRequests => Set<LoanRequest>();
        public DbSet<BackgroundVerification> BackgroundVerifications => Set<BackgroundVerification>();
        public DbSet<LoanVerification> LoanVerifications => Set<LoanVerification>();
        public DbSet<FeedbackQuestion> FeedbackQuestions => Set<FeedbackQuestion>();
        public DbSet<CustomerFeedback> CustomerFeedbacks => Set<CustomerFeedback>();
        public DbSet<HelpReport> HelpReports => Set<HelpReport>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne(u => u.Customer)
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LoanOfficer>()
                .HasOne(o => o.User)
                .WithOne(u => u.LoanOfficer)
                .HasForeignKey<LoanOfficer>(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LoanRequest>()
                .HasOne(lr => lr.Customer)
                .WithMany(c => c.LoanRequests)
                .HasForeignKey(lr => lr.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanRequest>()
                .HasOne(lr => lr.LoanType)
                .WithMany()
                .HasForeignKey(lr => lr.LoanTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanRequest>()
                .HasOne(lr => lr.AssignedOfficer)
                .WithMany()
                .HasForeignKey(lr => lr.AssignedOfficerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BackgroundVerification>()
                .HasOne(bv => bv.LoanRequest)
                .WithOne(lr => lr.BackgroundVerification)
                .HasForeignKey<BackgroundVerification>(bv => bv.LoanRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BackgroundVerification>()
                .HasOne(bv => bv.Officer)
                .WithMany(o => o.BackgroundVerifications)
                .HasForeignKey(bv => bv.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanVerification>()
                .HasOne(lv => lv.LoanRequest)
                .WithOne(lr => lr.LoanVerification)
                .HasForeignKey<LoanVerification>(lv => lv.LoanRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LoanVerification>()
                .HasOne(lv => lv.Officer)
                .WithMany(o => o.LoanVerifications)
                .HasForeignKey(lv => lv.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomerFeedback>()
                .HasOne(cf => cf.Customer)
                .WithMany(c => c.Feedbacks)
                .HasForeignKey(cf => cf.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomerFeedback>()
                .HasOne(cf => cf.FeedbackQuestion)
                .WithMany()
                .HasForeignKey(cf => cf.FeedbackQuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HelpReport>()
                .HasOne(h => h.Customer)
                .WithMany(c => c.HelpReports)
                .HasForeignKey(h => h.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HelpReport>()
                .HasOne(h => h.Officer)
                .WithMany(o => o.HelpReports)
                .HasForeignKey(h => h.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
