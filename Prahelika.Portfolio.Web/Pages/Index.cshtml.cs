using Microsoft.AspNetCore.Mvc.RazorPages;
using Prahelika.Portfolio.Web.Models;

namespace Prahelika.Portfolio.Web.Pages;

public class IndexModel(PortfolioContent portfolio) : PageModel
{
    public PortfolioContent Portfolio { get; } = portfolio;

    public void OnGet()
    {
    }
}