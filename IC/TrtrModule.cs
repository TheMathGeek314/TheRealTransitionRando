using System.Collections.Generic;
using MonoMod.Utils;
using ItemChanger;
using ItemChanger.Modules;

namespace TheRealTransitionRando {
    public class TrtrModule: Module {
        internal static Dictionary<string, TransitionData> temploc = new();
        internal static Dictionary<string, TransitionData> tempitem = new();
        public Dictionary<string, TransitionData> finalLocationData = new();
        public Dictionary<string, TransitionData> finalItemData = new();

        public static TrtrModule instance => ItemChangerMod.Modules.GetOrAdd<TrtrModule>();

        public override void Initialize() {
            if(finalLocationData.Count == 0)
                finalLocationData.AddRange(temploc);
            if(finalItemData.Count == 0)
                finalItemData.AddRange(tempitem);
        }
        public override void Unload() { }
    }
}
