namespace DnhySpace.Posts;

/// <summary>
/// 内容类型：随想 / 手记 / 文稿。
/// </summary>
public enum PostType
{
    /// <summary>随想（短内容）。</summary>
    Thought = 1,

    /// <summary>手记（长内容，可归入专栏）。</summary>
    Note = 2,

    /// <summary>文稿（长文章，可归入分类）。</summary>
    Manuscript = 3
}
