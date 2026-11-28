using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebDev_Coursework.Models;

namespace WebDev_Coursework.Pages;

public class StaffModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    public StaffModel(IWebHostEnvironment _environment)
    {
       this._environment = _environment;
    }

    public List<StaffDirectory> StaffInformation {get; set;} = [];

    public async Task OnGetAsync()
    {
        var filePath = Path.Combine(_environment.ContentRootPath, "Data", "StaffDirectory.json");

        if (System.IO.File.Exists(filePath))
        {
            var jsonString = await System.IO.File.ReadAllTextAsync(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            StaffInformation = JsonSerializer.Deserialize<List<StaffDirectory>>(jsonString, options) ?? [];
        }
    }
}