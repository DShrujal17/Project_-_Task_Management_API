using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjectTaskManagement.Core.Entities;
using ProjectTaskManagement.Core.Enums;
using Task = System.Threading.Tasks.Task;

namespace ProjectTaskManagement.Infrastructure.Data;

public class AdminSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        ApplicationDbContext context,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        ILogger<AdminSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var email = _configuration["AdminSeed:Email"]?.Trim();
        var password = _configuration["AdminSeed:Password"];
        var fullName = _configuration["AdminSeed:FullName"]?.Trim();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning("Admin seed credentials are not configured. Skipping initial Admin seeding.");
            return;
        }

        var normalizedEmail = email.ToLowerInvariant();

        var adminExists = await _context.Users.AnyAsync(
            u => u.Role == UserRole.Admin || u.Email.ToLower() == normalizedEmail,
            cancellationToken);

        if (adminExists)
        {
            return;
        }

        var adminUser = new User
        {
            FullName = string.IsNullOrWhiteSpace(fullName) ? "System Admin" : fullName,
            Email = normalizedEmail,
            Role = UserRole.Admin,
            IsActive = true,
            MustChangePassword = false,
            CreatedAt = DateTime.UtcNow
        };

        adminUser.PasswordHash = _passwordHasher.HashPassword(adminUser, password);

        await _context.Users.AddAsync(adminUser, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Initial Admin account seeded for {Email}.", adminUser.Email);
    }
}
