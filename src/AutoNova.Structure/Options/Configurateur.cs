namespace AutoNova.Structure.Options;

// Partie B.4 : appliquer les options choisies sur le site, à partir de leurs codes
public static class Configurateur
{
    public static IVehicule Appliquer(IVehicule vehicule, IEnumerable<string> codes)
    {
        var options = new Dictionary<string, Func<IVehicule, IVehicule>>
        {
            ["GPS"]  = v => new Gps(v),
            ["TOIT"] = v => new ToitOuvrant(v),
            ["ATT"]  = v => new Attelage(v),
            ["GAR5"] = v => new ExtensionGarantie(v),
        };
        foreach (var code in codes)
        {
            try
            {
                vehicule = options[code](vehicule);
            }
            catch (KeyNotFoundException)
            {
                throw new ArgumentException($"Le code {code} n'existe pas");
            }
        }
        return vehicule;
    }
}
