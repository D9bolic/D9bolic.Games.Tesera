using D9bolic.Generator.Configuration.Sources.Environment;

namespace D9bolic.TableTop.UI.Blazor.Configuration;

public interface ITableTopUiAuthConfig
{
    /// <summary>Authority (issuer) URL of the OpenIddict/OIDC server.</summary>
    [EnvironmentVariable("Identity.Authority")]
    string Authority { get; }

    /// <summary>Client secret for the tabletop.ui OIDC client registration.</summary>
    [EnvironmentVariable("Seed.TableTopUi.Secret")]
    string ClientSecret { get; }
}
