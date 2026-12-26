namespace Password_Manager.Features.Vault;

// Obtiene el nombre de la plataforma a partir de "Url o sitio".
public static class PlatformName
{
    public static string FromSite(string site)
    {
        Uri? uri = ToWebAddress(site);
        if (uri is null) return site.Trim();

        string host = uri.Host; // Ya viene en minúsculas.

        return host.StartsWith("www.") ? host["www.".Length..] : host;
    }

    // Devuelve la dirección web, o null si el texto no lo es.
    public static Uri? ToWebAddress(string site)
    {
        string text = site.Trim();

        if (text.Any(char.IsWhiteSpace)) return null;

        bool hasScheme = text.Contains("://");
        string address = hasScheme ? text : "https://" + text;

        if (!Uri.TryCreate(address, UriKind.Absolute, out Uri? uri)) return null;
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return null;
        if (!uri.Host.Contains('.') || (!hasScheme && uri.UserInfo.Length > 0)) return null;

        return uri;
    }
}
