using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebDev_Coursework.Data;
using WebDev_Coursework.Models;

namespace WebDev_Coursework.Pages.CourseInformation;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

public Models.Courses CourseInfo {get; set; } = null!;

public async Task<IActionResult> OnGetAsync(int id)
{
    var info = await _context.Course_Information.FindAsync(id);

    if (info == null)
    {
        return NotFound();
    }

    CourseInfo = info;
    return Page();
}
}