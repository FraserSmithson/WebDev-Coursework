using Microsoft.EntityFrameworkCore;
using WebDev_Coursework.Models;

namespace WebDev_Coursework.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) { }
        
    public DbSet<course_list> Courses {get; set; } = null!;
}