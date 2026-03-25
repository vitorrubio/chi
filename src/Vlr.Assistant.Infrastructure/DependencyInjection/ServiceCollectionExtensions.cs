using Microsoft.Extensions.DependencyInjection;
using Vlr.Assistant.Application.Abstractions;
using Vlr.Assistant.Infrastructure.Filesystem;

namespace Vlr.Assistant.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDirectoryMapGenerator, DirectoryMapGenerator>();
        return services;
    }
}
