namespace ReasonCodeExceptions.Http;

public static class ServiceProviderExtensions
{
    public static T ResolveWith<T>(this IServiceProvider serviceProvider, params object[] args) where T : class =>
        ActivatorUtilities.CreateInstance<T>(serviceProvider, args);
}