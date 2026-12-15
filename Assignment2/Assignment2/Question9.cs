namespace Assignment2;

public interface ICloudStorageProvider
{
    void UploadFile(string path);
    void DownloadFile(string fileId);
    void DeleteFile(string fileId);
}

public class S3Storage : ICloudStorageProvider
{
    private readonly string _bucketName;

    public S3Storage(string bucketName)
    {
        _bucketName = bucketName;
    }

    public void UploadFile(string path)
    {
        Console.WriteLine($"[Amazon S3] Multi-part PUT object '{Path.GetFileName(path)}' into s3://{_bucketName}/ with SSE-KMS encryption.");
    }

    public void DownloadFile(string fileId)
    {
        Console.WriteLine($"[Amazon S3] GET object '{fileId}' from s3://{_bucketName}/ via CloudFront CDN edge.");
    }

    public void DeleteFile(string fileId)
    {
        Console.WriteLine($"[Amazon S3] DELETE object '{fileId}' permanently from bucket '{_bucketName}'.");
    }
}

public class AzureStorage : ICloudStorageProvider
{
    private readonly string _containerName;

    public AzureStorage(string containerName)
    {
        _containerName = containerName;
    }

    public void UploadFile(string path)
    {
        Console.WriteLine($"[Azure Blob] Staging BlockBlob for '{Path.GetFileName(path)}' into container '{_containerName}' (Tier: Hot).");
    }

    public void DownloadFile(string fileId)
    {
        Console.WriteLine($"[Azure Blob] Fetching blob stream for '{fileId}' from container '{_containerName}'.");
    }

    public void DeleteFile(string fileId)
    {
        Console.WriteLine($"[Azure Blob] Marking blob '{fileId}' in '{_containerName}' for soft-delete purge.");
    }
}

public class GoogleCloudStorage : ICloudStorageProvider
{
    private readonly string _bucket;

    public GoogleCloudStorage(string bucket)
    {
        _bucket = bucket;
    }

    public void UploadFile(string path)
    {
        Console.WriteLine($"[Google Cloud Storage] Resumable upload of '{Path.GetFileName(path)}' to gs://{_bucket}/.");
    }

    public void DownloadFile(string fileId)
    {
        Console.WriteLine($"[Google Cloud Storage] Downloading gs://{_bucket}/{fileId} using Google gRPC client.");
    }

    public void DeleteFile(string fileId)
    {
        Console.WriteLine($"[Google Cloud Storage] Deleted gs://{_bucket}/{fileId} with lifecycle retention compliance.");
    }
}

public class MediaUploadService
{
    private ICloudStorageProvider _storageProvider;

    public MediaUploadService(ICloudStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    public void SetStorageProvider(ICloudStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    public void ProcessUpload(string filePath)
    {
        Console.WriteLine($"\n[MediaService] Initiating upload pipeline for asset '{filePath}'...");
        _storageProvider.UploadFile(filePath);
    }

    public void ProcessRetrieval(string fileId)
    {
        Console.WriteLine($"[MediaService] Retrieving asset '{fileId}'...");
        _storageProvider.DownloadFile(fileId);
    }

    public void ProcessRemoval(string fileId)
    {
        Console.WriteLine($"[MediaService] Purging asset '{fileId}'...");
        _storageProvider.DeleteFile(fileId);
    }
}

public static class Question9
{
    public static void Run()
    {
        Console.WriteLine("=== Question 9: Interfaces - Cloud Storage Plug-and-Play ===");

        ICloudStorageProvider s3 = new S3Storage("corp-media-assets-us-east-1");
        ICloudStorageProvider azure = new AzureStorage("video-render-containers");
        ICloudStorageProvider gcs = new GoogleCloudStorage("gcp-deep-archive");

        var mediaService = new MediaUploadService(s3);
        mediaService.ProcessUpload("render_clip_4k.mp4");
        mediaService.ProcessRetrieval("asset-9912");

        Console.WriteLine("\n[Swapping Provider] Switching to Azure Blob without altering MediaUploadService:");
        mediaService.SetStorageProvider(azure);
        mediaService.ProcessUpload("render_clip_4k.mp4");

        Console.WriteLine("\n[Swapping Provider] Switching to Google Cloud Storage:");
        mediaService.SetStorageProvider(gcs);
        mediaService.ProcessRemoval("legacy-raw-stream-102");

        Console.WriteLine();
    }
}
