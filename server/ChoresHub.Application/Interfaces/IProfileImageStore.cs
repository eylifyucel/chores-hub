namespace ChoresHub.Application.Interfaces
{
    public interface IProfileImageStore
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName);
    }

}