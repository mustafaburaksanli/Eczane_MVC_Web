using System.Data.Entity;
using Eczane.Models;

namespace Eczane.Context
{
    public class EczaneContext : DbContext
    {
        public EczaneContext() : base("EczaneDB")
        {
            this.Configuration.LazyLoadingEnabled = false;
        }

        public DbSet<Hasta> Hastalar { get; set; }
        public DbSet<Ilac> Ilaclar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Recete> Receteler { get; set; }
        public DbSet<ReceteDetay> ReceteDetaylari { get; set; }
        public DbSet<Rol> Roller { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kullanici>()
                .HasRequired(k => k.Rol)
                .WithMany(r => r.Kullanicilar)
                .HasForeignKey(k => k.RolID)
                .WillCascadeOnDelete(false); // Silme çakışmasını engelliyoruz.

            base.OnModelCreating(modelBuilder);
        }
    }
}
