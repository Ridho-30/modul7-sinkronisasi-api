using modul7_api_siakad.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace modul7_api_siakad.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Mahasiswa> Mahasiswas { get; set; }
        public DbSet<DataKeuangan> DataKeuangans { get; set; }
        public DbSet<RiwayatPembayaran> RiwayatPembayarans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // One-to-One: Mahasiswa ↔ DataKeuangan
            modelBuilder.Entity<Mahasiswa>()
                .HasOne(m => m.DataKeuangan)
                .WithOne(k => k.Mahasiswa)
                .HasForeignKey<DataKeuangan>(k => k.MahasiswaId);

            // One-to-Many: DataKeuangan → RiwayatPembayaran
            modelBuilder.Entity<DataKeuangan>()
                .HasMany(k => k.RiwayatPembayaran)
                .WithOne(r => r.DataKeuangan)
                .HasForeignKey(r => r.DataKeuanganId);
        }
    }
}
