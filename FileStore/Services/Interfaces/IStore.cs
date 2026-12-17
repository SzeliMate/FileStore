namespace FileStore.Services.Interfaces
{
    public interface IStore
    {
        Task<object> Upload(IFormFile formFile);
        Task<object> DownloadAsync(Guid id);
    }
}
