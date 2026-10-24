using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using DnhySpace.BlobContainers;
using DnhySpace.Files.Dtos;
using DnhySpace.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.BlobStoring;

namespace DnhySpace.Controllers;

[Route("api/app/file")]
public class FileController : AbpControllerBase
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly Dictionary<string, string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".png"] = "image/png",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".webp"] = "image/webp",
        [".gif"] = "image/gif"
    };

    private readonly IBlobContainer<PostImageContainer> _container;

    public FileController(IBlobContainer<PostImageContainer> container)
    {
        _container = container;
    }

    [HttpPost]
    [Authorize(DnhySpacePermissions.Owner)]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<FileUploadResultDto> UploadAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.FileTypeNotAllowed);
        }

        var extension = Path.GetExtension(file.FileName);
        if (extension.IsNullOrWhiteSpace() || !AllowedTypes.ContainsKey(extension))
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.FileTypeNotAllowed);
        }

        if (file.Length > MaxFileSize)
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.FileTooLarge);
        }

        var blobName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

        await using var stream = file.OpenReadStream();
        await _container.SaveAsync(blobName, stream, overrideExisting: false);

        return new FileUploadResultDto
        {
            BlobName = blobName,
            Url = $"/api/app/file/{blobName}",
            Size = file.Length
        };
    }

    [HttpGet("{blobName}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAsync(string blobName)
    {
        if (blobName.IsNullOrWhiteSpace() || !await _container.ExistsAsync(blobName))
        {
            return NotFound();
        }

        var bytes = await _container.GetAllBytesAsync(blobName);
        var contentType = AllowedTypes.GetValueOrDefault(
            Path.GetExtension(blobName),
            "application/octet-stream");

        Response.Headers.CacheControl = "public,max-age=31536000,immutable";
        return File(bytes, contentType);
    }
}
