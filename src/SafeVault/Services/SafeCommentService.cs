using SafeVault.Security;

namespace SafeVault.Services;

public sealed class SafeCommentService
{
    private readonly List<string> _comments = new();

    public void AddComment(string? comment)
    {
        var safeComment = InputValidator.SanitizeForStorage(comment);
        if (string.IsNullOrWhiteSpace(safeComment))
        {
            throw new ArgumentException("Comment cannot be empty.", nameof(comment));
        }

        _comments.Add(safeComment);
    }

    public IReadOnlyList<string> RenderCommentsAsHtml()
    {
        return _comments
            .Select(comment => $"<p>{InputValidator.EncodeForHtml(comment)}</p>")
            .ToList();
    }
}
