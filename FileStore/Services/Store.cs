using FileStore.Services.Interfaces;

namespace FileStore.Services
{
    public class Store : IStore
    {
        private readonly Models.FilestoreContext _context;
        private readonly MemoryStream _memoryStream;
        public Store(Models.FilestoreContext context)
        {
            _context = context;
            _memoryStream = new MemoryStream();
        }

        public Task<object> Upload(IFormFile formFile)
        {
            throw new NotImplementedException();
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

    public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                await formFile.CopyToAsync(_memoryStream);
                var file = new Models.File
                {
                    Id = Guid.NewGuid(),
                    FileData = _memoryStream.ToArray(),
                    FileName = formFile.FileName,
                    ContentType = formFile.ContentType,
                    RegTime = DateTime.Now
                };
                await _context.Files.AddAsync(file);
                await _context.SaveChangesAsync();
                return "Sikeres Mentés";
            }
            catch (Exception)
            {

                throw;
            }
        }
    } 
}
