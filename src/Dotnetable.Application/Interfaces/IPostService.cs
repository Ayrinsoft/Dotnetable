using Dotnetable.Application.DTOs;
using Dotnetable.Domain.Entities;

namespace Dotnetable.Application.Interfaces;

/// <summary>
/// Posts with per-language translations, category and tag assignments. Admin management plus
/// localized read projections for the public site. Scoped per website.
/// </summary>
public interface IPostService
{
    // ── Admin management ────────────────────────────────────────────
    Task<PagedResult<Post>> GetPagedAsync(int? websiteId, PostFilter filter, GridQuery query, CancellationToken ct = default);

    /// <summary>A single post with its translations, categories and tags loaded (for the edit form).</summary>
    Task<Post?> GetByIdAsync(int postId, CancellationToken ct = default);

    Task<Post> CreateAsync(Post post, CancellationToken ct = default);
    Task UpdateAsync(Post post, CancellationToken ct = default);

    /// <summary>
    /// Closes the source edition at <paramref name="appliesFrom"/> and inserts a new post with the
    /// same stable key, starting at that release. Translations, categories, tags, and location are copied.
    /// The new slug can be edited afterwards. The source must already be saved.
    /// </summary>
    Task<Post> CreateEditionAsync(int sourcePostId, string appliesFrom, CancellationToken ct = default);
    Task DeleteAsync(int postId, CancellationToken ct = default);
    Task SetActiveAsync(int postId, bool active, CancellationToken ct = default);

    // ── Translations ────────────────────────────────────────────────
    Task<List<PostTranslation>> GetTranslationsAsync(int postId, CancellationToken ct = default);
    Task SetTranslationsAsync(int postId, IReadOnlyList<PostTranslation> translations, CancellationToken ct = default);

    /// <summary>
    /// Turns the post's map point on or off. <paramref name="location"/> is ignored when
    /// <paramref name="hasLocation"/> is false; the row and its address translations are removed.
    /// A blank translation address removes that language.
    /// </summary>
    Task SetLocationAsync(int postId, bool hasLocation, PostLocationInput? location, IReadOnlyList<PostLocationTranslation> translations, CancellationToken ct = default);

    // ── Category / tag assignment ───────────────────────────────────
    Task<List<int>> GetCategoryIdsAsync(int postId, CancellationToken ct = default);
    Task SetCategoriesAsync(int postId, IReadOnlyList<int> categoryIds, int? primaryCategoryId, CancellationToken ct = default);
    Task<List<int>> GetTagIdsAsync(int postId, CancellationToken ct = default);
    Task SetTagsAsync(int postId, IReadOnlyList<int> tagIds, CancellationToken ct = default);

    /// <summary>Gallery in cover order, with each file loaded. The first file is the post cover.</summary>
    Task<List<PostImage>> GetImagesAsync(int postId, CancellationToken ct = default);

    /// <summary>
    /// Replaces the gallery. The first id is written to <c>FeaturedImageFileID</c>.
    /// An empty list clears the gallery and the cover.
    /// </summary>
    Task SetImagesAsync(int postId, IReadOnlyList<int> fileRecordIds, CancellationToken ct = default);

    // ── Public read ─────────────────────────────────────────────────

    /// <summary>Published posts for a website (paged, newest first), optionally filtered by post type,
    /// category slug or tag slug — all localized to <paramref name="languageCode"/>.</summary>
    Task<PagedResult<PostSummaryDto>> GetPublishedAsync(
        int websiteId, string? postTypeSlug, string? categorySlug, string? tagSlug,
        int pageIndex, int pageSize, string? languageCode = null, string? authorSlug = null,
        string? version = null, CancellationToken ct = default);

    /// <summary>A single published post by slug (base slug or a translated slug). Does not count a view —
    /// callers that rendered the page for a person send <see cref="RecordViewAsync"/> separately, so
    /// crawlers that only fetch the post are left out of the counter.</summary>
    Task<PostDetailDto?> GetBySlugAsync(int websiteId, string slug, string? languageCode = null, CancellationToken ct = default);

    /// <summary>Draft or scheduled post for a signed preview link. Does not require publish status.</summary>
    Task<PostDetailDto?> GetForPreviewAsync(int websiteId, int postId, string? languageCode = null, CancellationToken ct = default);

    /// <summary>Flips due scheduled posts to published and notifies IndexNow. Returns how many changed.</summary>
    Task<int> PublishDueAsync(CancellationToken ct = default);

    /// <summary>
    /// The published edition for <paramref name="stableKey"/> at <paramref name="version"/>.
    /// A blank version uses the website's latest published content release, or the unversioned row.
    /// <paramref name="postTypeSlug"/> is required when more than one post type uses the same key.
    /// The version is ignored when that post type does not support versioning.
    /// </summary>
    Task<PostDetailDto?> GetByStableKeyAsync(
        int websiteId, string stableKey, string? version = null, string? postTypeSlug = null,
        string? languageCode = null, CancellationToken ct = default);

    /// <summary>Adds one to the published post's view count. Returns false when the post is missing or not public.</summary>
    Task<bool> RecordViewAsync(int websiteId, int postId, CancellationToken ct = default);

    /// <summary>Sum of <c>ViewCount</c> across posts. Null website id includes every site (master admin).</summary>
    Task<int> SumViewCountAsync(int? websiteId, CancellationToken ct = default);

    /// <summary>Featured published posts for a website (newest first).</summary>
    Task<List<PostSummaryDto>> GetFeaturedAsync(int websiteId, int take, string? languageCode = null, CancellationToken ct = default);
}
