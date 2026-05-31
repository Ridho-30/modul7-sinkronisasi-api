using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace modul7_api_siakad.Models
{
    public class RiwayatPembayaran
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("DataKeuangan")]
        public int DataKeuanganId { get; set; }
        public DataKeuangan? DataKeuangan { get; set; }

        public decimal JumlahBayar { get; set; }
        public DateTime TanggalBayar { get; set; }
        public string MetodePembayaran { get; set; } = string.Empty; // Transfer, Virtual Account, dll
        public string Keterangan { get; set; } = string.Empty;
    }
}
