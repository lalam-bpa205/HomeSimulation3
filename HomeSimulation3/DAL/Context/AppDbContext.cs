using HomeSimulation3.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation3.DAL.Context
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext>opt):base(opt) 
        { 
        }
        public DbSet<Position> Positions {  get; set; }
        public DbSet<Employee> Employees {  get; set; }
    }
}
