using System.Globalization;

namespace Password_Manager.Features.Vault;

// Lo que muestra cada fila de la lista de plataformas.
public sealed class PlatformSummary(int id, string name, int count)
{
    public int Id { get; } = id;
    public string Name { get; } = name;
    public int Count { get; } = count;

    public string Initial => StringInfo.GetNextTextElement(Name).ToUpper();

    public string CountText => Count == 1 ? "1 contraseña" : $"{Count} contraseñas";
}
