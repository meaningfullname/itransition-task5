using System.ComponentModel.DataAnnotations;
using System.Threading.Channels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Task5.Data;

namespace Task5.Pages;

public class RegisterModel(AppDb db, IPasswordHasher<User> hasher, Channel<ConfirmationMail> mails) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Enter your name."), StringLength(100)]
    public string Name { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Enter your e-mail."), EmailAddress(ErrorMessage = "This doesn't look like an e-mail."), StringLength(254)]
    public string Email { get; set; } = "";

    [BindProperty, DisplayFormat(ConvertEmptyStringToNull = false), MinLength(1, ErrorMessage = "Enter a password.")]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = new User { Name = Name.Trim(), Email = Email.Trim() };
        user.PasswordHash = hasher.HashPassword(user, Password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            ModelState.AddModelError(nameof(Email), "This e-mail is already registered.");
            return Page();
        }

        var link = Url.Page("/Confirm", null, new { token = user.ConfirmationToken }, Request.Scheme)!;
        mails.Writer.TryWrite(new ConfirmationMail(user.Name, user.Email, link));

        TempData.Notify($"You are registered. We are sending a confirmation link to {user.Email}, but you can sign in right now.");
        return RedirectToPage("/Login");
    }
}
