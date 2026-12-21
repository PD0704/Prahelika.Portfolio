using Microsoft.AspNetCore.Mvc.RazorPages;
using Prahelika.Portfolio.Web.Models;

namespace Prahelika.Portfolio.Web.Pages;

public class IndexModel(PortfolioContent content) : PageModel
{
    public PortfolioContent Content { get; } = content;

    public void OnGet()
    {
    }
}