Create the initial migration and database:

bash
dotnet ef migrations add InitialCreate
dotnet ef database update

Default Admin Login

Seeded automatically on first run:

Email: admin@loanmanagement.com
Password: Admin@123
Seeded Data
3 roles: Admin, Customer, Officer
1 Admin account (above)
4 loan types: Home Loan, Education Loan, Car Loan, Personal Loan
3 feedback questions