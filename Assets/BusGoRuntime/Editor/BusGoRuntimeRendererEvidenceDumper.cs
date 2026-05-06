using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BusGo.Runtime.Editor
{
    public static class BusGoRuntimeRendererEvidenceDumper
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";

        public static void DumpRuntimeVehicleRendererEvidence()
        {
            EditorSceneManager.OpenScene(MainScenePath);
            var bootstrap = UnityEngine.Object.FindObjectOfType<BusGoMainSceneBootstrap>();
            if (bootstrap == null)
            {
                throw new MissingComponentException("BusGoMainSceneBootstrap was not found in " + MainScenePath);
            }

            bootstrap.Boot();
            var controller = UnityEngine.Object.FindObjectOfType<BusGoOriginalFlowController>();
            if (controller == null)
            {
                throw new MissingComponentException("BusGoOriginalFlowController was not created by bootstrap.");
            }

            controller.StartGameFromLogin();
            controller.LoadLevel(2);

            var builder = new StringBuilder();
            builder.AppendLine("# Bus Go 运行时车辆 Renderer 证据");
            builder.AppendLine();
            builder.AppendLine("来源：打开 `Assets/Scenes/Main.unity`，通过 `BusGoMainSceneBootstrap.Boot()` 启动还原运行时，加载 Level 2 后读取实际实例 renderer。");
            builder.AppendLine();

            var vehicles = UnityEngine.Object.FindObjectsOfType<BusGoRecoveredVehicleEntity>(true);
            Array.Sort(vehicles, delegate(BusGoRecoveredVehicleEntity left, BusGoRecoveredVehicleEntity right)
            {
                var leftId = left == null || left.Data == null ? int.MaxValue : left.Data.id;
                var rightId = right == null || right.Data == null ? int.MaxValue : right.Data.id;
                return leftId.CompareTo(rightId);
            });

            builder.AppendLine("- 车辆实例数：`" + vehicles.Length + "`");
            builder.AppendLine();
            var vehicleCount = Mathf.Min(vehicles.Length, 16);
            for (var i = 0; i < vehicleCount; i++)
            {
                DumpVehicle(builder, vehicles[i]);
            }

            var outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "docs", "BusGo_runtime_vehicle_renderer_evidence.md"));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, builder.ToString(), Encoding.UTF8);
            Debug.Log("Wrote Bus Go runtime vehicle renderer evidence to " + outputPath);
        }

        private static void DumpVehicle(StringBuilder builder, BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null)
            {
                return;
            }

            var data = vehicle.Data;
            builder.AppendLine("## Vehicle " + (data == null ? "unknown" : data.id.ToString()));
            builder.AppendLine();
            builder.AppendLine("- type/color/usage：`" + (data == null ? "unknown" : data.type + "/" + data.color + "/" + data.usage) + "`");
            builder.AppendLine("- prefab instance：`" + vehicle.name + "`");
            builder.AppendLine("- position/rotation/scale：`" + Format(vehicle.transform.position) + " / " + Format(vehicle.transform.eulerAngles) + " / " + Format(vehicle.transform.lossyScale) + "`");

            var renderers = vehicle.GetComponentsInChildren<Renderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                var path = GetPath(vehicle.transform, renderer.transform);
                var lower = path.ToLowerInvariant();
                if (!lower.Contains("body") && !lower.Contains("top") && !lower.Contains("glass") && !lower.Contains("jiantou") && !lower.Contains("wenhao") && !lower.Contains("man"))
                {
                    continue;
                }

                builder.AppendLine("- `" + path + "` renderer=`" + renderer.GetType().Name + "` active=`" + renderer.gameObject.activeInHierarchy + "`");
                var materials = renderer.sharedMaterials;
                for (var m = 0; m < materials.Length; m++)
                {
                    var material = materials[m];
                    if (material == null)
                    {
                        builder.AppendLine("  - material[" + m + "]：null");
                        continue;
                    }

                    var materialPath = AssetDatabase.GetAssetPath(material);
                    builder.AppendLine("  - material[" + m + "]：name=`" + material.name + "` path=`" + materialPath + "` shader=`" + (material.shader == null ? "null" : material.shader.name) + "` guid=`" + AssetDatabase.AssetPathToGUID(materialPath) + "`");
                    DumpTexture(builder, material, "_MainTex");
                    DumpTexture(builder, material, "_SupTex");
                }
            }
            builder.AppendLine();
        }

        private static void DumpTexture(StringBuilder builder, Material material, string property)
        {
            if (material == null || !material.HasProperty(property))
            {
                return;
            }

            var texture = material.GetTexture(property);
            if (texture == null)
            {
                builder.AppendLine("    - " + property + "：null");
                return;
            }

            var path = AssetDatabase.GetAssetPath(texture);
            builder.AppendLine("    - " + property + "：`" + path + "` guid=`" + AssetDatabase.AssetPathToGUID(path) + "`");
        }

        private static string GetPath(Transform root, Transform target)
        {
            if (root == null || target == null)
            {
                return string.Empty;
            }

            var path = target.name;
            var current = target.parent;
            while (current != null && current != root)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return root.name + "/" + path;
        }

        private static string Format(Vector3 value)
        {
            return value.x.ToString("0.###") + "," + value.y.ToString("0.###") + "," + value.z.ToString("0.###");
        }
    }
}
