using System.Reflection;

namespace De.Amaic.Shared.Types
{
    public record AppInfo
    {
        public static AppInfo GetAppInfo<T>()
        {
            var assembly = Assembly.GetAssembly(typeof(T))!;

            var name = assembly.GetName().Name ?? string.Empty;
            var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty;
            var assemblyVersion = assembly.GetName().Version?.ToString() ?? string.Empty;
            var fileVersion = assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version ?? string.Empty;
            var company = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? string.Empty;
            var copyright = assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;
            var product = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? string.Empty;
            var title = assembly.GetCustomAttribute<AssemblyTitleAttribute>()?.Title ?? string.Empty;

            return new AppInfo
            {
                Name = name,
                Version = version,
                AssemblyVersion = assemblyVersion,
                FileVersion = fileVersion,
                Company = company,
                Copyright = copyright,
                Product = product,
                Title = title
            };
        }

        public string Name { get; init; } = string.Empty;
        public string Version { get; init; } = string.Empty;
        public string AssemblyVersion { get; init; } = string.Empty;
        public string FileVersion { get; init; } = string.Empty;
        public string Company { get; init; } = string.Empty;
        public string Copyright { get; init; } = string.Empty;
        public string Product { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
    }
}