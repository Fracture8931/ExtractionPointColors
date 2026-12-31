using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace ExtractionColors
{
    [BepInPlugin("muse.extractioncolors", "ExtractionPointColors", "1.0.2")]
    public class Plugin : BaseUnityPlugin
    {
        public static ConfigEntry<string> UsedWall, UsedFloor, InactiveWall, InactiveFloor, ActiveWall, ActiveFloor;
        private static readonly Dictionary<int, Material> Clones = new Dictionary<int, Material>();

        private void Awake()
        {
            UsedWall = Config.Bind("Used (completed)", "WallColor", "#B000FF", "Map wall color for completed extraction points (hex).");
            UsedFloor = Config.Bind("Used (completed)", "FloorColor", "#4D007A", "Map floor color for completed extraction points (hex).");
            InactiveWall = Config.Bind("Inactive (not activated)", "WallColor", "#8E4000", "Map wall color for inactive extraction points (hex). Vanilla value.");
            InactiveFloor = Config.Bind("Inactive (not activated)", "FloorColor", "#542400", "Map floor color for inactive extraction points (hex). Vanilla value.");
            ActiveWall = Config.Bind("Active (also truck)", "WallColor", "#00797D", "Map wall color for the active extraction point. Also colors the truck room. Vanilla value.");
            ActiveFloor = Config.Bind("Active (also truck)", "FloorColor", "#005154", "Map floor color for the active extraction point. Also colors the truck room. Vanilla value.");
            new Harmony("muse.extractioncolors").PatchAll();
            Logger.LogInfo("ExtractionPointColors loaded.");
        }

        public static void Apply(Map map)
        {
            if (map == null) return;
            Tint(map.WallUsed, UsedWall.Value);
            Tint(map.FloorUsed, UsedFloor.Value);
            Tint(map.WallInactive, InactiveWall.Value);
            Tint(map.FloorInactive, InactiveFloor.Value);
            Tint(map.WallTruck, ActiveWall.Value);
            Tint(map.FloorTruck, ActiveFloor.Value);
        }

        private static void Tint(GameObject prefab, string hex)
        {
            if (prefab == null) return;
            if (!ColorUtility.TryParseHtmlString(hex, out var color)) return;
            foreach (var sr in prefab.GetComponentsInChildren<SpriteRenderer>(true))
                sr.color = color;
            foreach (var mr in prefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mat = mr.sharedMaterial;
                if (mat == null) continue;
                int id = prefab.GetInstanceID();
                if (!Clones.TryGetValue(id, out var clone))
                {
                    clone = new Material(mat);
                    Clones[id] = clone;
                    mr.sharedMaterial = clone;
                }
                if (clone.HasProperty("_Color")) clone.color = color;
                if (clone.HasProperty("_BaseColor")) clone.SetColor("_BaseColor", color);
            }
        }
    }

    [HarmonyPatch(typeof(Map), "Awake")]
    public static class MapAwakePatch
    {
        private static void Postfix(Map __instance) { Plugin.Apply(__instance); }
    }

    [HarmonyPatch(typeof(Map), "Start")]
    public static class MapStartPatch
    {
        private static void Postfix(Map __instance) { Plugin.Apply(__instance); }
    }
}
