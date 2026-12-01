namespace AutoNova.Structure.Options;

// Partie B.1 : le décorateur abstrait. Il EST un IVehicule ; à vous de faire qu'il en CONTIENNE un.
public abstract class Option(IVehicule vehicule) : IVehicule
{
    protected IVehicule Vehicule {get;} = vehicule;
    public virtual string Description => Vehicule.Description;
    public virtual decimal PrixHt => Vehicule.PrixHt;
}

// Partie B.2 : les décorateurs concrets
public class Gps(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + GPS";
    public override decimal PrixHt => Vehicule.PrixHt + 450m;
}

public class ToitOuvrant(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + toit ouvrant";
    public override decimal PrixHt => Vehicule.PrixHt + 900m;
}

public class Attelage(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + attelage";
    public override decimal PrixHt => Vehicule.PrixHt + 650m;
}

// Partie B.3
public class ExtensionGarantie(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + garantie 5 ans";
    public override decimal PrixHt => Vehicule.PrixHt * 1.05m;
}
