using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace SimpleTaskBoard.src.SimpleTaskBoard.Api.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobService(string connectionString, string containerName)
        {
            //if (string.IsNullOrEmpty(connectionString))
            //    throw new ArgumentNullException(nameof(connectionString));

            //if (string.IsNullOrEmpty(containerName))
            //    throw new ArgumentNullException(nameof(containerName));

            //var blobServiceClient = new BlobServiceClient(connectionString);
            //_containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            //_containerClient.CreateIfNotExists(PublicAccessType.Blob);
        }

        //public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
        //{
        //    if (fileStream == null || fileStream.Length == 0)
        //        throw new ArgumentException("File stream cannot be empty.");

        //    var blobClient = _containerClient.GetBlobClient(fileName);

        //    var blobHttpHeaders = new BlobHttpHeaders
        //    {
        //        ContentType = contentType
        //    };

        //    await blobClient.UploadAsync(fileStream, blobHttpHeaders);
        //    return blobClient.Uri.ToString();
        //}

        //public async Task DeleteAsync(string fileName)
        //{
        //    //var blobClient = _containerClient.GetBlobClient(fileName);
        //    //await blobClient.DeleteIfExistsAsync();
        //}
    }
}