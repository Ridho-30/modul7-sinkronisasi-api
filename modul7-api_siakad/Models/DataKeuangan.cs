using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace modul7_api_siakad.Models
{
    public class DataKeuangan
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Mahasiswa")]
        public int MahasiswaId { get; set; }
        public Mahasiswa? Mahasiswa { get; set; }

        public decimal NilaiUkt { get; set; }
        public string StatusTagihan { get; set; } = "BELUM_LUNAS"; // LUNAS / BELUM_LUNAS / CICILAN
        public DateTime TanggalJatuhTempo { get; set; }

        public ICollection<RiwayatPembayaran> RiwayatPembayaran { get; set; } = new List<RiwayatPembayaran>();
    }
}
