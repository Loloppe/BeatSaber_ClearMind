using CameraUtils.Core;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ClearMind.HarmonyPatches
{
    internal class Patches
    {
        [HarmonyPatch(typeof(ObstacleController), nameof(ObstacleController.Init))]
        static class HideObstacle
        {
            // Obstacles are pooled and reused, so remember each outline's original layer to restore it.
            internal static readonly Dictionary<GameObject, int> originalLayers = new Dictionary<GameObject, int>();

            static void Postfix(ObstacleController __instance, ObstacleData obstacleData)
            {
                var core = __instance._obstacleMaterialSetter?._obstacleCoreRenderer;
                var glow = __instance._obstacleMaterialSetter?._obstacleFakeGlowRenderer;
                var frame = __instance._stretchableObstacle?._obstacleFrame?.gameObject;
                if (core == null) return;

                // Reset to default first, in case this obstacle was previously hidden.
                core.forceRenderingOff = false;
                if (glow != null) glow.forceRenderingOff = false;
                RestoreLayer(frame);
                RestoreLayer(glow?.gameObject);

                if (!Config.Instance.Enabled) return;

                // Decorative walls are fully outside the four lanes, so they can never be hit.
                var decorative = (obstacleData.lineIndex > 3 && obstacleData.width >= 0) || (obstacleData.lineIndex < 0 && obstacleData.width + obstacleData.lineIndex <= 0);

                if (Config.Instance.WallFill == WallFill.HiddenOnAll || (decorative && Config.Instance.WallFill == WallFill.HiddenOnDecorative))
                {
                    core.forceRenderingOff = true;
                }

                if (decorative)
                {
                    switch (Config.Instance.DecorativeOutline)
                    {
                        case DecorativeOutline.HiddenEverywhere:
                            SetLayer(frame, VisibilityLayer.Event);
                            if (glow != null) glow.forceRenderingOff = true;
                            break;
                        case DecorativeOutline.HiddenInHeadset:
                            SetLayer(frame, VisibilityLayer.DesktopOnly);
                            SetLayer(glow?.gameObject, VisibilityLayer.DesktopOnly);
                            break;
                    }
                }
            }

            static void SetLayer(GameObject obj, VisibilityLayer layer)
            {
                if (obj == null) return;
                if (!originalLayers.ContainsKey(obj)) originalLayers[obj] = obj.layer;
                VisibilityUtils.SetLayerRecursively(obj, layer);
            }

            static void RestoreLayer(GameObject obj)
            {
                if (obj != null && originalLayers.TryGetValue(obj, out var layer))
                {
                    SetLayerRecursively(obj.transform, layer);
                }
            }

            static void SetLayerRecursively(Transform transform, int layer)
            {
                transform.gameObject.layer = layer;
                foreach (Transform child in transform) SetLayerRecursively(child, layer);
            }
        }

        [HarmonyPatch(typeof(GameplayCoreInstaller), nameof(GameplayCoreInstaller.InstallBindings))]
        static class DisableExtensions
        {
            static void Postfix(ref GameplayCoreInstaller __instance)
            {
                HideObstacle.originalLayers.Clear();

                var setupData = __instance._sceneSetupData;
                if (setupData?.beatmapLevel == null) return;

                var hasRequirement = SongCore.Collections.GetCustomLevelSongDifficultyData(setupData.beatmapKey)?
                .additionalDifficultyData?
                ._requirements?.Any(x => x == "Noodle Extensions" || x == "Mapping Extensions" || x == "Vivify") == true;
                Config.Instance.Enabled = !hasRequirement;
            }
        }
    }
}
