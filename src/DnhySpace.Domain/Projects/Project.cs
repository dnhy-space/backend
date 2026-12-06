using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace DnhySpace.Projects;

/// <summary>
/// 个人项目，展示在站点项目集里，点击跳转到 GitHub 地址。
/// </summary>
public class Project : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Url { get; private set; } = string.Empty;

    /// <summary>卡片预览图片，未设置时前台使用项目名首字母。</summary>
    public string? AvatarUrl { get; private set; }

    public int SortOrder { get; private set; }

    protected Project()
    {
    }

    public Project(
        Guid id,
        string name,
        string url,
        string? avatarUrl = null,
        int sortOrder = 0) : base(id)
    {
        SetName(name);
        SetUrl(url);
        SetAvatarUrl(avatarUrl);
        SetSortOrder(sortOrder);
    }

    public Project SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            ProjectConsts.MaxNameLength).Trim();
        return this;
    }

    public Project SetUrl(string url)
    {
        var value = Check.NotNullOrWhiteSpace(
            url,
            nameof(url),
            ProjectConsts.MaxUrlLength).Trim();

        ProjectUrlValidator.Validate(value);
        Url = value;
        return this;
    }

    public Project SetAvatarUrl(string? avatarUrl)
    {
        var value = avatarUrl?.Trim();

        if (value.IsNullOrWhiteSpace())
        {
            AvatarUrl = null;
            return this;
        }

        Check.Length(value!, nameof(avatarUrl), ProjectConsts.MaxAvatarUrlLength);
        ProjectUrlValidator.Validate(value!);

        AvatarUrl = value;
        return this;
    }

    public Project SetSortOrder(int sortOrder)
    {
        SortOrder = sortOrder;
        return this;
    }
}
