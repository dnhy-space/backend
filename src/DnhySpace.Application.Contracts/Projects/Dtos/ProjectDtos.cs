using System;
using System.ComponentModel.DataAnnotations;

namespace DnhySpace.Projects.Dtos;

public class ProjectDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreationTime { get; set; }
}

public class CreateUpdateProjectInput
{
    [Required]
    [MaxLength(ProjectConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Url]
    [MaxLength(ProjectConsts.MaxUrlLength)]
    public string Url { get; set; } = string.Empty;

    [Url]
    [MaxLength(ProjectConsts.MaxAvatarUrlLength)]
    public string? AvatarUrl { get; set; }

    public int SortOrder { get; set; }
}
