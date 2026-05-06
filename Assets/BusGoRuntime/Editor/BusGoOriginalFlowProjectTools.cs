using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BusGo.Runtime.Editor
{
    public static class BusGoOriginalFlowProjectTools
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";
        private const string Scene0Path = "Assets/1_Res/Addr/Scene/Scene0.unity";
        private const string LevelDataFolderPath = "Assets/1_Res/Addr/Level/Data";

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Open OriginalFlow Main Scene")]
#endif
        public static void OpenOriginalFlowMainScene()
        {
            EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Install OriginalFlow Main Scene")]
        [MenuItem("Bus Go/Install Clean Playable Project")]
#endif
        public static void InstallOriginalFlowMainScene()
        {
            var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            RemoveSceneObjectsByName("BusGoMainSceneBootstrap");
            RemoveSceneObjectsByName("BusGoReconstructedRuntime");
            RemoveSceneObjectsByName("BusGo Reconstruction Camera");
            RemoveSceneObjectsByName("Recovered Chain Status");

            var bootstrapObject = new GameObject("BusGoMainSceneBootstrap");
            var bootstrap = bootstrapObject.AddComponent<BusGoMainSceneBootstrap>();

            var runtimeRoot = new GameObject("BusGoReconstructedRuntime");

            var camera = FindOriginalMainCamera();
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                camera = cameraObject.AddComponent<Camera>();
            }
            ConfigureOriginalMainCamera(camera);

            var statusObject = new GameObject("Recovered Chain Status");
            statusObject.transform.SetParent(runtimeRoot.transform, false);
            statusObject.transform.position = new Vector3(0f, 0.2f, 7.2f);
            statusObject.transform.rotation = Quaternion.Euler(70f, 0f, 0f);
            var status = statusObject.AddComponent<TextMesh>();
            status.anchor = TextAnchor.MiddleCenter;
            status.alignment = TextAlignment.Center;
            status.fontSize = 64;
            status.characterSize = 0.22f;
            status.color = Color.white;
            statusObject.SetActive(false);

            var serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("levelNumber").intValue = 1;
            serialized.FindProperty("autoStart").boolValue = true;
            serialized.FindProperty("hideOriginalLoadingCanvas").boolValue = true;
            serialized.FindProperty("levelDataFolder").stringValue = LevelDataFolderPath;
            serialized.FindProperty("originalLoadingRoot").objectReferenceValue = GameObject.Find("Loading");
            serialized.FindProperty("sceneCamera").objectReferenceValue = camera;
            serialized.FindProperty("runtimeRoot").objectReferenceValue = runtimeRoot.transform;
            serialized.FindProperty("statusText").objectReferenceValue = status;
            serialized.FindProperty("sceneAnchorPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Prefabs/Game/SceneAnchor.prefab");
            serialized.FindProperty("carPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Vehicle/Car.prefab");
            serialized.FindProperty("miniBusPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Vehicle/MiniBus.prefab");
            serialized.FindProperty("busPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Vehicle/Bus.prefab");
            serialized.FindProperty("carCollisionProxyPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Vehicle/CarCollisionProxy.prefab");
            serialized.FindProperty("miniBusCollisionProxyPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Vehicle/MiniBusCollisionProxy.prefab");
            serialized.FindProperty("busCollisionProxyPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Vehicle/BusCollisionProxy.prefab");
            serialized.FindProperty("rolePrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Role/Role.prefab");
            AssignEmojiPrefabs(serialized.FindProperty("emojiPrefabs"));
            serialized.FindProperty("seatPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/Game/Seat/Seat.prefab");
            serialized.FindProperty("uiRootPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/UI/Root/UIRoot.prefab");
            serialized.FindProperty("uiHomeBgPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Festival/Normal/Bg0.prefab");
            serialized.FindProperty("garagePrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Game/Garage/Garage.prefab");
            serialized.FindProperty("conveyorBeltPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Game/ConveyorBelt/ConveyorBelt.prefab");
            serialized.FindProperty("conveyorBeltItemPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/GameObject/ConveyorBeltItem.prefab");
            serialized.FindProperty("conveyorBeltPalletPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/GameObject/ConveyorBeltPallet.prefab");
            serialized.FindProperty("helicopterPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Game/Helicopter/Helicopter.prefab");
            serialized.FindProperty("signPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Scene/Prefab/Sign.prefab");
            serialized.FindProperty("exhaustEffectPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Effect/Exhaust.prefab");
            serialized.FindProperty("boardingExhaustEffectPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Effect/BoardingExhaust.prefab");
            serialized.FindProperty("roleBoardingEffectPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Effect/RoleBoarding.prefab");
            serialized.FindProperty("vipParkingEffectPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Effect/VipParking.prefab");
            serialized.FindProperty("collideEffectPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Effect/Collide.prefab");
            serialized.FindProperty("blindRefreshEffectPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/Effect/BlindRefresh.prefab");
            serialized.FindProperty("uiGamePrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/UI/Game/UIGame.prefab");
            serialized.FindProperty("uiLoginPrefab").objectReferenceValue = LoadRequired<GameObject>("Assets/1_Res/Addr/UI/Login/UILogin.prefab");
            serialized.FindProperty("uiWellDonePrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Game/UIWellDone.prefab");
            serialized.FindProperty("uiFailPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Pop/UIFail.prefab");
            serialized.FindProperty("uiFailAddParkPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Pop/UIFailAddPark.prefab");
            serialized.FindProperty("uiFailSortPassengerPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Pop/UIFailSortPassenger.prefab");
            serialized.FindProperty("uiSettingPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Setting/UISetting.prefab");
            serialized.FindProperty("uiSettingInGamePrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Setting/UISettingInGame.prefab");
            serialized.FindProperty("uiLanguagePrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Setting/UILanguage.prefab");
            serialized.FindProperty("uiPrivacyPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Setting/UIPrivacy.prefab");
            serialized.FindProperty("uiUserRightPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Setting/UIUserRight.prefab");
            serialized.FindProperty("uiFeedbackPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Setting/UIFeedback.prefab");
            serialized.FindProperty("uiExitPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Setting/UIExit.prefab");
            serialized.FindProperty("uiReplayPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Pop/UIReplay.prefab");
            serialized.FindProperty("uiGamePropPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Pop/UIGameProp.prefab");
            serialized.FindProperty("uiStorePrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Store/UIStore.prefab");
            serialized.FindProperty("uiRemoveAdPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Store/UIRemoveAd.prefab");
            serialized.FindProperty("uiAdPackPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Store/UIAdPack.prefab");
            serialized.FindProperty("uiCheerPackPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Store/UICheerPack.prefab");
            serialized.FindProperty("uiStarterPackPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Store/UIStarterPack.prefab");
            serialized.FindProperty("uiThreeForOnePackPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Store/UIThreeForOnePack.prefab");
            serialized.FindProperty("uiThreeForOnePrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/ThreeForOne/UIThreeForOne.prefab");
            serialized.FindProperty("uiDailyBonusPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/DailyBonus/UIDailyBonus.prefab");
            serialized.FindProperty("uiDailyRewardPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/DailyReward/UIDailyReward.prefab");
            serialized.FindProperty("uiDailyTaskPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/DailyTask/UIDailyTask.prefab");
            serialized.FindProperty("uiPrizeWheelPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/PrizeWheel/UIPrizeWheel.prefab");
            serialized.FindProperty("uiCollectionPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Collection/UICollection.prefab");
            serialized.FindProperty("uiGuideGaragePrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Game/UIGuideGarage.prefab");
            serialized.FindProperty("uiGuideBlindPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Game/UIGuideBlind.prefab");
            serialized.FindProperty("uiGuideConveyPrefab").objectReferenceValue = LoadOptional<GameObject>("Assets/1_Res/Addr/UI/Game/UIGuideConvey.prefab");
            serialized.FindProperty("musicClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Music/Default.ogg");
            serialized.FindProperty("touchClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/Touch.ogg");
            serialized.FindProperty("changeCarClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/ChangeCar.ogg");
            serialized.FindProperty("vehicleMoveClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/VehicleMove.ogg");
            serialized.FindProperty("carEnterClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/CarEnter.ogg");
            serialized.FindProperty("getInTheCarClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/GetInTheCar.ogg");
            serialized.FindProperty("vehicleFullClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/VehicleFull.ogg");
            serialized.FindProperty("vehicleAwayClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/VehicleAway.ogg");
            serialized.FindProperty("crashClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/Crash.ogg");
            serialized.FindProperty("failedClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/Failed.ogg");
            serialized.FindProperty("winClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/Win.ogg");
            serialized.FindProperty("changeManClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/ChangeMan.ogg");
            serialized.FindProperty("helicopterClip").objectReferenceValue = LoadOptional<AudioClip>("Assets/1_Res/Addr/Audio/Sound/Helicopter1.ogg");
            serialized.ApplyModifiedPropertiesWithoutUndo();

            SanitizeLoadedScene(scene);
            EnsurePlayableBuildScenes();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.Refresh();
            Debug.Log("Installed OriginalFlow startup bridge into " + MainScenePath + ".");
        }

        private static void AssignEmojiPrefabs(SerializedProperty property)
        {
            if (property == null)
            {
                return;
            }

            var paths = new[]
            {
                "Assets/1_Res/Addr/Game/Emoji/Happy.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Laugh.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Loving.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Proud.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Sad.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Cry.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Angry.prefab",
                "Assets/1_Res/Addr/Game/Emoji/Anger.prefab"
            };
            property.arraySize = paths.Length;
            for (var i = 0; i < paths.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = LoadOptional<GameObject>(paths[i]);
            }
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Validate OriginalFlow Entry Points")]
#endif
        public static void ValidateOriginalFlowEntryPoints()
        {
            ValidatePlayableBuildSettings();
            BusGoOriginalFlowValidator.ValidateOriginalFlowMain();
            BusGoOriginalFlowValidator.ValidateOriginalFlowUiClickRouting();
            BusGoOriginalFlowValidator.ValidateOriginalFlowRepresentativeLevels();
            Debug.Log("Validated OriginalFlow entry points. Playable scene is " + MainScenePath + ".");
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Sanitize OriginalFlow Prefabs")]
#endif
        public static void SanitizeOriginalFlowPrefabs()
        {
            var searchRoots = new[]
            {
                "Assets/1_Res/Addr",
                "Assets/1_Res/Prefabs",
                "Assets/GameObject"
            };

            var guids = AssetDatabase.FindAssets("t:Prefab", searchRoots);
            var changed = 0;
            var removed = 0;
            for (var i = 0; i < guids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }

                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var count = RemoveMissingScriptsRecursive(root);
                    if (count > 0)
                    {
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                        changed++;
                        removed += count;
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            var sceneRemoved = SanitizeLoadedScene(scene);
            if (sceneRemoved > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Sanitized OriginalFlow assets. ChangedPrefabs=" + changed + ", RemovedPrefabMissingScripts=" + removed + ", RemovedSceneMissingScripts=" + sceneRemoved + ".");
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Validate OriginalFlow PlayMode Smoke")]
#endif
        public static void ValidateOriginalFlowPlayModeSmoke()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                throw new UnityException("Cannot start OriginalFlow PlayMode smoke while PlayMode is already changing.");
            }

            ValidatePlayableBuildSettings();
            var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            var removedMissingScripts = SanitizeLoadedScene(scene);
            if (removedMissingScripts > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log("Sanitized Main scene before PlayMode smoke. RemovedMissingScripts=" + removedMissingScripts + ".");
            }

            RemoveSceneObjectsByName("OriginalFlowPlayModeSmokeRunner");
            var runner = new GameObject("OriginalFlowPlayModeSmokeRunner");
            runner.AddComponent<BusGoOriginalFlowSmokeRunner>();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorApplication.EnterPlaymode();
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Validate OriginalFlow Missing Scripts")]
#endif
        public static void ValidateOriginalFlowMissingScripts()
        {
            var totalMissing = 0;
            var reports = new System.Collections.Generic.List<string>();

            var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects();
            for (var i = 0; i < roots.Length; i++)
            {
                var count = CountMissingScriptsRecursive(roots[i]);
                if (count > 0)
                {
                    totalMissing += count;
                    reports.Add(MainScenePath + "::" + GetTransformPath(roots[i].transform) + "=" + count);
                }
            }

            var searchRoots = new[]
            {
                "Assets/1_Res/Addr",
                "Assets/1_Res/Prefabs",
                "Assets/GameObject"
            };
            var guids = AssetDatabase.FindAssets("t:Prefab", searchRoots);
            for (var i = 0; i < guids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(path))
                {
                    continue;
                }

                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var count = CountMissingScriptsRecursive(root);
                    if (count > 0)
                    {
                        totalMissing += count;
                        reports.Add(path + "::" + root.name + "=" + count);
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            if (totalMissing > 0)
            {
                var limit = Mathf.Min(reports.Count, 20);
                throw new MissingComponentException("OriginalFlow assets still contain missing MonoBehaviours. Count=" + totalMissing + ". First entries: " + string.Join("; ", reports.GetRange(0, limit)));
            }

            Debug.Log("Validated OriginalFlow missing scripts. Count=0.");
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Validate OriginalFlow Build Settings")]
#endif
        public static void ValidatePlayableBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes;
            if (scenes.Length == 0 || !scenes[0].enabled || scenes[0].path != MainScenePath)
            {
                throw new MissingReferenceException("BuildSettings scene 0 must be enabled " + MainScenePath + ".");
            }

            var hasScene0 = false;
            for (var i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].enabled && scenes[i].path == Scene0Path)
                {
                    hasScene0 = true;
                    break;
                }
            }

            if (!hasScene0)
            {
                throw new MissingReferenceException("BuildSettings must include enabled exported environment scene " + Scene0Path + ".");
            }

            Debug.Log("Validated OriginalFlow build settings. Entry=" + scenes[0].path + ", Environment=" + Scene0Path + ".");
        }

        private static void EnsurePlayableBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true),
                new EditorBuildSettingsScene(Scene0Path, true)
            };
        }

        private static Camera FindOriginalMainCamera()
        {
            var main = Camera.main;
            if (main != null && main.name != "BusGo Reconstruction Camera")
            {
                return main;
            }

            var mainObject = GameObject.Find("Main Camera");
            if (mainObject != null)
            {
                return mainObject.GetComponent<Camera>();
            }

            return null;
        }

        private static void ConfigureOriginalMainCamera(Camera camera)
        {
            camera.enabled = true;
            camera.depth = 0f;
            camera.orthographic = true;
            camera.orthographicSize = 22f;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.backgroundColor = new Color(0f, 0.32834578f, 1f);
            camera.transform.position = new Vector3(0f, 44f, -18.5f);
            camera.transform.rotation = Quaternion.Euler(70f, 0f, 0f);
            camera.name = "Main Camera";
            camera.gameObject.tag = "MainCamera";
            if (camera.GetComponent<AudioListener>() == null)
            {
                camera.gameObject.AddComponent<AudioListener>();
            }
        }

        private static T LoadRequired<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                throw new MissingReferenceException("Missing required reconstructed asset: " + path);
            }

            return asset;
        }

        private static T LoadOptional<T>(string path) where T : Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(path);
        }

        private static void RemoveSceneObjectsByName(string objectName)
        {
            var objects = GameObject.FindObjectsOfType<GameObject>(true);
            for (var i = objects.Length - 1; i >= 0; i--)
            {
                if (objects[i] != null && objects[i].name == objectName)
                {
                    Object.DestroyImmediate(objects[i]);
                }
            }
        }

        private static int RemoveMissingScriptsRecursive(GameObject root)
        {
            if (root == null)
            {
                return 0;
            }

            var removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);
            for (var i = 0; i < root.transform.childCount; i++)
            {
                removed += RemoveMissingScriptsRecursive(root.transform.GetChild(i).gameObject);
            }
            return removed;
        }

        private static int CountMissingScriptsRecursive(GameObject root)
        {
            if (root == null)
            {
                return 0;
            }

            var count = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(root);
            for (var i = 0; i < root.transform.childCount; i++)
            {
                count += CountMissingScriptsRecursive(root.transform.GetChild(i).gameObject);
            }
            return count;
        }

        private static int SanitizeLoadedScene(Scene scene)
        {
            var removed = 0;
            if (!scene.IsValid())
            {
                return removed;
            }

            var roots = scene.GetRootGameObjects();
            for (var i = 0; i < roots.Length; i++)
            {
                removed += RemoveMissingScriptsRecursive(roots[i]);
            }
            return removed;
        }

        private static string GetTransformPath(Transform transform)
        {
            if (transform == null)
            {
                return string.Empty;
            }

            var path = transform.name;
            while (transform.parent != null)
            {
                transform = transform.parent;
                path = transform.name + "/" + path;
            }
            return path;
        }

    }
}
