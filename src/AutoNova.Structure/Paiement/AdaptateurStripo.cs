using Stripo.Api;

namespace AutoNova.Structure.Paiement;

// Partie A.2
public class AdaptateurStripo(StripoGateway stripo) : IServicePaiement
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        ChargeResponse Response = stripo.CreateCharge(new ChargeRequest((double)montantEuros, moyen, "TP2"));
        return Response.Status == "succeeded" ? new ResultatPaiement(StatutPaiement.Accepte, $"Paiement accepté") : new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé ({Response.FailureCode})");
    }
}
