using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1
public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        var centimes = Math.Round(montantEuros * 100, 2);
        try 
        {
            var code = payFlux.Debit(moyen, (long)centimes, "EUR");
            switch (code)
            {
                case 0:
                    return new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté");
                case 51:
                    return new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé");
                default:
                    return new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé (code {code})");
            }
        }
        catch (PayFluxException)
        {
            return new ResultatPaiement(StatutPaiement.Indisponible, "Service de paiement indisponible");
        }
    }
}
