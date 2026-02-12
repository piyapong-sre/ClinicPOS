using Microsoft.EntityFrameworkCore;
using Clinic.Application.Auth;
using Clinic.Domain.Entities;
using Clinic.Infrastructure.Persistence;

namespace Clinic.Infrastructure.Seeding;

public class DatabaseSeeder
{
    private readonly ClinicDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseSeeder(ClinicDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync()
    {
        var strategy = _context.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            // Use a transaction to ensure atomicity
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await SeedPermissionsAsync();
                await SeedRolesAsync();
                await SeedTenantAndBranchesAsync();
                await SeedUsersAsync();

                await transaction.CommitAsync();
                Console.WriteLine("Database seeding completed successfully!");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error seeding database: {ex.Message}");
                throw;
            }
        });
    }

    private async Task SeedPermissionsAsync()
    {
        if (await _context.Permissions.AnyAsync())
        {
            Console.WriteLine("Permissions already exist, skipping...");
            return;
        }

        var permissions = new List<Permission>
        {
            // Patient permissions
            new() { Id = Guid.NewGuid(), Name = "PatientsView", Type = PermissionType.PatientsView, Description = "View patients" },
            new() { Id = Guid.NewGuid(), Name = "PatientsCreate", Type = PermissionType.PatientsCreate, Description = "Create patients" },
            new() { Id = Guid.NewGuid(), Name = "PatientsEdit", Type = PermissionType.PatientsEdit, Description = "Edit patients" },
            new() { Id = Guid.NewGuid(), Name = "PatientsDelete", Type = PermissionType.PatientsDelete, Description = "Delete patients" },

            // Appointment permissions
            new() { Id = Guid.NewGuid(), Name = "AppointmentsView", Type = PermissionType.AppointmentsView, Description = "View appointments" },
            new() { Id = Guid.NewGuid(), Name = "AppointmentsCreate", Type = PermissionType.AppointmentsCreate, Description = "Create appointments" },
            new() { Id = Guid.NewGuid(), Name = "AppointmentsEdit", Type = PermissionType.AppointmentsEdit, Description = "Edit appointments" },
            new() { Id = Guid.NewGuid(), Name = "AppointmentsDelete", Type = PermissionType.AppointmentsDelete, Description = "Delete appointments" },

            // User management permissions
            new() { Id = Guid.NewGuid(), Name = "UsersView", Type = PermissionType.UsersView, Description = "View users" },
            new() { Id = Guid.NewGuid(), Name = "UsersCreate", Type = PermissionType.UsersCreate, Description = "Create users" },
            new() { Id = Guid.NewGuid(), Name = "UsersEdit", Type = PermissionType.UsersEdit, Description = "Edit users" },
            new() { Id = Guid.NewGuid(), Name = "UsersDelete", Type = PermissionType.UsersDelete, Description = "Delete users" },

            // Branch management permissions
            new() { Id = Guid.NewGuid(), Name = "BranchesView", Type = PermissionType.BranchesView, Description = "View branches" },
            new() { Id = Guid.NewGuid(), Name = "BranchesCreate", Type = PermissionType.BranchesCreate, Description = "Create branches" },
            new() { Id = Guid.NewGuid(), Name = "BranchesEdit", Type = PermissionType.BranchesEdit, Description = "Edit branches" },
            new() { Id = Guid.NewGuid(), Name = "BranchesDelete", Type = PermissionType.BranchesDelete, Description = "Delete branches" },
        };

        await _context.Permissions.AddRangeAsync(permissions);
        await _context.SaveChangesAsync();
        Console.WriteLine($"Created {permissions.Count} permissions");
    }

    private async Task SeedRolesAsync()
    {
        if (await _context.Roles.AnyAsync())
        {
            Console.WriteLine("Roles already exist, skipping...");
            return;
        }

        var permissions = await _context.Permissions.ToListAsync();

        // Admin role - all permissions
        var adminRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Admin",
            Type = RoleType.Admin,
            Description = "Full access to all features"
        };
        foreach (var permission in permissions)
        {
            adminRole.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = permission.Id });
        }

        // User role - view/create/edit patients and appointments, view branches
        var userRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "User",
            Type = RoleType.User,
            Description = "Standard user with create/edit access"
        };
        var userPermissions = new[] { "PatientsView", "PatientsCreate", "PatientsEdit", "AppointmentsView", "AppointmentsCreate", "AppointmentsEdit", "BranchesView" };
        foreach (var permName in userPermissions)
        {
            var perm = permissions.FirstOrDefault(p => p.Name == permName);
            if (perm != null)
            {
                userRole.RolePermissions.Add(new RolePermission { RoleId = userRole.Id, PermissionId = perm.Id });
            }
        }

        // Viewer role - view only
        var viewerRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = "Viewer",
            Type = RoleType.Viewer,
            Description = "Read-only access"
        };
        var viewerPermissions = new[] { "PatientsView", "AppointmentsView", "BranchesView" };
        foreach (var permName in viewerPermissions)
        {
            var perm = permissions.FirstOrDefault(p => p.Name == permName);
            if (perm != null)
            {
                viewerRole.RolePermissions.Add(new RolePermission { RoleId = viewerRole.Id, PermissionId = perm.Id });
            }
        }

        await _context.Roles.AddRangeAsync(adminRole, userRole, viewerRole);
        await _context.SaveChangesAsync();
        Console.WriteLine("Created 3 roles: Admin, User, Viewer");
    }

    private async Task SeedTenantAndBranchesAsync()
    {
        if (await _context.Tenants.AnyAsync())
        {
            Console.WriteLine("Tenant already exists, skipping...");
            return;
        }

        // Create 1 Tenant
        var tenant = new Tenant
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Demo Clinic",
            Subdomain = "demo",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Tenants.AddAsync(tenant);

        // Create 2 Branches
        var branch1 = new Branch
        {
            Id = Guid.Parse("00000000-0000-0000-0001-000000000001"),
            TenantId = tenant.Id,
            Name = "สาขาสยาม",
            Address = "123 ถนนพระราม 1 แขวงปทุมวัน เขตปทุมวัน กรุงเทพฯ 10330",
            Phone = "02-123-4567",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var branch2 = new Branch
        {
            Id = Guid.Parse("00000000-0000-0000-0001-000000000002"),
            TenantId = tenant.Id,
            Name = "สาขาลาดพร้าว",
            Address = "456 ถนนลาดพร้าว แขวงจอมพล เขตจตุจักร กรุงเทพฯ 10900",
            Phone = "02-234-5678",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Branches.AddRangeAsync(branch1, branch2);
        await _context.SaveChangesAsync();
        Console.WriteLine("Created 1 tenant and 2 branches");
    }

    private async Task SeedUsersAsync()
    {
        if (await _context.Users.AnyAsync())
        {
            Console.WriteLine("Users already exist, skipping...");
            return;
        }

        var tenant = await _context.Tenants.FirstAsync();
        var branches = await _context.Branches.Where(b => b.TenantId == tenant.Id).ToListAsync();
        var roles = await _context.Roles.ToListAsync();

        var adminRole = roles.First(r => r.Name == "Admin");
        var userRole = roles.First(r => r.Name == "User");
        var viewerRole = roles.First(r => r.Name == "Viewer");

        // Create Admin user (assigned to both branches)
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            RoleId = adminRole.Id,
            Username = "admin",
            Email = "admin@demo-clinic.com",
            PasswordHash = _passwordHasher.HashPassword("Admin123!"),
            FirstName = "ผู้ดูแล",
            LastName = "ระบบ",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        foreach (var branch in branches)
        {
            adminUser.UserBranches.Add(new UserBranch
            {
                UserId = adminUser.Id,
                BranchId = branch.Id,
                IsPrimary = branch.Id == branches.First().Id,
                AssignedAt = DateTime.UtcNow
            });
        }

        // Create User (assigned to first branch only)
        var regularUser = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            RoleId = userRole.Id,
            Username = "user",
            Email = "user@demo-clinic.com",
            PasswordHash = _passwordHasher.HashPassword("User123!"),
            FirstName = "พนักงาน",
            LastName = "ทั่วไป",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        regularUser.UserBranches.Add(new UserBranch
        {
            UserId = regularUser.Id,
            BranchId = branches.First().Id,
            IsPrimary = true,
            AssignedAt = DateTime.UtcNow
        });

        // Create Viewer (assigned to second branch only)
        var viewerUser = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            RoleId = viewerRole.Id,
            Username = "viewer",
            Email = "viewer@demo-clinic.com",
            PasswordHash = _passwordHasher.HashPassword("Viewer123!"),
            FirstName = "ผู้ดู",
            LastName = "อย่างเดียว",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        viewerUser.UserBranches.Add(new UserBranch
        {
            UserId = viewerUser.Id,
            BranchId = branches.Last().Id,
            IsPrimary = true,
            AssignedAt = DateTime.UtcNow
        });

        await _context.Users.AddRangeAsync(adminUser, regularUser, viewerUser);
        await _context.SaveChangesAsync();

        Console.WriteLine("Created 3 users:");
        Console.WriteLine("  - admin / Admin123! (Admin role, all branches)");
        Console.WriteLine("  - user / User123! (User role, สาขาสยาม)");
        Console.WriteLine("  - viewer / Viewer123! (Viewer role, สาขาลาดพร้าว)");
    }
}
