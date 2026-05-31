using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using modul7_api_siakad.Data;
using modul7_api_siakad.DTOs;
using modul7_api_siakad.Models;

namespace modul7_api_siakad.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KeuanganController : ControllerBase
    {
        private readonly AppDbContext _db;

        public KeuanganController(AppDbContext db) => _db = db;

        /// <summary>Ambil semua data keuangan mahasiswa</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _db.DataKeuangans
                .Include(k => k.Mahasiswa)
                .Include(k => k.RiwayatPembayaran)
                .ToListAsync();
            return Ok(data);
        }

        /// <summary>Ambil data keuangan berdasarkan NIM</summary>
        [HttpGet("{nim}")]
        public async Task<IActionResult> GetByNim(string nim)
        {
            var mahasiswa = await _db.Mahasiswas.FirstOrDefaultAsync(m => m.Nim == nim);
            if (mahasiswa == null) return NotFound(new { pesan = "Mahasiswa tidak ditemukan" });

            var keuangan = await _db.DataKeuangans
                .Include(k => k.RiwayatPembayaran)
                .FirstOrDefaultAsync(k => k.MahasiswaId == mahasiswa.Id);

            return keuangan == null ? NotFound() : Ok(keuangan);
        }

        /// <summary>Set/update nilai UKT dan status tagihan</summary>
        [HttpPut("{nim}/ukt")]
        public async Task<IActionResult> UpdateUkt(string nim, [FromBody] KeuanganDto dto)
        {
            var mahasiswa = await _db.Mahasiswas.FirstOrDefaultAsync(m => m.Nim == nim);
            if (mahasiswa == null) return NotFound();

            var keuangan = await _db.DataKeuangans.FirstOrDefaultAsync(k => k.MahasiswaId == mahasiswa.Id);
            if (keuangan == null) return NotFound();

            keuangan.NilaiUkt = dto.NilaiUkt;
            keuangan.StatusTagihan = dto.StatusTagihan;
            keuangan.TanggalJatuhTempo = dto.TanggalJatuhTempo;
            await _db.SaveChangesAsync();

            return Ok(keuangan);
        }

        /// <summary>Tambah riwayat pembayaran</summary>
        [HttpPost("{nim}/bayar")]
        public async Task<IActionResult> TambahPembayaran(string nim, [FromBody] PembayaranDto dto)
        {
            var mahasiswa = await _db.Mahasiswas.FirstOrDefaultAsync(m => m.Nim == nim);
            if (mahasiswa == null) return NotFound();

            var keuangan = await _db.DataKeuangans.FirstOrDefaultAsync(k => k.MahasiswaId == mahasiswa.Id);
            if (keuangan == null) return NotFound();

            var riwayat = new RiwayatPembayaran
            {
                DataKeuanganId = keuangan.Id,
                JumlahBayar = dto.JumlahBayar,
                TanggalBayar = DateTime.UtcNow,
                MetodePembayaran = dto.MetodePembayaran,
                Keterangan = dto.Keterangan
            };

            _db.RiwayatPembayarans.Add(riwayat);

            // Update status tagihan jika sudah lunas
            if (dto.JumlahBayar >= keuangan.NilaiUkt)
                keuangan.StatusTagihan = "LUNAS";
            else
                keuangan.StatusTagihan = "CICILAN";

            await _db.SaveChangesAsync();
            return Ok(riwayat);
        }
    }
}
