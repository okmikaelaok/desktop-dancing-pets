using System.Reflection;

[assembly: AssemblyTitle(AppIdentity.DisplayName)]
[assembly: AssemblyProduct(AppIdentity.DisplayName)]
[assembly: AssemblyVersion("0.12.0.0")]
[assembly: AssemblyFileVersion("0.12.0.0")]
[assembly: AssemblyInformationalVersion("0.12.0")]

static class AppIdentity
{
    public const string DisplayName = "Desktop Dancing Pets";
    public const string Slug = "desktop-dancing-pets";
}
