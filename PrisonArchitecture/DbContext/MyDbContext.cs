using Microsoft.EntityFrameworkCore;
using PrisonArchitecture.Forms;
using PrisonArchitecture.Models;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Workers;


namespace PrisonArchitecture.DbContext;

public class MyDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public DbSet<Cell> Cells { get; set; }
    public DbSet<Prison> Prisons { get; set; }
    public DbSet<PersonAbstract> Persons { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    //Tip jak potem z wyrokami działać 
    /*odelBuilder.Entity<Contract>()
    .HasDefaultOrderBy(x => x.CreatedDate.Desc());*/
    
    public MyDbContext()
    {
        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.EnableSensitiveDataLogging()
            .LogTo(Console.WriteLine)
            .UseSqlServer("Server=localhost,1433;Database=PrisonDb;User=sa;Password=Haslo1234*;TrustServerCertificate=True;");
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PersonAbstract>()
            .HasDiscriminator<string>("PersonType")
            .HasValue<PrisonWorker>("PrisonWorker")
            .HasValue<Guard>("Guard")
            .HasValue<ArmedGuard>("ArmedGuard")
            .HasValue<AdministrationWorker>("AdministrationWorker");
        
        modelBuilder.Entity<PrisonWorker>().HasBaseType<PersonAbstract>();
        modelBuilder.Entity<Guard>().HasBaseType<PrisonWorker>();
        modelBuilder.Entity<ArmedGuard>().HasBaseType<PrisonWorker>();
        modelBuilder.Entity<AdministrationWorker>().HasBaseType<PrisonWorker>();

        modelBuilder.Entity<Prison>()
            .HasDiscriminator<string>("PrisonType")
            .HasValue<FederalPrison>("FederalPrison");

        modelBuilder.Entity<Contract>()
            .HasOne(e => e.PrisonWorker)
            .WithOne(c => c.Contract)
            .HasForeignKey<Contract>(f=>f.PrisonWorkerId);

        modelBuilder.Entity<Contract>()
            .HasOne(e => e.Prison)
            .WithMany(c => c.Contracts)
            .HasForeignKey(f => f.PrisonId);
    }
    
    public override int SaveChanges()
    {
        AddAuditInfo();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AddAuditInfo();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AddAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        AddAuditInfo();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
    
    private void AddAuditInfo()
    {
        //var currentUserId = userIdAccessor.GetCurrentUserId(); jeśli to by było api i był system uwierzytelniani
        //można by pomyśleć o tym, żeby rozrózniać userów za pomocą koncówek http, tak to chyba jak starczy czasy
        //zrobie serwis
        var currentUserId = "admin";
        
        var modifiedEntries = ChangeTracker.Entries()
            .Where(x => x.Entity is IAuditableEntity &&
                        (x.State == EntityState.Added || x.State == EntityState.Modified));

        foreach (var entry in modifiedEntries)
        {
            var entity = (IAuditableEntity)entry.Entity;
            var now = DateTime.UtcNow;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedDate = now;
                entity.CreatedBy = currentUserId;
            }
            else
            {
                base.Entry(entity).Property(x => x.CreatedBy).IsModified = false;
                base.Entry(entity).Property(x => x.CreatedDate).IsModified = false;
            }

            entity.UpdatedDate = now;
            entity.UpdatedBy = currentUserId;
        }
    }
    
    
}