using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public sealed class TestSecurityFixes
{
    [Test]
    public void CommentRendering_EncodesXssPayload()
    {
        var service = new SafeCommentService();
        service.AddComment("<img src=x onerror=alert('xss')>");

        var renderedComment = service.RenderCommentsAsHtml().Single();

        Assert.That(renderedComment, Does.Not.Contain("<img"));
        Assert.That(renderedComment, Does.Not.Contain("<script"));
        Assert.That(renderedComment, Does.Contain("&lt;img"));
    }

    [Test]
    public void EmptyComment_IsRejected()
    {
        var service = new SafeCommentService();

        Assert.Throws<ArgumentException>(() => service.AddComment("   "));
    }
}
