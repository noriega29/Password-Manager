namespace Password_Manager.Features.Vault;

// Obtiene el nombre de la plataforma a partir de "Url o sitio".
public static class PlatformName
{
    public static string FromSite(string site)
    {
        string text = site.Trim();

        // Una dirección web no lleva espacios: "Router de casa" se queda igual.
        if (text.Any(char.IsWhiteSpace)) return text;

        // "youtube.com" no trae "https://", así que se agrega para poder analizarlo.
        bool hasScheme = text.Contains("://");
        string address = hasScheme ? text : "https://" + text;

        if (!Uri.TryCreate(address, UriKind.Absolute, out Uri? uri)) return text;

        // Solo interesan las direcciones web.
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return text;

        // Sin punto no es un dominio ("Netflix"). Con "@" y sin "https://" es un correo.
        if (!uri.Host.Contains('.') || (!hasScheme && uri.UserInfo.Length > 0)) return text;

        string host = uri.Host; // Ya viene en minúsculas.

        return host.StartsWith("www.") ? host["www.".Length..] : host;
    }
}
