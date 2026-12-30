using Modding;
using System.IO;
using System.Linq;
using System.Reflection;
using ItemChanger;
using ItemChanger.Tags;
using RandomizerMod.Logging;
using RandomizerMod.RandomizerData;
using RandomizerMod.RC;

namespace TheRealTransitionRando {
    internal static class RandoInterop {
        public static void Hook() {
            RandoMenuPage.Hook();
            RequestModifier.Hook();
            LogicAdder.Hook();

            RandoController.OnExportCompleted += AddModules;
            SettingsLog.AfterLogSettings += LogRandoSettings;

            if(ModHooks.GetMod("ItemSyncMod") is Mod)
                TransitionItem.SetupReflection();
            
            DefineLocations();
            DefineItems();

            if(ModHooks.GetMod("RandoSettingsManager") is Mod)
                RSMInterop.Hook();

            if(ModHooks.GetMod("RandoMapCoreMod") is Mod)
                MapCoreInterop.Hook();

            if(ModHooks.GetMod("ConnectionSettingsRando") is Mod)
                CSRInterop.Hook();
        }

        public static void DefineLocations() {
            static void DefineLoc(AbstractLocation loc, string scene, float x, float y) {
                InteropTag tag = AddTag(loc);
                tag.Properties["WorldMapLocation"] = (scene, x, y);
                Finder.DefineCustomLocation(loc);
            }
            
            Assembly assembly = Assembly.GetExecutingAssembly();
            string tranCoords = assembly.GetManifestResourceNames().Single(str => str.EndsWith("transitionData.json"));
            using Stream tranStream = assembly.GetManifestResourceStream(tranCoords);

            foreach(TransitionData data in new ParseJson(tranStream).parseFile<TransitionData>())
                data.translate();

            foreach(TransitionData data in TransitionCoords.locationData.Values.Concat(TransitionCoords.fakeLocationData.Values)) {
                string name = $"Transition-{data.myScene}[{data.objectName}]";
                TransitionLocation tLoc = new() { name = name, sceneName = data.myScene };
                DefineLoc(tLoc, data.myScene, data.x, data.y);
            }
        }

        public static void DefineItems() {
            foreach(TransitionData data in TransitionCoords.itemData.Values.Concat(TransitionCoords.fakeItemData.Values)) {
                TransitionItem item = new($"Transition-{data.targetScene}[{data.entryPoint}]");
                Finder.DefineCustomItem(item);
            }
        }

        public static InteropTag AddTag(TaggableObject obj) {
            InteropTag tag = obj.GetOrAddTag<InteropTag>();
            tag.Message = "RandoSupplementalMetadata";
            tag.Properties["ModSource"] = TheRealTransitionRando.instance.GetName();
            tag.Properties["PoolGroup"] = "Transitions";
            return tag;
        }

        private static void AddModules(RandoController controller) {
            if(!TheRealTransitionRando.Settings.Enabled)
                return;
            ItemChangerMod.Modules.GetOrAdd<ItemChanger.Modules.RemoveInfectedBlockades>();
            ItemChangerMod.Modules.GetOrAdd<ItemChanger.Modules.ReversePathOfPainSaw>();
            ItemChangerMod.Modules.GetOrAdd<TrtrModule>();
        }

        private static void LogRandoSettings(LogArguments args, TextWriter w) {
            w.WriteLine("Logging TheRealTransitionRando settings:");
            w.WriteLine(JsonUtil.Serialize(TheRealTransitionRando.Settings));
        }
    }
}
