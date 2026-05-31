using modul7_api_siakad.DTOs;
using System.Text.Json;

namespace modul7_api_siakad.Services
{
    public interface IMahasiswaApiService
    {
        Task<List<MahasiswaItemDto>> GetAllMahasiswaAsync();
    }

    public class MahasiswaApiService : IMahasiswaApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MahasiswaApiService> _logger;

        public MahasiswaApiService(HttpClient httpClient, ILogger<MahasiswaApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<List<MahasiswaItemDto>> GetAllMahasiswaAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/mahasiswa");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<MahasiswaApiResponseDto>(json, options);

                return result?.Data ?? new List<MahasiswaItemDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mengambil data dari API Mahasiswa");
                throw;
            }
        }
    }
}
