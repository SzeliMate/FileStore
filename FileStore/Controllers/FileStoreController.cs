using FileStore.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FileStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileStoreController : ControllerBase
    {
        private readonly IStore _store;

        public FileStoreController(IStore store)
        {
            _store = store;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            if (formFile is null || formFile.Length == 0)
            {
                return StatusCode(400, new { message = "Nincs kiválasztva fájl, vagy a fájl üres." });
            }

            var result = await _store.Upload(formFile);
            if (result is null)
            {
                return StatusCode(400, new { message = "Hiba történt a fájl feltöltése során." });
            }

            return Ok(result);
        }

        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(Guid id)
        {
            var download = await _store.DownloadAsync(id);
            if (download is null)
            {
                return StatusCode(404, new { message = download});
            }
            return File(download.FileData!, download.ContentType!, download.FileName!);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var files = await _store.ListAsync();
            return Ok(files);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var info = await _store.GetInfoAsync(id);

            return info is null
                ? NotFound(new { message = "A keresett fájl nem található." })
                : Ok(info);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, IFormFile formFile)
        {
            if (formFile is null || formFile.Length == 0)
            {
                return BadRequest(new { message = "Nincs kiválasztva fájl, vagy a fájl üres." });
            }

            var result = await _store.UpdateAsync(id, formFile);

            return result is null
                ? NotFound(new { message = "A keresett fájl nem található." })
                : Ok(result);
        }
        [HttpPatch("{id:guid}/rename")]
        public async Task<IActionResult> Rename(Guid id, [FromBody] RenameRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.FileName))
            {
                return BadRequest(new { message = "A fájlnév megadása kötelező." });
            }

            var safeName = Path.GetFileName(request.FileName.Trim());

            var result = await _store.RenameAsync(id, safeName);

            return result is null
                ? NotFound(new { message = "A keresett fájl nem található." })
                : Ok(result);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _store.DeleteAsync(id);

            return deleted
                ? NoContent()
                : NotFound(new { message = "A keresett fájl nem található." });
        }
    }
}
