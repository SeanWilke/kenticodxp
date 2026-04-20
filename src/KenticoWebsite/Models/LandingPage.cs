using CMS.ContentEngine;

namespace KenticoWebsite.Models;

/// <summary>
/// Represents the Landing page content type.
/// Register additional page types here as you create them in the admin.
/// </summary>
[RegisterContentTypeMapping(CONTENT_TYPE_NAME)]
public partial class LandingPage : IWebPageFieldsSource
{
    public const string CONTENT_TYPE_NAME = "KenticoWebsite.LandingPage";

    public SystemFields SystemFields { get; set; } = null!;
    public WebPageFields WebPageFields { get; set; } = null!;
}
