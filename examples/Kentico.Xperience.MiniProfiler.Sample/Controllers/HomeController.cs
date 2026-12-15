using CMS.ContentEngine;
using CMS.DataEngine;
using CMS.Membership;

using Kentico.Xperience.MiniProfiler.Sample.Models;

using Microsoft.AspNetCore.Mvc;

namespace Kentico.Xperience.MiniProfiler.Sample.Controllers;

/// <summary>
/// Runs a few Xperience queries, so MiniProfiler has SQL timings to show.
/// </summary>
public sealed class HomeController(
    IInfoProvider<UserInfo> userInfoProvider,
    IInfoProvider<ContentLanguageInfo> contentLanguageInfoProvider,
    IInfoProvider<ChannelInfo> channelInfoProvider) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var users = await userInfoProvider.Get()
            .Columns(nameof(UserInfo.UserName))
            .OrderBy(nameof(UserInfo.UserName))
            .GetEnumerableTypedResultAsync(cancellationToken: cancellationToken);

        var languages = await contentLanguageInfoProvider.Get()
            .Columns(nameof(ContentLanguageInfo.ContentLanguageName))
            .OrderBy(nameof(ContentLanguageInfo.ContentLanguageName))
            .GetEnumerableTypedResultAsync(cancellationToken: cancellationToken);

        var channels = await channelInfoProvider.Get()
            .Columns(nameof(ChannelInfo.ChannelName))
            .OrderBy(nameof(ChannelInfo.ChannelName))
            .GetEnumerableTypedResultAsync(cancellationToken: cancellationToken);

        return View(new HomeViewModel(
            [.. users.Select(user => user.UserName)],
            [.. languages.Select(language => language.ContentLanguageName)],
            [.. channels.Select(channel => channel.ChannelName)]));
    }
}
