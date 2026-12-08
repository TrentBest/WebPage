using System;
using System.IO;
using Xunit;

namespace SingularityHub.Tests;

public sealed class PagesPublicationObservatoryTests
{
    [Fact]
    public void LaunchControlExplainsThePublicationEvidenceBoundary()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var page = File.ReadAllText(Path.Combine(root, "TheSingularityWorkshop", "wwwroot", "launch-control", "index.html"));

        Assert.Contains("PAGES PUBLICATION OBSERVATORY", page);
        Assert.Contains("artifactPayloadSha256", page);
        Assert.Contains("deploy=true", page);
        Assert.Contains("NOT ATTESTED HERE", page);
        Assert.Contains("The exact run is the evidence source", page);
        Assert.Contains("window.location.origin", page);
        Assert.Contains("prefers-reduced-motion:reduce", page.Replace(" ", ""));
        Assert.Contains("@media(min-width:1100px)and(min-height:780px)", page.Replace(" ", ""));
    }
}
