using System.ComponentModel.DataAnnotations;

namespace modul7_api_siakad.Models
{
    public class Mahasiswa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nim { get; set; } = string.Empty;

        public string Nama { get; set; } = string.Empty;
        public string ProgramStudi { get; set; } = string.Empty;
        public string MataKuliah { get; set; } = string.Empty; 
        public string StatusAkademik { get; set; } = string.Empty;

        public DateTime TerakhirDisinkron { get; set; } = DateTime.UtcNow;

        // Navigasi ke data keuangan
        public DataKeuangan? DataKeuangan { get; set; }
    }
}
