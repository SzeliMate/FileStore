using FileStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FileStore.Services
{
    public class Store : IStore
    {
        private readonly Models.FilestoreContext _context;

        public Store(Models.FilestoreContext context)
        {
            _context = context;
        }

        public async Task<object> Upload(IFormFile formFile)
        {
            try
            {
                using var ms = new MemoryStream();
                await formFile.CopyToAsync(ms);

                var file = new Models.File
                {
                    Id = Guid.NewGuid(),
                    FileData = ms.ToArray(),
                    FileName = formFile.FileName,
                    ContentType = formFile.ContentType,
                    RegTime = DateTime.Now
                };

                await _context.Files.AddAsync(file);
                await _context.SaveChangesAsync();

                return new { file.Id, file.FileName, file.ContentType, file.RegTime };
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);

                if (file == null)
                {
                    return "Nincs találat";
                }
                return file;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}