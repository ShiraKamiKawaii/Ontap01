using Microsoft.EntityFrameworkCore;
using Ontap01.Models;

namespace Ontap01.Data;

public class HangHoaContext(DbContextOptions<HangHoaContext> options) : DbContext(options)
{
    public DbSet<HangHoa> HangHoas => Set<HangHoa>();
    public DbSet<LoaiHang> LoaiHangs => Set<LoaiHang>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HangHoa>()
            .HasOne(hangHoa => hangHoa.LoaiHang)
            .WithMany(loaiHang => loaiHang.HangHoas)
            .HasForeignKey(hangHoa => hangHoa.MaLoai);
    }
}
