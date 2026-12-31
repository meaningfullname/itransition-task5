using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Task5.Pages;

[IgnoreAntiforgeryToken]
[ResponseCache(NoStore = true)]
public class ErrorModel : PageModel
{
    public string Text => Request.Query["code"].ToString() switch
    {
        "404" => "There is no such page.",
        "400" => "The request was not processed because the page was out of date. Go back to the list and try again.",
        _ => "Something went wrong on the server. Please try again."
    };
}
