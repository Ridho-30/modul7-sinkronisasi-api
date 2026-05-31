using modul7_api_siakad.Data;
using modul7_api_siakad.DTOs;
using modul7_api_siakad.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace modul7_api_siakad.Services
{
    public interface ISinkronisasiService
    {
        Task<SinkronisasiResponseDto> SinkronisasiMahasiswaAsync();
    }

    public class SinkronisasiService : ISinkronisasiService
    {
        private readonly IMahasiswaApiService _mahasiswaApiService;
        private readonly AppDbContext _dbContext;
        private readonly ILogger<SinkronisasiService> _logger;

        public SinkronisasiService(
            IMahasiswaApiService mahasiswaApiService,
            AppDbContext dbContext,
            ILogger<SinkronisasiService> logger)
        {
            _mahasiswaApiService = mahasiswaApiService;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<SinkronisasiResponseDto> SinkronisasiMahasiswaAsync()
        {
            var response = new SinkronisasiResponseDto();

            // 1. Ambil data dari API Mahasiswa secara dinamis
            var dataDariApi = await _mahasiswaApiService.GetAllMahasiswaAsync();
            response.TotalDariApi = dataDariApi.Count;

            foreach (var item in dataDariApi)
            {
                // 2. Cek apakah mahasiswa sudah ada di DB (berdasarkan NIM)
                var existing = await _dbContext.Mahasiswas
                    .FirstOrDefaultAsync(m => m.Nim == item.Id); 

                if (existing == null)
                {
                    // 3a. Jika belum ada → INSERT baru
                    var mahasiswaBaru = new Mahasiswa
                    {
                        Nim = item.Id,
                        Nama = item.Nama,
                        ProgramStudi = item.ProgramStudi,
                        MataKuliah = JsonSerializer.Serialize(item.MataKuliah),
                        StatusAkademik = item.StatusAkademik,
                        TerakhirDisinkron = DateTime.UtcNow
                    };
                    _dbContext.Mahasiswas.Add(mahasiswaBaru);
                    response.DataBaru++;

                    // 3b. Otomatis buat data keuangan default
                    await _dbContext.SaveChangesAsync(); // Simpan dulu agar dapat Id
                    var keuanganDefault = new DataKeuangan
                    {
                        MahasiswaId = mahasiswaBaru.Id,
                        NilaiUkt = 0,
                        StatusTagihan = "BELUM_DISET",
                        TanggalJatuhTempo = DateTime.UtcNow.AddMonths(1)
                    };
                    _dbContext.DataKeuangans.Add(keuanganDefault);
                }
                else
                {
                    // 4. Jika sudah ada → UPDATE data mahasiswa
                    existing.Nama = item.Nama;
                    existing.ProgramStudi = item.ProgramStudi;
                    existing.MataKuliah = JsonSerializer.Serialize(item.MataKuliah);
                    existing.StatusAkademik = item.StatusAkademik;
                    existing.TerakhirDisinkron = DateTime.UtcNow;
                    response.DataDiperbarui++;
                }
            }

            await _dbContext.SaveChangesAsync();
            response.Berhasil = true;
            response.Pesan = $"Sinkronisasi selesai. Baru: {response.DataBaru}, Diperbarui: {response.DataDiperbarui}";
            _logger.LogInformation(response.Pesan);

            return response;
        }
    }
}
