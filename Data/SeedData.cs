using Lab1SecureSoftwareDevelopment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Lab1SecureSoftwareDevelopment.Data
{
    public static class SeedData
    {

        public static string systemPassword;
        /// <summary>
        /// Method used to Seed both Employee and Supervisor users/roles
        /// </summary>
        /// <param name="services">services</param>
        /// <returns>Task action</returns>
        public static async Task SeedUserAndRolesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            // create the database if it doesn't exist
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            // set user roles
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();


            // 1) Ensure roles
            await EnsureRoleAsync(roleManager, "Supervisor");
            await EnsureRoleAsync(roleManager, "Employee");

            // 2) Ensure users
            var supervisor = await EnsureUserAsync(userManager,
                userName: "supervisor@ssd.local",
                email: "supervisor@ssd.local",
                firstName: "Sara",
                lastName: "Supervisor",
                city: null,
                password: systemPassword);

            await EnsureInRoleAsync(userManager, supervisor, "Supervisor");

            var employee = await EnsureUserAsync(userManager,
                userName: "employee@ssd.local",
                email: "employee@ssd.local",
                firstName: "The",
                lastName: "Member",
                city: "Hamilton",
                password: systemPassword);

            await EnsureInRoleAsync(userManager, employee, "Employee");
        }
        

        /// <summary>
        /// Method which ensures user role is created/exists
        /// </summary>
        /// <param name="roleManager">the role manager</param>
        /// <param name="roleName">the name of the role</param>
        /// <returns>computed task of creating user</returns>
        /// <exception cref="Exception"></exception>
        private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var res = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!res.Succeeded) throw new Exception($"Failed to create role {roleName}: " +
                    string.Join("; ", res.Errors.Select(e => e.Description)));
            }
        }

        
        /// <summary>
        /// Method which creates and or returns user
        /// </summary>
        /// <param name="userManager">user manager</param>
        /// <param name="userName">the user name</param>
        /// <param name="email">email</param>
        /// <param name="firstName">first name</param>
        /// <param name="lastName">last name</param>
        /// <param name="city">city</param>
        /// <param name="password">password</param>
        /// <returns>the user</returns>
        /// <exception cref="Exception"></exception>
        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string userName, string email, string firstName, string lastName, string? city, string password)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = firstName,
                    LastName = lastName,
                    City = city
                };
                var create = await userManager.CreateAsync(user, password);
                if (!create.Succeeded) throw new Exception($"Failed to create user {email}: " +
                    string.Join("; ", create.Errors.Select(e => e.Description)));
            }
            return user;
        }


        /// <summary>
        /// Method which ensures user is in the specified role they should be in, otherwise, it adds the user to the role
        /// </summary>
        /// <param name="userManager">user manager</param>
        /// <param name="user">the user</param>
        /// <param name="role">the role name</param>
        /// <returns>the task of adding user to role</returns>
        /// <exception cref="Exception"></exception>
        private static async Task EnsureInRoleAsync(UserManager<ApplicationUser> userManager, ApplicationUser user, string role)
        {
            if (!await userManager.IsInRoleAsync(user, role))
            {
                var res = await userManager.AddToRoleAsync(user, role);
                if (!res.Succeeded) throw new Exception($"Failed to add {user.Email} to role {role}: " +
                    string.Join("; ", res.Errors.Select(e => e.Description)));
            }
        }
    }
}
