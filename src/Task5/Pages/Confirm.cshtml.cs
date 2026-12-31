using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Task5.Data;

namespace Task5.Pages;

public class ConfirmModel(AppDb db) : PageModel
{
    public async Task<IActionResult> OnGetAsync(string token)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.ConfirmationToken == token);
        if (user is null)
        {
            TempData.Notify("This confirmation link doesn't work. The account may have been deleted.", "alert-error");
        }
        else
        {
            user.EmailConfirmed = true;
            await db.SaveChangesAsync();
            TempData.Notify($"{user.Email} is confirmed.");
        }

        return RedirectToPage("/Index");
    }
}
