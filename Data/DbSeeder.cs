using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagement.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            var userManager = service.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();

            // Seed Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            if (!await roleManager.RoleExistsAsync("Employee"))
                await roleManager.CreateAsync(new IdentityRole("Employee"));
            if (!await roleManager.RoleExistsAsync("MaintenanceEngineer"))
                await roleManager.CreateAsync(new IdentityRole("MaintenanceEngineer"));

            // Seed Admin User
            // Seed Admin User
            var adminUser = await userManager.FindByEmailAsync("admin@gmail.com");
            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = "admin@gmail.com", Email = "admin@gmail.com", EmailConfirmed = true };
                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Seed Employee User and link to Employee record
            var employeeUser = await userManager.FindByEmailAsync("employee@gmail.com");
            if (employeeUser == null)
            {
                employeeUser = new IdentityUser { UserName = "employee@gmail.com", Email = "employee@gmail.com", EmailConfirmed = true };
                await userManager.CreateAsync(employeeUser, "Employee@123");
                await userManager.AddToRoleAsync(employeeUser, "Employee");
            }

            // Ensure Employee Record Exists
            var context = service.GetRequiredService<ApplicationDbContext>();
            if (!context.Employees.Any(e => e.ApplicationUserId == employeeUser.Id))
            {
                var employee = new AssetManagement.DataModel.Employee
                {
                    EmployeeId = Guid.NewGuid(),
                    FullName = "Default Employee",
                    Email = employeeUser.Email,
                    ApplicationUserId = employeeUser.Id,
                    JobTitle = "Employee",
                    NID = "1234567890", // Adding required fields
                    Phone = "1234567890",
                    Address = "Default Address",
                    Gender = "Other",
                    Age = 30,
                    Birthdate = DateTime.Now.AddYears(-30)
                };
                context.Employees.Add(employee);
                await context.SaveChangesAsync();
            }

            // Seed Maintenance Engineer User and link to Employee record
            var engineerUser = await userManager.FindByEmailAsync("engineer@gmail.com");
            if (engineerUser == null)
            {
                engineerUser = new IdentityUser { UserName = "engineer@gmail.com", Email = "engineer@gmail.com", EmailConfirmed = true };
                await userManager.CreateAsync(engineerUser, "Engineer@123");
                await userManager.AddToRoleAsync(engineerUser, "MaintenanceEngineer");
            }

            // Ensure Engineer Record Exists
            if (!context.Employees.Any(e => e.ApplicationUserId == engineerUser.Id))
            {
                var engineer = new AssetManagement.DataModel.Employee
                {
                    EmployeeId = Guid.NewGuid(),
                    FullName = "Default Engineer",
                    Email = engineerUser.Email,
                    ApplicationUserId = engineerUser.Id,
                    JobTitle = "Maintenance Engineer",
                    NID = "0987654321", // Adding required fields
                    Phone = "0987654321",
                    Address = "Default Address",
                    Gender = "Other",
                    Age = 30,
                    Birthdate = DateTime.Now.AddYears(-30)
                };
                context.Employees.Add(engineer);
                await context.SaveChangesAsync();
            }
        }
    }
}