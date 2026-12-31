using D9bolic.Identity.Client.Extensions;
using D9bolic.TableTop.UI.Blazor.Components;
using D9bolic.TableTop.UI.Blazor.Configuration;
using D9bolic.TableTop.UI.Blazor.Services;
using D9bolic.TableTop.UI.Blazor.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Hosting.WindowsServices;

var applicationOptions = new WebApplicationOptions
{
    Args = args,
    ContentRootPath = WindowsServiceHelpers.IsWindowsService() ? AppContext.BaseDirectory : default
};

var builder = WebApplication.CreateBuilder(applicationOptions);
builder.Host.UseWindowsService();
builder.Host.UseSystemd();

var authConfig = new ITableTopUiAuthConfigImplementation();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.WithRenderingDependencies();

builder.Services.AddScoped(sp => new HttpClient
{
});

// Wire up cookie + OIDC auth-code + PKCE for Blazor Server circuits.
builder.Services.AddD9bolicUserContextAuth(auth =>
    auth.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
    {
        options.Authority = authConfig.Authority;
        options.ClientId = "tabletop.ui";
        options.ClientSecret = authConfig.ClientSecret;
        options.ResponseType = "code";
        options.UsePkce = true;
        options.SaveTokens = true;
        options.RequireHttpsMetadata = false;
        options.CallbackPath = "/signin-oidc";
        options.SignedOutCallbackPath = "/signout-callback-oidc";
        // tabletop.ui is registered with no API scopes (it calls no D9bolic APIs),
        // so only the identity scopes are requested.
        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");

        // SameSite=None+Secure required for cross-site form_post callback:
        // Identity (VM:7000) → UI Server (localhost or VM on different port).
        // Without None the browser drops the correlation cookie on the POST redirect.
        options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.NonceCookie.SameSite = SameSiteMode.None;
        options.NonceCookie.Expiration = TimeSpan.FromMinutes(5);
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.CorrelationCookie.SameSite = SameSiteMode.None;
        options.CorrelationCookie.Expiration = TimeSpan.FromMinutes(5);

        // Accept self-signed cert during back-channel discovery and token exchange.
        options.BackchannelHttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
    }));

// Force OIDC challenge for any unauthenticated request:
// anonymous → 302 /connect/authorize → login form → /signin-oidc → original page.
builder.Services.PostConfigure<AuthenticationOptions>(options =>
{
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    options.DefaultSignOutScheme = OpenIdConnectDefaults.AuthenticationScheme;
});

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

// Single Kestrel endpoint per environment (HTTP locally, HTTPS on the VM) —
// UseHttpsRedirection would hang requests when no HTTPS endpoint exists.

// Static files must precede UseAuthorization so the FallbackPolicy doesn't
// 302 stylesheets and framework scripts to Identity.
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// OIDC challenge endpoint — RedirectToLogin component navigates here, we issue 302 to Identity.
app.MapGet("/login", (HttpContext ctx, string? returnUrl) =>
{
    var redirect = string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl;
    return Results.Challenge(
        new AuthenticationProperties { RedirectUri = redirect },
        [OpenIdConnectDefaults.AuthenticationScheme]);
});

// Logout: SignOut from cookie + OIDC end_session.
app.MapPost("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.SignOut(
        new AuthenticationProperties { RedirectUri = "/" },
        [OpenIdConnectDefaults.AuthenticationScheme]);
}).RequireAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
