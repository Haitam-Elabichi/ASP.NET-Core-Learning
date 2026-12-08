// =====================================================================
//  DbContext = the BRIDGE between your C# code and the database.
//  You never write SQL yourself: you use this class, and
//  Entity Framework (EF) writes the SQL for you.
// =====================================================================

using Microsoft.EntityFrameworkCore;   // gives us DbContext, DbSet, ModelBuilder
using HRsystem.Models;                 // gives us the Product class

namespace HRsystem.Data;

// ": DbContext" means our class INHERITS from DbContext.
// So it gets all of DbContext's abilities (Add, Remove, SaveChanges, ...).
public class ApplicationDbContext : DbContext
{
    // CONSTRUCTOR: runs when the object is created.
    // "options" contains the settings from Program.cs (SQL Server + connection string).
    // ": base(options)" sends those settings to the parent class (DbContext).
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSet<Product> = the "Products" TABLE.
    // In the controller you use it like this:  _dbcontext.Products
    // Without this line -> error "does not contain a definition for 'Products'".
    public DbSet<Product> Products { get; set; }

    // OnModelCreating = extra settings for the tables (names, rules, ...).
    // "override"  -> we replace the parent's version with our own.
    // "protected" -> must be the SAME access as in DbContext (not public!).
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Run the parent's code first (good habit when overriding).
        base.OnModelCreating(modelBuilder);

        // The Product class will be saved in a table named "Products".
        modelBuilder.Entity<Product>().ToTable("Products");
    }
}
