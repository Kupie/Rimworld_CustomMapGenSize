using HarmonyLib;
using Verse;

namespace CustomMapGenSize {
    [StaticConstructorOnStartup]
    public static class Entry {
        private static readonly Harmony Harmony;
        static Entry() {
            Entry.Harmony = new Harmony("net.Kupokraft.CustomMapGenSize");
            Entry.Harmony.PatchAll();
        }
    }
}
