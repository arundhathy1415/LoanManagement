using LoanManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.API.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            db.Database.Migrate();

            if (!db.Roles.Any())
            {
                db.Roles.AddRange(
                    new Role { Name = "Admin" },
                    new Role { Name = "Customer" },
                    new Role { Name = "Officer" }
                );
                db.SaveChanges();
            }

            var adminRole = db.Roles.First(r => r.Name == "Admin");

            if (!db.Users.Any(u => u.Role!.Name == "Admin"))
            {
                db.Users.Add(new User
                {
                    FullName = "System Admin",
                    Email = "admin@loanmanagement.com",
                    // Default password: Admin@123 (BCrypt hash generated at seed time below)
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    RoleId = adminRole.Id,
                    Status = "Approved"
                });
                db.SaveChanges();
            }

            if (!db.LoanTypes.Any())
            {
                db.LoanTypes.AddRange(
                    new LoanType { Name = "Home Loan", Description = "Loan for purchasing or constructing a home", InterestRate = 8.5m, MaxTenureMonths = 240 },
                    new LoanType { Name = "Education Loan", Description = "Loan for higher education expenses", InterestRate = 7.0m, MaxTenureMonths = 120 },
                    new LoanType { Name = "Car Loan", Description = "Loan for purchasing a vehicle", InterestRate = 9.0m, MaxTenureMonths = 84 },
                    new LoanType { Name = "Personal Loan", Description = "General purpose personal loan", InterestRate = 12.0m, MaxTenureMonths = 60 }
                );
                db.SaveChanges();
            }

            if (!db.FeedbackQuestions.Any())
            {
                db.FeedbackQuestions.AddRange(
                    new FeedbackQuestion { Question = "How satisfied are you with our loan approval process?" },
                    new FeedbackQuestion { Question = "How would you rate the responsiveness of our loan officers?" },
                    new FeedbackQuestion { Question = "Would you recommend our services to others?" }
                );
                db.SaveChanges();
            }
        }
    }
}
