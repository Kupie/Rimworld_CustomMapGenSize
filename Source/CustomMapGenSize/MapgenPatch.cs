using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.Noise;
using static HarmonyLib.Code;
using static UnityEngine.Scripting.GarbageCollector;

namespace CustomMapGenSize {

    [HarmonyPatch(typeof(MapGenerator))]
    [HarmonyPatch(nameof(MapGenerator.GenerateMap))]
    public static class GenerateMapSizePatch
    {
        //static void Postfix(ref bool __result)
        static void Prefix(ref IntVec3 mapSize, ref MapParent parent, ref MapGeneratorDef mapGenerator)
        {
            int setSizeX = LoadedModManager.GetMod<CustomMapGenSize>().GetSettings<Settings>().forcedSizeXInt;
            int setSizeY = LoadedModManager.GetMod<CustomMapGenSize>().GetSettings<Settings>().forcedSizeYInt;

            if (LoadedModManager.GetMod<CustomMapGenSize>().GetSettings<Settings>().forceMinSizeEnabledBool)
            {

                mapSize.x = Math.Max(mapSize.x, setSizeX);
                mapSize.z = Math.Max(mapSize.z, setSizeY);
            }
            else if (LoadedModManager.GetMod<CustomMapGenSize>().GetSettings<Settings>().forceSetSizeEnabledBool) 
            {
                mapSize.x = setSizeX;
                mapSize.z = setSizeY;
            }


            // Old code I used to track down map generation stuff

        //    Log.Message("KUPIE GenerateMap Patch Running");
        //    // Values when going to empty space tile
        //    Log.Message(Find.World.info.initialMapSize);       
        //    Log.Message(parent.def);                           //Space
        //    Log.Message(parent.def.defName);                   //Space
        //    Log.Message(parent.def.fileName);                  //WorldObjects.xml
        //    Log.Message(parent.def.modContentPack);            //Ludeon.RimWorld.Odyssey
        //    Log.Message(parent.ID);                            //266
        //    Log.Message(mapGenerator.fileName);                //SpaceMapGenerator.xml
        //    Log.Message(mapGenerator.modContentPack);          //Ludeon.RimWorld.Odyssey
        //    Log.Message(mapGenerator.defName);                 //Space
        //    Log.Message(mapGenerator.description);             //Null
        //    Log.Message(parent.def.defName);                   //Space
        //    Log.Message(parent.def.label);                     //space
        //    Log.Message(mapSize.x);                            //100
        //    Log.Message(mapSize.y);                            //1
        //    Log.Message(mapSize.z);                            //100
        //    Log.Message("KUPIE GenerateMap Patch DONE");
        //    //Log.Message(parent);
        //    //Log.Message(mapGenerator);
        }
    }


    // Old code I used to track down map generation stuff
    //      [HarmonyPatch(typeof(GravshipUtility))]
    //      [HarmonyPatch(nameof(GravshipUtility.ArriveNewMap))]
    //      public static class GenerateMapSizePatch2
    //      {
    //          //static void Postfix(ref bool __result)
    //          static void Postfix(Gravship gravship)
    //          {
    //              return;
    //              PlanetTile destinationTile = gravship.destinationTile;
    //              MapParent mapParent = Find.WorldObjects.MapParentAt(destinationTile);
    //              //if (mapSize.x < 0 || mapSize.y < 0 || mapSize.z < 0) return;
    //              //mapSize= Find.World.info.initialMapSize;
    //              //mapSize.x = 300f;
    //              //mapSize.z = 300f;
    //              //mapSize.y = 1;
    //      
    //      
    //              Log.Message(mapParent.def.defName);
    //              Log.Message(mapParent.def.label);
    //              Log.Message(mapParent.def.overrideMapSize.Value);
    //              Log.Message(mapParent.def.canResizeToGravship);
    //              //Log.Message(mapSize.y);
    //              //Log.Message(mapSize.z);
    //              //Log.Message(parent);
    //              //Log.Message(mapGenerator);
    //          }
    //      

    // Old transpiler code because I thought just setting the min size here would be better, it wasn't

    //          //[HarmonyPatch(typeof(GravshipUtility), nameof(GravshipUtility.ArriveNewMap))]
    //          public static class GravshipUtility_ArriveNewMap_Patch
    //          {
    //              static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    //              {
    //      
    //                  var codes = new List<CodeInstruction>(instructions);
    //                  int foundCount = 0;
    //                  for (var i = 0; i < codes.Count; i++)
    //                  {
    //      
    //                      if (//codes[i + 0].opcode == OpCodes.Ldfld &&
    //                          //codes[i + 1].opcode == OpCodes.Brfalse_S &&
    //                          //codes[i + 2].opcode == OpCodes.Ldloca_S &&
    //                          //codes[i + 3].opcode == OpCodes.Ldloc_0 &&
    //                          //codes[i + 4].opcode == OpCodes.Ldfld &&
    //                          //codes[i + 5].opcode == OpCodes.Callvirt &&
    //                          //codes[i + 6].opcode == OpCodes.Ldfld &&
    //                          //codes[i + 7].opcode == OpCodes.Conv_R4 &&
    //                          codes[i + 8].opcode == OpCodes.Ldc_R4  &&    (float)codes[i + 8].operand == 100f && // Finding where it sets minimum X size to 100
    //                          codes[i + 9].opcode == OpCodes.Div &&
    //                          codes[i + 10].opcode == OpCodes.Call &&
    //                          codes[i + 11].opcode == OpCodes.Ldc_R4 &&    (float)codes[i + 11].operand == 100f && // Finding where it sets minimum Z size to 100
    //                          codes[i + 12].opcode == OpCodes.Mul// &&
    //                          //codes[i + 13].opcode == OpCodes.Call &&
    //                          //codes[i + 14].opcode == OpCodes.Stfld &&
    //                          //codes[i + 15].opcode == OpCodes.Ldloca_S &&
    //                          //codes[i + 16].opcode == OpCodes.Ldloc_0
    //                          )
    //      
    //                      {
    //                          foundCount++;
    //                          Log.Message("GravshipUtility.ArriveNewMap transpile spot " + foundCount + " found!");
    //                          Log.Message("Index is: " + i+8);
    //                          //codes.InsertRange(i + 9, instructionsToInsert);
    //                          //codes.InsertRange(i + 12, instructionsToInsert);
    //                          // codes[i + 8].opcode == OpCodes.Ldc_R4
    //                          // codes[i + 11].opcode == OpCodes.Ldc_R4
    //                          //try
    //                          //{
    //                          codes[i + 8] = new CodeInstruction(OpCodes.Ldc_R4, 250f);
    //                          codes[i + 11] = new CodeInstruction(OpCodes.Ldc_R4, 250f);
    //                          //}
    //                          //catch (Exception e)
    //                          //{
    //                          //    Log.Message("Failed to patch in new CodeInstructions");
    //                          //}
    //                          if (foundCount == 2)
    //                          {
    //                              break;
    //                          }
    //      
    //      
    //                      }
    //      
    //                  }
    //      
    //                  return codes.AsEnumerable();
    //              }
    //          }


        //{
        //    IntVec3 size = Find.World.info.initialMapSize;
        //    if (mapParent.def.overrideMapSize.HasValue)
        //    {
        //        size = mapParent.def.overrideMapSize.Value;
        //    }
        //    else if (mapParent.def.canResizeToGravship)
        //    {
        //        size.x = Mathf.RoundToInt(Mathf.Ceil((float)gravship.Bounds.maxX / 100f) * 100f);
        //        size.z = Mathf.RoundToInt(Mathf.Ceil((float)gravship.Bounds.maxZ / 100f) * 100f);
        //        size.y = 1;
        //    }
        //}
    //}
}
