using Data.Constants;
using Data.DbContext;
using Data.Models.IdentityModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static Data.Constants.PermissionNames;

namespace Data.SeedHelpers
{
    public static class DbSeeder
    {
        public static async Task SeedAuthAsync(IServiceProvider services)
        {
            var dbContext = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();

            try
            {
                Console.WriteLine("Starting database seeding...");

                // Ensure database is created and migrated
                await dbContext.Database.MigrateAsync();

                // 1. Seed All Predefined Roles
                Console.WriteLine("Seeding roles...");
                foreach (var roleName in RoleNames.All)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        var applicationRole = new ApplicationRole
                        {
                            Name = roleName,
                            NormalizedName = roleName.ToUpper(),
                        };

                        var result = await roleManager.CreateAsync(applicationRole);

                        if (result.Succeeded)
                        {
                            Console.WriteLine($"Role '{roleName}' created successfully");
                        }
                        else
                        {
                            Console.WriteLine($"Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Role '{roleName}' already exists");
                    }
                }

                // 2. Seed All Permissions
                Console.WriteLine("Seeding permissions...");
                var permissionsAdded = 0;
                foreach (var name in PermissionNames.AllPermissions)
                {
                    if (!await dbContext.Permissions.AnyAsync(p => p.Name == name))
                    {
                        dbContext.Permissions.Add(new Permission { Name = name });
                        permissionsAdded++;
                    }
                }

                if (permissionsAdded > 0)
                {
                    await dbContext.SaveChangesAsync();
                    Console.WriteLine($"{permissionsAdded} permissions added");
                }

                // 3. Assign All Permissions To Super Admin Role
                Console.WriteLine("Assigning permissions to SuperAdmin role...");
                ApplicationRole? superAdminRole = await roleManager.FindByNameAsync(RoleNames.SuperAdmin);

                if (superAdminRole == null)
                {
                    throw new Exception("Failed to find SuperAdmin role after seeding!");
                }

                var allStoredPermissions = await dbContext.Permissions.ToListAsync();
                var rolePermissionsAdded = 0;

                foreach (var permission in allStoredPermissions)
                {
                    bool rolePermissionExists = await dbContext.RolePermissions
                        .AnyAsync(rp => rp.RoleId == superAdminRole.Id
                                     && rp.PermissionId == permission.Id);

                    if (!rolePermissionExists)
                    {
                        dbContext.RolePermissions.Add(new RolePermission
                        {
                            RoleId = superAdminRole.Id,
                            PermissionId = permission.Id
                        });
                        rolePermissionsAdded++;
                    }
                }

                if (rolePermissionsAdded > 0)
                {
                    await dbContext.SaveChangesAsync();
                    Console.WriteLine($"{rolePermissionsAdded} role permissions added to SuperAdmin");
                }

                // 4. Seed Super Admin User
                Console.WriteLine("Seeding SuperAdmin user...");
                var superAdminEmail = "superadmin@dev.com";
                var superAdminUser = await userManager.FindByEmailAsync(superAdminEmail);

                if (superAdminUser == null)
                {
                    superAdminUser = new ApplicationUser
                    {
                        UserName = superAdminEmail,
                        Email = superAdminEmail,
                        FullName = "Super Admin",
                        Gender = 0,
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = true,
                        IsActive = true,
                        IsDeleted = false,
                        DateCreated = DateTime.UtcNow,
                    };

                    var createUserResult = await userManager.CreateAsync(superAdminUser, "Admin@123456");

                    if (!createUserResult.Succeeded)
                    {
                        throw new Exception("Failed to create SuperAdmin user: " +
                            string.Join(", ", createUserResult.Errors.Select(e => e.Description)));
                    }

                    var addToRoleResult = await userManager.AddToRoleAsync(superAdminUser, RoleNames.SuperAdmin);
                    await userManager.AddToRoleAsync(superAdminUser, "Admin");   // يمنح صلاحيات الأدمن


                    if (!addToRoleResult.Succeeded)
                    {
                        throw new Exception("Failed to assign SuperAdmin role: " +
                            string.Join(", ", addToRoleResult.Errors.Select(e => e.Description)));
                    }

                    Console.WriteLine("SuperAdmin user created successfully");
                }

                Console.WriteLine("Database seeding completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred during database seeding: {ex.Message}");
                throw;
            }
        }
    }
}

