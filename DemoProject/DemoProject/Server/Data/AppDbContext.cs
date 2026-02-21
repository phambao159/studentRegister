using Microsoft.EntityFrameworkCore;
using DemoProject.Share.Models;

namespace DemoProject.Server.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Student> Students { get; set; }
    public DbSet<University> Universities { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Income> Incomes { get; set; }
    public DbSet<UniversityDepartment> UniversityDepartments { get; set; }
}