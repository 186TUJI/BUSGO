using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace BusGo.Runtime.Editor
{
    public static class BusGoReconstructionCoverageReporter
    {
        private const string LevelDataFolder = "Assets/1_Res/Addr/Level/Data";
        private const string AddrRoot = "Assets/1_Res/Addr";

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Generate Coverage Report")]
#endif
        public static void GenerateCoverageReport()
        {
            var reportPath = ResolveReportPath();
            var levelStats = ScanLevelModes();
            var prefabPaths = AssetDatabase.FindAssets("t:Prefab", new[] { AddrRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => !string.IsNullOrEmpty(p))
                .OrderBy(p => p, StringComparer.Ordinal)
                .ToArray();
            var audioPaths = AssetDatabase.FindAssets("t:AudioClip", new[] { AddrRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => !string.IsNullOrEmpty(p))
                .OrderBy(p => p, StringComparer.Ordinal)
                .ToArray();

            var builder = new StringBuilder();
            builder.AppendLine("# Bus Go Reconstruction Coverage");
            builder.AppendLine();
            builder.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            builder.AppendLine();
            AppendLevelModeSummary(builder, levelStats);
            AppendKnownChainSummary(builder, levelStats);
            AppendCriticalAssetSummary(builder);
            AppendPrefabBindingTriage(builder, prefabPaths);
            AppendAddressableSummary(builder, prefabPaths, audioPaths);

            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            File.WriteAllText(reportPath, builder.ToString(), Encoding.UTF8);
            AssetDatabase.Refresh();
            Debug.Log("Generated Bus Go reconstruction coverage report: " + reportPath);
        }

        private static LevelModeStats ScanLevelModes()
        {
            var stats = new LevelModeStats();
            var root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            var folder = Path.Combine(root, LevelDataFolder.Replace('/', Path.DirectorySeparatorChar));
            if (!Directory.Exists(folder))
            {
                throw new DirectoryNotFoundException("Level data folder was not found: " + folder);
            }

            var files = Directory.GetFiles(folder, "*.asset")
                .Where(path => int.TryParse(Path.GetFileNameWithoutExtension(path), out _))
                .OrderBy(path => int.Parse(Path.GetFileNameWithoutExtension(path)))
                .ToArray();
            for (var i = 0; i < files.Length; i++)
            {
                var yaml = File.ReadAllText(files[i]);
                var level = BusGoLevelYamlParser.Parse(yaml);
                var hasGarage = level.garages.Count > 0;
                var hasConvey = level.conveyors.Count > 0 || level.conveyorBlockGroups.Count > 0;
                var hasBlind = HasBlindVehicles(level);
                var key = BuildModeKey(hasGarage, hasConvey, hasBlind);
                stats.TotalLevels++;
                Add(stats.ModeLevels, key, level.level);
                if (hasGarage)
                {
                    Add(stats.GarageLevels, level.level);
                }
                if (hasConvey)
                {
                    Add(stats.ConveyLevels, level.level);
                }
                if (hasBlind)
                {
                    Add(stats.BlindLevels, level.level);
                }
            }

            return stats;
        }

        private static bool HasBlindVehicles(BusGoLevelData level)
        {
            for (var i = 0; i < level.vehicles.Count; i++)
            {
                if (level.vehicles[i].usage == 1)
                {
                    return true;
                }
            }
            for (var i = 0; i < level.garages.Count; i++)
            {
                for (var j = 0; j < level.garages[i].vehicles.Count; j++)
                {
                    if (level.garages[i].vehicles[j].usage == 1)
                    {
                        return true;
                    }
                }
            }
            for (var i = 0; i < level.conveyors.Count; i++)
            {
                for (var j = 0; j < level.conveyors[i].vehicles.Count; j++)
                {
                    if (level.conveyors[i].vehicles[j].usage == 1)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static string BuildModeKey(bool garage, bool convey, bool blind)
        {
            var parts = new List<string>();
            if (garage)
            {
                parts.Add("Garage");
            }
            if (convey)
            {
                parts.Add("Convey");
            }
            if (blind)
            {
                parts.Add("Blind");
            }
            return parts.Count == 0 ? "Normal" : string.Join("+", parts.ToArray());
        }

        private static void AppendLevelModeSummary(StringBuilder builder, LevelModeStats stats)
        {
            builder.AppendLine("## Level Mode Scan");
            builder.AppendLine();
            builder.AppendLine("- Total LevelData assets: " + stats.TotalLevels);
            builder.AppendLine("- Garage levels: " + stats.GarageLevels.Count + " first=" + FirstOrDash(stats.GarageLevels));
            builder.AppendLine("- Convey levels: " + stats.ConveyLevels.Count + " first=" + FirstOrDash(stats.ConveyLevels));
            builder.AppendLine("- Blind levels: " + stats.BlindLevels.Count + " first=" + FirstOrDash(stats.BlindLevels));
            builder.AppendLine();
            builder.AppendLine("| Mode key | Count | Example levels |");
            builder.AppendLine("| --- | ---: | --- |");
            foreach (var item in stats.ModeLevels.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                builder.AppendLine("| " + item.Key + " | " + item.Value.Count + " | " + FormatLevelList(item.Value, 24) + " |");
            }
            builder.AppendLine();
        }

        private static void AppendKnownChainSummary(StringBuilder builder, LevelModeStats stats)
        {
            builder.AppendLine("## Recovered Chain Status");
            builder.AppendLine();
            builder.AppendLine("| Chain | Source evidence | Current status | Gap to check |");
            builder.AppendLine("| --- | --- | --- | --- |");
            builder.AppendLine("| Normal vehicle board | `LevelData.m_VehicleList`, `VehicleData.m_Type/m_Usage/m_ConstraintList`, `VehicleManager.ProcessVehicleRay` | Recovered into OriginalFlow runtime and representative validators | Continue refining exact blocked-ray geometry against native code |");
            builder.AppendLine("| Garage | `LevelData.m_GarageList`, `GarageData.m_BList/m_CList`, `GarageEntity`, `VehicleManager.ExitFromGarage`, exported `Garage.prefab` `Born/Exit/cheku_gan/openCurve/closeCurve` | Gate counter, open/close curves, Born-forward exit path, and delayed recovered board activation are connected | Exact native coroutine names are obfuscated, but serialized timing and decompiled path construction are bound |");
            builder.AppendLine("| Convey | `LevelData.m_ConveyorBeltList`, `m_ConveyorBeltBlockGroupList`, `ConveyorBeltEntity`, `ConveyorBeltItem/Pallet` prefabs, level 7 first occurrence | Runtime now uses conveyor-owned queue, original serialized belt/pallet speeds, pause/resume counter, pallet wrap release, TMP sprite Sign, and guide popup | Exact native method names remain obfuscated, but the recovered chain follows the decompiled control flow and serialized prefab values |");
            builder.AppendLine("| Blind | `VehicleData.m_Usage = DCEOICEIOHI.Blind`, unused dark entry in `VehicleMatData.m_VehicleMatConfigList`, `SceneAnimData.m_BlindVehicleRefresh*`, `VehicleEntity.ChangeUsage/PlayBlindRefreshAnim/OnBlindRefreshEnd` | Question-mark visual, initial dark blind vehicle material, BlindRefresh effect, and timed reveal to normal usage are connected | Exact effect particle shader output still depends on recovered material fidelity |");
            builder.AppendLine("| Guide UI | `UIGuideGarage`, `UIGuideBlind`, `UIGuideConvey`, `ConfLevel.first*Guide` | Garage/Blind/Convey guide prefabs are bound and opened once per recovered guide type | Exact persisted guide-seen flags are not recovered from local player state |");
            builder.AppendLine("| Purchase UI | `ConfIap.asset`, `OFDHPLKLNNI`, `UIStore`, `UIRemoveAds`, `UIAdPack`, `UICheerPack`, `UIStarterPack`, `UIThreeForOnePack`, exported store prefabs | Store, remove-ads, ad pack, cheer pack, starter pack, and three-for-one pack route through a recovered null purchase SDK and apply parsed coin/prop/remove-ad rewards | Real platform SDK/native payment callbacks are intentionally empty until a replacement SDK is chosen |");
            builder.AppendLine();
            builder.AppendLine("Special-mode levels requiring visual/gameplay QA: " + (stats.TotalLevels - GetModeCount(stats, "Normal")) + ".");
            builder.AppendLine();
        }

        private static void AppendCriticalAssetSummary(StringBuilder builder)
        {
            var assets = new[]
            {
                new CoverageAsset("Scene anchor", "Assets/1_Res/Prefabs/Game/SceneAnchor.prefab", "Bound"),
                new CoverageAsset("Game UI", "Assets/1_Res/Addr/UI/Game/UIGame.prefab", "Bound"),
                new CoverageAsset("Home UI", "Assets/1_Res/Addr/UI/Login/UILogin.prefab", "Bound"),
                new CoverageAsset("Garage", "Assets/1_Res/Addr/Game/Garage/Garage.prefab", "Bound"),
                new CoverageAsset("Conveyor belt", "Assets/1_Res/Addr/Game/ConveyorBelt/ConveyorBelt.prefab", "Bound"),
                new CoverageAsset("Conveyor belt item", "Assets/GameObject/ConveyorBeltItem.prefab", "Bound"),
                new CoverageAsset("Conveyor pallet", "Assets/GameObject/ConveyorBeltPallet.prefab", "Bound"),
                new CoverageAsset("Guide garage", "Assets/1_Res/Addr/UI/Game/UIGuideGarage.prefab", "Bound"),
                new CoverageAsset("Guide blind", "Assets/1_Res/Addr/UI/Game/UIGuideBlind.prefab", "Bound"),
                new CoverageAsset("Guide convey", "Assets/1_Res/Addr/UI/Game/UIGuideConvey.prefab", "Bound"),
                new CoverageAsset("Blind refresh effect", "Assets/1_Res/Addr/Effect/BlindRefresh.prefab", "Bound"),
                new CoverageAsset("Collision effect", "Assets/1_Res/Addr/Effect/Collide.prefab", "Bound"),
                new CoverageAsset("Role boarding effect", "Assets/1_Res/Addr/Effect/RoleBoarding.prefab", "Bound"),
                new CoverageAsset("VIP parking effect", "Assets/1_Res/Addr/Effect/VipParking.prefab", "Bound"),
                new CoverageAsset("Scene sign", "Assets/1_Res/Addr/Scene/Prefab/Sign.prefab", "Bound"),
                new CoverageAsset("Emoji happy", "Assets/1_Res/Addr/Game/Emoji/Happy.prefab", "Bound"),
                new CoverageAsset("Vehicle audio away", "Assets/1_Res/Addr/Audio/Sound/VehicleAway.ogg", "Bound"),
                new CoverageAsset("Store UI", "Assets/1_Res/Addr/UI/Store/UIStore.prefab", "Bound"),
                new CoverageAsset("Remove ads purchase UI", "Assets/1_Res/Addr/UI/Store/UIRemoveAd.prefab", "Bound"),
                new CoverageAsset("Ads pack purchase UI", "Assets/1_Res/Addr/UI/Store/UIAdPack.prefab", "Bound"),
                new CoverageAsset("Cheer pack purchase UI", "Assets/1_Res/Addr/UI/Store/UICheerPack.prefab", "Bound"),
                new CoverageAsset("Starter pack purchase UI", "Assets/1_Res/Addr/UI/Store/UIStarterPack.prefab", "Bound"),
                new CoverageAsset("Three-for-one purchase UI", "Assets/1_Res/Addr/UI/Store/UIThreeForOnePack.prefab", "Bound"),
                new CoverageAsset("Three-for-one claim UI", "Assets/1_Res/Addr/UI/ThreeForOne/UIThreeForOne.prefab", "Bound")
            };

            builder.AppendLine("## Critical Asset Binding");
            builder.AppendLine();
            builder.AppendLine("| Asset | Exists | Status | Path |");
            builder.AppendLine("| --- | --- | --- | --- |");
            for (var i = 0; i < assets.Length; i++)
            {
                var exists = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assets[i].Path) != null;
                builder.AppendLine("| " + assets[i].Name + " | " + (exists ? "yes" : "no") + " | " + assets[i].Status + " | `" + assets[i].Path + "` |");
            }
            builder.AppendLine();
        }

        private static void AppendPrefabBindingTriage(StringBuilder builder, string[] prefabPaths)
        {
            var statuses = BuildKnownPrefabStatuses();
            var grouped = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = 0; i < prefabPaths.Length; i++)
            {
                var status = GetPrefabStatus(statuses, prefabPaths[i]);
                AddStatusCount(grouped, status);
            }

            builder.AppendLine("## Prefab Binding Triage");
            builder.AppendLine();
            builder.AppendLine("This is the fast AssetRipper surface scan for missing integration work. `Bound` means the runtime has a direct serialized field or router path. `Partial` means the prefab is instantiated or referenced but the original behavior chain is not complete. `Exported only` means the asset exists but should not be considered restored yet.");
            builder.AppendLine();
            builder.AppendLine("| Status | Count |");
            builder.AppendLine("| --- | ---: |");
            foreach (var item in grouped.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                builder.AppendLine("| " + item.Key + " | " + item.Value + " |");
            }
            builder.AppendLine();
            builder.AppendLine("| Category | Status | Path |");
            builder.AppendLine("| --- | --- | --- |");
            for (var i = 0; i < prefabPaths.Length; i++)
            {
                var path = prefabPaths[i];
                builder.AppendLine("| " + CategorizePrefabPath(path) + " | " + GetPrefabStatus(statuses, path) + " | `" + path + "` |");
            }
            builder.AppendLine();
        }

        private static void AppendAddressableSummary(StringBuilder builder, string[] prefabPaths, string[] audioPaths)
        {
            builder.AppendLine("## Addressables Surface");
            builder.AppendLine();
            builder.AppendLine("- Prefabs under `Assets/1_Res/Addr`: " + prefabPaths.Length);
            builder.AppendLine("- Audio clips under `Assets/1_Res/Addr`: " + audioPaths.Length);
            builder.AppendLine("- UI/Game prefabs: " + prefabPaths.Count(p => p.StartsWith("Assets/1_Res/Addr/UI/Game/", StringComparison.Ordinal)));
            builder.AppendLine("- Gameplay prefabs: " + prefabPaths.Count(p => p.StartsWith("Assets/1_Res/Addr/Game/", StringComparison.Ordinal)));
            builder.AppendLine("- Effect prefabs: " + prefabPaths.Count(p => p.StartsWith("Assets/1_Res/Addr/Effect/", StringComparison.Ordinal)));
            builder.AppendLine();
            builder.AppendLine("This report is a coverage triage, not proof of exact original behavior. Use it to pick the next chain to reverse, then validate that chain with targeted runtime checks.");
            builder.AppendLine();
        }

        private static Dictionary<string, string> BuildKnownPrefabStatuses()
        {
            var statuses = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Assets/1_Res/Addr/Effect/BoardingExhaust.prefab", "Bound" },
                { "Assets/1_Res/Addr/Effect/Collide.prefab", "Bound" },
                { "Assets/1_Res/Addr/Effect/Exhaust.prefab", "Bound" },
                { "Assets/1_Res/Addr/Effect/BlindRefresh.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/ConveyorBelt/ConveyorBelt.prefab", "Bound" },
                { "Assets/GameObject/ConveyorBeltItem.prefab", "Bound" },
                { "Assets/GameObject/ConveyorBeltPallet.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Garage/Garage.prefab", "Bound" },
                { "Assets/1_Res/Addr/Effect/RoleBoarding.prefab", "Bound" },
                { "Assets/1_Res/Addr/Effect/VipParking.prefab", "Bound" },
                { "Assets/1_Res/Addr/Scene/Prefab/Sign.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Helicopter/Helicopter.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Role/Role.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Seat/Seat.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Vehicle/Bus.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Vehicle/BusCollisionProxy.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Vehicle/Car.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Vehicle/CarCollisionProxy.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Vehicle/MiniBus.prefab", "Bound" },
                { "Assets/1_Res/Addr/Game/Vehicle/MiniBusCollisionProxy.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Collection/UICollection.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/DailyBonus/UIDailyBonus.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/DailyReward/UIDailyReward.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/DailyTask/UIDailyTask.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Festival/Normal/Bg0.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Game/UIGame.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Game/UIWellDone.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Login/UILogin.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Pop/UIFail.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Pop/UIFailAddPark.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Pop/UIFailSortPassenger.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Pop/UIGameProp.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Pop/UIReplay.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/PrizeWheel/UIPrizeWheel.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Root/UIRoot.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Setting/UIExit.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Setting/UIFeedback.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Setting/UILanguage.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Setting/UIPrivacy.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Setting/UISetting.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Setting/UISettingInGame.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Setting/UIUserRight.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Store/UIStore.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Store/UIAdPack.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Store/UICheerPack.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Store/UIRemoveAd.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Store/UIStarterPack.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Store/UIThreeForOnePack.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/ThreeForOne/UIThreeForOne.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Game/UIGuideBlind.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Game/UIGuideConvey.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Game/UIGuideGarage.prefab", "Bound" },
                { "Assets/1_Res/Addr/UI/Game/UIGuideHome.prefab", "Exported only" },
            };

            var emojiPaths = new[]
            {
                "Assets/1_Res/Addr/Game/Emoji/Anger.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Angry.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Cry.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Happy.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Laugh.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Loving.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Proud.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Sad.prefab"
            };
            for (var i = 0; i < emojiPaths.Length; i++)
            {
                statuses[emojiPaths[i]] = "Bound";
            }

            return statuses;
        }

        private static string GetPrefabStatus(Dictionary<string, string> statuses, string path)
        {
            string status;
            return statuses.TryGetValue(path, out status) ? status : "Exported only";
        }

        private static string CategorizePrefabPath(string path)
        {
            if (path.StartsWith("Assets/1_Res/Addr/UI/", StringComparison.Ordinal))
            {
                return "UI";
            }
            if (path.StartsWith("Assets/1_Res/Addr/Game/", StringComparison.Ordinal))
            {
                return "Gameplay";
            }
            if (path.StartsWith("Assets/1_Res/Addr/Effect/", StringComparison.Ordinal))
            {
                return "Effect";
            }
            return "Other";
        }

        private static void AddStatusCount(Dictionary<string, int> grouped, string status)
        {
            int count;
            grouped.TryGetValue(status, out count);
            grouped[status] = count + 1;
        }

        private static string ResolveReportPath()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "docs", "BusGo_reconstruction_coverage_report.md"));
        }

        private static int GetModeCount(LevelModeStats stats, string key)
        {
            List<int> levels;
            return stats.ModeLevels.TryGetValue(key, out levels) ? levels.Count : 0;
        }

        private static string FirstOrDash(List<int> levels)
        {
            return levels.Count == 0 ? "-" : levels[0].ToString();
        }

        private static string FormatLevelList(List<int> levels, int max)
        {
            if (levels.Count <= max)
            {
                return string.Join(", ", levels.Select(v => v.ToString()).ToArray());
            }

            return string.Join(", ", levels.Take(max).Select(v => v.ToString()).ToArray()) + ", ...";
        }

        private static void Add(Dictionary<string, List<int>> dictionary, string key, int level)
        {
            List<int> levels;
            if (!dictionary.TryGetValue(key, out levels))
            {
                levels = new List<int>();
                dictionary[key] = levels;
            }
            levels.Add(level);
        }

        private static void Add(List<int> levels, int level)
        {
            levels.Add(level);
        }

        private sealed class LevelModeStats
        {
            public int TotalLevels;
            public readonly List<int> GarageLevels = new List<int>();
            public readonly List<int> ConveyLevels = new List<int>();
            public readonly List<int> BlindLevels = new List<int>();
            public readonly Dictionary<string, List<int>> ModeLevels = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        }

        private sealed class CoverageAsset
        {
            public readonly string Name;
            public readonly string Path;
            public readonly string Status;

            public CoverageAsset(string name, string path, string status)
            {
                Name = name;
                Path = path;
                Status = status;
            }
        }
    }
}
