using System.Text.Json.Serialization;

namespace modul7_api_siakad.DTOs
{
    public class MahasiswaApiResponseDto
    {
        public bool Success { get; set; }
        public List<MahasiswaItemDto> Data { get; set; } = new();
    }

    public class MahasiswaItemDto
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;  

        public string Nama { get; set; } = string.Empty;
        public string ProgramStudi { get; set; } = string.Empty;
        public List<string> MataKuliah { get; set; } = new();
        public string StatusAkademik { get; set; } = string.Empty;
    }
}
