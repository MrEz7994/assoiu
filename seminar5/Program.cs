using Microsoft.Extensions.DependencyInjection;

namespace Seminar5;

internal static class Program
{
    private static void Main()
    {
        RunPureDi();
        RunContainerDi();
    }

    private static void RunPureDi()
    {
        ILogger logger = new ConsoleLogger();
        IBookStorage storage = new InMemoryBookStorage(logger);
        var service = new BookCatalogService(logger, storage);

        service.AddBook("Евгений Онегин", "Пушкин");
        service.AddBook("Сборник стихотворений", "Пушкин");
        service.RemoveBook("Евгений Онегин");
    }

    private static void RunContainerDi()
    {
        var services = new ServiceCollection();

        services.AddSingleton<ILogger, ConsoleLogger>();
        services.AddSingleton<IBookStorage, InMemoryBookStorage>();
        services.AddTransient<BookCatalogService>();

        using ServiceProvider provider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateOnBuild = true
            });

        BookCatalogService service = provider.GetRequiredService<BookCatalogService>();

        service.AddBook("Евгений Онегин", "Пушкин");
        service.RemoveBook("Евгений Онегин");
    }
}
