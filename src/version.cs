using System.Reflection;

[assembly: AssemblyTitle(AppIdentity.DisplayName)]
[assembly: AssemblyProduct(AppIdentity.DisplayName)]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]

static class AppIdentity
{
    public const string DisplayName = "Desktop Dancing Pets";
    public const string Slug = "desktop-dancing-pets";
}
