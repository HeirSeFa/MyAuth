using BlazorApp1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services
{
    public class UserLastLoginManager(ApplicationDbContext context, ILogger<UserLastLoginManager> logger)
    {
        private readonly ApplicationDbContext context = context;
        private readonly ILogger<UserLastLoginManager> logger = logger;

        public Task UpdateUserLastLogin(string userId)
        {
            try
            {
                return context.Users.Where(u => u.Id == userId).ExecuteUpdateAsync(s => s.SetProperty(u => u.LastLogin, DateTimeOffset.UtcNow));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while update LastLogin to user with Id:{UserId}", userId);
                throw;
            }
        }
    }
}
