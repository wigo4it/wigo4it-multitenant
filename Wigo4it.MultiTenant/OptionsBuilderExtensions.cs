using Finbuckle.MultiTenant.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Wigo4it.MultiTenant;

public static class OptionsBuilderExtensions
{
    /// <summary>
    /// Bindt <typeparamref name="TOptions"/> aan de configuratie van de actieve <see cref="Wigo4itTenantInfo"/>.
    /// </summary>
    /// <typeparam name="TOptions">Het type van de opties dat moet worden geconfigureerd.</typeparam>
    /// <param name="optionsBuilder">De opties builder waaraan de services moeten worden toegevoegd.</param>
    /// <param name="configSectionPath">Het pad naar de configuratiesectie, of een lege tekenreeks voor de volledige tenantconfiguratie.</param>
    /// <param name="configureBinder">Optioneel. Wordt gebruikt om de <see cref="BinderOptions"/> in te stellen.</param>
    /// <returns>De <see cref="OptionsBuilder{TOptions}"/> zodat aanvullende aanroepen kunnen worden geketend.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="optionsBuilder"/> of <paramref name="configSectionPath"/> is <see langword="null"/>.
    /// </exception>
    public static OptionsBuilder<TOptions> BindConfigurationPerTenant<TOptions>(
        this OptionsBuilder<TOptions> optionsBuilder,
        string configSectionPath,
        Action<BinderOptions>? configureBinder = null
    )
        where TOptions : class
    {
        return optionsBuilder.BindConfigurationPerTenant<TOptions, Wigo4itTenantInfo>(configSectionPath, configureBinder);
    }

    /// <summary>
    /// Bindt <typeparamref name="TOptions"/> aan de configuratie van de actieve tenant.
    /// </summary>
    /// <typeparam name="TOptions">Het type van de opties dat moet worden geconfigureerd.</typeparam>
    /// <typeparam name="TTenantInfo">Het tenant-infotype dat bij de registratie van multitenancy is gebruikt.</typeparam>
    /// <param name="optionsBuilder">De opties builder waaraan de services moeten worden toegevoegd.</param>
    /// <param name="configSectionPath">Het pad naar de configuratiesectie, of een lege tekenreeks voor de volledige tenantconfiguratie.</param>
    /// <param name="configureBinder">Optioneel. Wordt gebruikt om de <see cref="BinderOptions"/> in te stellen.</param>
    /// <returns>De <see cref="OptionsBuilder{TOptions}"/> zodat aanvullende aanroepen kunnen worden geketend.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="optionsBuilder"/> of <paramref name="configSectionPath"/> is <see langword="null"/>.
    /// </exception>
    public static OptionsBuilder<TOptions> BindConfigurationPerTenant<TOptions, TTenantInfo>(
        this OptionsBuilder<TOptions> optionsBuilder,
        string configSectionPath,
        Action<BinderOptions>? configureBinder = null
    )
        where TOptions : class
        where TTenantInfo : Wigo4itTenantInfo
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);
        ArgumentNullException.ThrowIfNull(configSectionPath);

        optionsBuilder.ConfigurePerTenant<TOptions, TTenantInfo>(
            (opts, info) =>
            {
                IConfiguration section = string.Equals("", configSectionPath, StringComparison.OrdinalIgnoreCase)
                    ? info.Configuration
                    : info.Configuration.GetSection(configSectionPath);
                section.Bind(opts, configureBinder);
            }
        );

        optionsBuilder.Services.AddSingleton<IOptionsChangeTokenSource<TOptions>, ConfigurationChangeTokenSource<TOptions>>(sp =>
        {
            return new ConfigurationChangeTokenSource<TOptions>(optionsBuilder.Name, sp.GetRequiredService<IConfiguration>());
        });

        return optionsBuilder;
    }
}
