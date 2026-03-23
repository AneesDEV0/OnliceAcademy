namespace Infrastructre.Services.MvcServices.UploadVideosService
{
    public interface IUploadVideosService
    {
        public Task<OperationResult> ProcessOAuthCallback(string code);

        public Task<string> UploadVideoAsync(string title, string description, Stream videoStream);

    }
}