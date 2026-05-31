using Microsoft.AspNetCore.Mvc;
using modul7_api_siakad.Services;

namespace modul7_api_siakad.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SinkronisasiController : ControllerBase
    {
        private readonly ISinkronisasiService _sinkronisasiService;

        public SinkronisasiController(ISinkronisasiService sinkronisasiService)
        {
            _sinkronisasiService = sinkronisasiService;
        }

        /// <summary>
        /// Sinkronisasi data mahasiswa dari API eksternal ke database lokal
        /// </summary>
        [HttpPost("mahasiswa")]
        public async Task<IActionResult> SinkronisasiMahasiswa()
        {
            var result = await _sinkronisasiService.SinkronisasiMahasiswaAsync();
            return result.Berhasil ? Ok(result) : StatusCode(500, result);
        }
    }
}
