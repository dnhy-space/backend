namespace DnhySpace.Files.Dtos;

public class FileUploadResultDto
{
    /// <summary>Blob 名称，形如 2026/10/xxxx.png。</summary>
    public string BlobName { get; set; } = string.Empty;

    /// <summary>可直接用于 Markdown 的访问地址。</summary>
    public string Url { get; set; } = string.Empty;

    public long Size { get; set; }
}
