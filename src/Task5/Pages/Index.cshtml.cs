using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Task5.Data;

namespace Task5.Pages;

public class IndexModel(AppDb db) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string Sort { get; set; } = "login";

    [BindProperty(SupportsGet = true)]
    public bool Desc { get; set; } = true;

    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    public List<User> Users { get; private set; } = [];
    public bool HasUnverified { get; private set; }

    private IQueryable<User> Unverified => db.Users.Where(u => !u.EmailConfirmed && !u.IsBlocked);

    public async Task OnGetAsync()
    {
        IQueryable<User> users = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(Q))
        {
            var text = Q.Trim().ToLower();
            users = users.Where(u => u.Name.ToLower().Contains(text) || u.Email.ToLower().Contains(text));
        }

        IOrderedQueryable<User> By<T>(Expression<Func<User, T>> key) => Desc ? users.OrderByDescending(key) : users.OrderBy(key);
        var sorted = Sort switch
        {
            "name" => By(u => u.Name.ToLower()),
            "email" => By(u => u.Email),
            "status" => By(u => u.IsBlocked ? 2 : u.EmailConfirmed ? 0 : 1),
            "registered" => By(u => u.RegisteredAt),
            _ => By(u => u.LastLoginAt ?? DateTime.UnixEpoch)
        };

        Users = await sorted.ThenBy(u => u.Id).ToListAsync();
        HasUnverified = await Unverified.AnyAsync();
    }

    public async Task<IActionResult> OnPostAsync(string command, int[] ids)
    {
        var selected = db.Users.Where(u => ids.Contains(u.Id));
        var (done, count) = command switch
        {
            "block" => ("blocked", await SetBlocked(selected, true)),
            "unblock" => ("unblocked", await SetBlocked(selected, false)),
            "delete" => ("deleted", await selected.ExecuteDeleteAsync()),
            "delete-unverified" => ("deleted", await Unverified.ExecuteDeleteAsync()),
            _ => ("changed", 0)
        };

        if (count > 0)
            TempData.Notify($"Users {done}: {count}.");
        else
            TempData.Notify($"No users were {done}: nobody is selected or they are already {done}.", "alert-warning");

        return RedirectToPage(new { Sort, Desc, Q });
    }

    private static Task<int> SetBlocked(IQueryable<User> users, bool blocked) =>
        users.Where(u => u.IsBlocked != blocked).ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBlocked, blocked));
}
