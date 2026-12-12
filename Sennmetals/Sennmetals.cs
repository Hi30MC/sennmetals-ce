using Quintessential;
using Quintessential.Logging;
using SennmetalsUtil;

namespace Sennmetals;

internal class Sennmetals : QuintessentialMod {
    public override string ModId => "sennmetals";
    public static Sennmetals Instance { get; }

    public override void Load() {
        Instance.Log.Log(LogLevel.Info, "Sennmetals: Opposing cultural norms!");
    }

    public override void LoadContent() {
        Instance.Log.Log(LogLevel.Info, "Sennmetals: Holding a mirror to the Neumetals...");
        Atoms.LoadAtoms();
        ExportManager.ExportAtoms();
        Instance.Log.Log(LogLevel.Info, "Sennmetals: Neumetals crying at their reflection, transition done!");
    }
    public override void LoadCompatContent() {
        if (QuintessentialLoader.IsModPresent("neuvolics")) {
            ImportManager.ImportNeuvolics();
            Parts.AddPartTypes();
            Parts.EnableTriplex();
            GlyphLUT.GenerateLUTs();
        }
    }
    public override void FinaliseContent() { }

    public override void PostLoad() { }
    public override void Unload() {
        Instance.Log.Log(LogLevel.Info, "Sennmetals: Senneumetals going to bed, o lape pona!");
    }
}
