using Velopack;

namespace Curtain.App.Services;

/// <summary>
/// Public beta update feed hosted on Cloudflare R2 via HTTPS.
/// No R2 credentials are embedded in the client.
/// </summary>
internal sealed class LocalUpdateService
{
    // The release feed and .nupkg files live together under /beta/.
    // Keep the existing Velopack channel "win" for the beta test releases.
    internal const string BetaFeedUrl = "https://curtain-updates.cheneylab.cn/beta";

    // This build adds features the original project does not ship, and the feed above belongs to that project.
    // It never checks or downloads in the background, so an upstream release cannot replace it unless the
    // user asks for one with Check for updates.
    internal static bool AutomaticUpdates => false;

    internal UpdateManager CreateManager() => new(BetaFeedUrl);

    internal string InstalledVersion
    {
        get
        {
            var manager = CreateManager();
            if (manager.CurrentVersion is not null) return manager.CurrentVersion.ToString();
            string? assemblyVersion = typeof(LocalUpdateService).Assembly
                .GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
                .OfType<System.Reflection.AssemblyInformationalVersionAttribute>()
                .FirstOrDefault()?.InformationalVersion;
            return assemblyVersion?.Split('+')[0] ?? "开发版";
        }
    }
}
