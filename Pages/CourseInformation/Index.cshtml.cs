using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDev_Coursework.Data;
using WebDev_Coursework.Models;

namespace WebDev_Coursework.Pages.CourseInformation;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Models.Courses> CourseInformation {get; set; } = [];

    public async Task OnGetAsync()
    {
        CourseInformation = await _context.Course_Information.ToListAsync();
    }
}