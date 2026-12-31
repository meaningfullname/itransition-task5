using System.Security.Claims;
using System.Threading.Channels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Task5;
using Task5.Data;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls($"http://0.0.0.0:{Environment.GetEnvironmentVariable("PORT") ?? "8080"}");

builder.Services.AddDbContext<AppDb>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddDataProtection().SetApplicationName("task5").PersistKeysToDbContext<AppDb>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton(Channel.CreateUnbounded<ConfirmationMail>());
builder.Services.AddHostedService<MailSender>();
builder.Services.AddRazorPages(o =>
{
    o.Conventions.AuthorizeFolder("/");
    foreach (var page in new[] { "/Login", "/Register", "/Confirm", "/Error" })
        o.Conventions.AllowAnonymousToPage(page);
});
builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = "/login";
    o.Events.OnValidatePrincipal = CheckUser;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDb>().Database.Migrate();

app.UseExceptionHandler("/error");
app.UseStatusCodePagesWithReExecute("/error", "?code={0}");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();

static async Task CheckUser(CookieValidatePrincipalContext context)
{
    var db = context.HttpContext.RequestServices.GetRequiredService<AppDb>();
    var id = int.Parse(context.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    if (user is { IsBlocked: false })
        return;

    var tempData = context.HttpContext.RequestServices.GetRequiredService<ITempDataDictionaryFactory>().GetTempData(context.HttpContext);
    tempData.Notify($"You have been signed out because your account {(user is null ? "was deleted" : "is blocked")}.", "alert-warning");
    tempData.Save();

    context.RejectPrincipal();
    await context.HttpContext.SignOutAsync();
}
