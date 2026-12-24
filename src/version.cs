using System.Reflection;

[assembly: AssemblyTitle(AppIdentity.DisplayName)]
[assembly: AssemblyProduct(AppIdentity.DisplayName)]
[assembly: AssemblyVersion("0.10.1.0")]
[assembly: AssemblyFileVersion("0.10.1.0")]
[assembly: AssemblyInformationalVersion("0.10.1")]

static class AppIdentity
{
    public const string DisplayName = "Desktop Dancing Pets";
    public const string Slug = "desktop-dancing-pets";
}
