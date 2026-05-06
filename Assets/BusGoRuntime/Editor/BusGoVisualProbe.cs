using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BusGo.Runtime.Editor
{
    public static class BusGoVisualProbe
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";
        private const string OutputPath = "E:/project1/project1/logs/BusGo_visual_probe_level1.png";

        public static void CaptureLevelOne()
        {
            EditorSceneManager.OpenScene(MainScenePath);

            var bootstrap = Object.FindObjectOfType<BusGoMainSceneBootstrap>();
            if (bootstrap == null)
            {
                throw new MissingComponentException("BusGoMainSceneBootstrap was not found in Main.unity.");
            }

            bootstrap.Boot();

            var controller = Object.FindObjectOfType<BusGoOriginalFlowController>();
            if (controller == null)
            {
                throw new MissingComponentException("BusGoOriginalFlowController was not created by Main bootstrap.");
            }

            controller.StartGameFromLogin();
            controller.LoadLevel(1);

            var camera = Camera.main ?? Object.FindObjectsOfType<Camera>(true).FirstOrDefault(c => c != null && c.enabled);
            if (camera == null)
            {
                throw new MissingComponentException("No camera was available for the visual probe.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            var previousTarget = camera.targetTexture;
            var previousActive = RenderTexture.active;
            var renderTexture = new RenderTexture(1216, 1024, 24, RenderTextureFormat.ARGB32);
            var texture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = renderTexture;
                camera.Render();
                RenderTexture.active = renderTexture;
                texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
                texture.Apply();
                File.WriteAllBytes(OutputPath, texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                Object.DestroyImmediate(texture);
                renderTexture.Release();
                Object.DestroyImmediate(renderTexture);
            }

            var vehicleRenderers = Object.FindObjectsOfType<BusGoRecoveredVehicleEntity>(true)
                .SelectMany(v => v.GetComponentsInChildren<Renderer>(true))
                .Where(r => r != null && r.gameObject.activeInHierarchy)
                .ToArray();
            var colorBlocks = vehicleRenderers.Count(HasObjectColorPropertyBlock);
            Debug.Log("Visual probe wrote " + OutputPath + ". ActiveVehicleRenderers=" + vehicleRenderers.Length + ", ColorBlocks=" + colorBlocks + ".");
        }

        private static bool HasObjectColorPropertyBlock(Renderer renderer)
        {
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            var color = block.GetColor("_ObjectColor");
            return color.a > 0.01f || color.r > 0.01f || color.g > 0.01f || color.b > 0.01f;
        }
    }
}
