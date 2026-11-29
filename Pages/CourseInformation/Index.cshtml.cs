using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDev_Coursework.Data;
using WebDev_Coursework.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebDev_Coursework.Pages.CourseInformation;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Models.Courses> CourseInformation {get; set; } = [];
    public int ActiveCount {get; set;}

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    public async Task OnGetAsync()
    {
        var query =_context.Course_Information.AsQueryable();

        if(!string.IsNullOrWhiteSpace(SearchTerm))
        {
            var term = SearchTerm.Trim().ToLower();
            query = query.Where(s => s.CourseTitle.ToLower().Contains(term));
        }
        CourseInformation = await query.ToListAsync();
    }
}