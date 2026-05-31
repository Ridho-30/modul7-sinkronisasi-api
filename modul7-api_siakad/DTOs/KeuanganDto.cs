namespace modul7_api_siakad.DTOs
{
    public class KeuanganDto
    {
        public decimal NilaiUkt { get; set; }
        public string StatusTagihan { get; set; } = "BELUM_LUNAS";
        public DateTime TanggalJatuhTempo { get; set; }
    }

    public class PembayaranDto
    {
        public decimal JumlahBayar { get; set; }
        public string MetodePembayaran { get; set; } = string.Empty;
        public string Keterangan { get; set; } = string.Empty;
    }
}
