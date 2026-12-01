namespace AutoNova.Structure.Tarifs;

public interface IServiceTarifs
{
    decimal PrixDuJour(string modele);
}

/// <summary>Le sujet réel : le service distant du constructeur, lent et facturé à l'appel.</summary>
public class ServiceTarifsConstructeur : IServiceTarifs
{
    public int NombreAppels { get; private set; }

    public decimal PrixDuJour(string modele)
    {
        NombreAppels++;
        return modele switch
        {
            "Aster E" => 24_900m,
            "Volt" => 31_500m,
            "Lynx" => 18_900m,
            _ => throw new KeyNotFoundException(modele),
        };
    }
}

// Bonus : le proxy cache
#pragma warning disable CS9113 // retirer cette ligne quand le paramètre est utilisé
public class ProxyTarifsEnCache(IServiceTarifs reel, TimeProvider horloge) : IServiceTarifs
#pragma warning restore CS9113
{
    public static readonly TimeSpan Validite = TimeSpan.FromHours(1);

    public decimal PrixDuJour(string modele) => throw new NotImplementedException();
}
