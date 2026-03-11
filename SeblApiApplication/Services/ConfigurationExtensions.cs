namespace cPointWebService.Services
{
    public static class ConfigurationExtensions
    {
        public static IConfigurationBuilder applicationConfiguration(this IConfigurationBuilder builder)
        {
            return builder.Add(new CustomConfigurationSource());
        }
    }
}
