using HorseRDR.Entity;
using HorseRDR.Models;
using Microsoft.EntityFrameworkCore;

namespace HorseRDR.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    
    public DbSet<HorseEntity> Horses { get; set; }
}