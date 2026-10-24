namespace DnhySpace.Auth;

/// <summary>
/// 访客令牌（由 Next.js 服务端签发）的固定约定。
/// </summary>
public static class VisitorAuthConstants
{
    /// <summary>认证方案名称，仅用于评论/点赞等访客接口。</summary>
    public const string Scheme = "Visitor";

    public const string Issuer = "dnhy-space-web";
    public const string Audience = "dnhy-space-api";

    /// <summary>GitHub 数字用户 ID（字符串形式）。</summary>
    public const string GithubIdClaim = "github_id";

    /// <summary>GitHub 登录名。</summary>
    public const string GithubLoginClaim = "github_login";

    /// <summary>GitHub 显示名称。</summary>
    public const string DisplayNameClaim = "name";

    /// <summary>GitHub 头像地址。</summary>
    public const string AvatarUrlClaim = "picture";

    /// <summary>角色声明，访客固定为 Visitor。</summary>
    public const string RoleClaim = "role";

    public const string VisitorRole = "Visitor";

    /// <summary>配置节点：签名密钥的绝对最短长度。</summary>
    public const int MinSecretLength = 32;
}
