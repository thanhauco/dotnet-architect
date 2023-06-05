using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Catalog.API.Model;
using Nexus.Common.Domain;

namespace Catalog.API.Infrastructure;

public class CatalogContext : DbContext, IUnitOfWork
{
    public const string DEFAULT_SCHEMA = "catalog";
    public DbSet<CatalogItem> CatalogItems { get; set; }
    public DbSet<CatalogBrand> CatalogBrands { get; set; }
    public DbSet<CatalogType> CatalogTypes { get; set; }

    public CatalogContext(DbContextOptions<CatalogContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatalogBrand>(ConfigureCatalogBrand);
        modelBuilder.Entity<CatalogType>(ConfigureCatalogType);
        modelBuilder.Entity<CatalogItem>(ConfigureCatalogItem);
    }

    private void ConfigureCatalogBrand(EntityTypeBuilder<CatalogBrand> builder)
    {
        builder.ToTable("CatalogBrand", DEFAULT_SCHEMA);
        builder.HasKey(ci => ci.Id);
        builder.Property(ci => ci.Id).UseHiLo("catalog_brand_hilo");
        builder.Property(cb => cb.Brand).IsRequired().HasMaxLength(100);
    }

    private void ConfigureCatalogType(EntityTypeBuilder<CatalogType> builder)
    {
        builder.ToTable("CatalogType", DEFAULT_SCHEMA);
        builder.HasKey(ci => ci.Id);
        builder.Property(ci => ci.Id).UseHiLo("catalog_type_hilo");
        builder.Property(cb => cb.Type).IsRequired().HasMaxLength(100);
    }

    private void ConfigureCatalogItem(EntityTypeBuilder<CatalogItem> builder)
    {
        builder.ToTable("Catalog", DEFAULT_SCHEMA);
        builder.Property(ci => ci.Id).UseHiLo("catalog_hilo");
        builder.Property(ci => ci.Name).IsRequired(true).HasMaxLength(50);
        builder.Property(ci => ci.Price).IsRequired(true);
        builder.Property(ci => ci.PictureFileName).IsRequired(false);
        builder.Ignore(ci => ci.PictureUri);
        builder.HasOne(ci => ci.CatalogBrand).WithMany().HasForeignKey(ci => ci.CatalogBrandId);
        builder.HasOne(ci => ci.CatalogType).WithMany().HasForeignKey(ci => ci.CatalogTypeId);
    }

    public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default(CancellationToken))
    {
        var result = await base.SaveChangesAsync(cancellationToken);
        return true;
    }
}
