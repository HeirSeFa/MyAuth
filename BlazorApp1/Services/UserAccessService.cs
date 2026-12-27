using BlazorApp1.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class UserAccessService(AuthenticationStateProvider authStateProvider, UserManager<ApplicationUser> userManager, NavigationManager navigation)
{
    private readonly AuthenticationStateProvider authStateProvider = authStateProvider;
    private readonly UserManager<ApplicationUser> userManager = userManager;
    private readonly NavigationManager navigation = navigation;

    public async Task<bool> EnsureUserActiveAsync()
    {
        var authState = await authStateProvider.GetAuthenticationStateAsync();
        var principal = authState.User;

        if (principal.Identity?.IsAuthenticated != true)
        {
            RedirectToLogin();
            return false;
        }

        var userId = userManager.GetUserId(principal);

        if (string.IsNullOrEmpty(userId))
        {
            RedirectToLogin();
            return false;
        }

        var user = await userManager.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null || user.IsBlocked)
        {
            RedirectToLogin();
            return false;
        }

        return true;
    }

    private void RedirectToLogin()
    {
        navigation.NavigateTo("/Account/Login", forceLoad: true);
    }
}