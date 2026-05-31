namespace modul7_api_siakad.DTOs
{
    public class SinkronisasiResponseDto
    {
        public bool Berhasil { get; set; }
        public string Pesan { get; set; } = string.Empty;
        public int TotalDariApi { get; set; }
        public int DataBaru { get; set; }
        public int DataDiperbarui { get; set; }
        public DateTime WaktuSinkronisasi { get; set; } = DateTime.UtcNow;
    }
}
