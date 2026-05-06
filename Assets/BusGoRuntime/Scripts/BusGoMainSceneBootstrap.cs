using UnityEngine;
using UnityEngine.UI;

namespace BusGo.Runtime
{
#pragma warning disable 0649
    public sealed class BusGoMainSceneBootstrap : MonoBehaviour
    {
        [Header("Recovered boot chain")]
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private bool autoStart = true;
        [SerializeField] private bool hideOriginalLoadingCanvas = true;
        [SerializeField] private string levelDataFolder = "Assets/1_Res/Addr/Level/Data";

        [Header("Original Main scene")]
        [SerializeField] private GameObject originalLoadingRoot;
        [SerializeField] private Camera sceneCamera;

        [Header("Recovered runtime assets")]
        [SerializeField] private GameObject sceneAnchorPrefab;
        [SerializeField] private GameObject carPrefab;
        [SerializeField] private GameObject miniBusPrefab;
        [SerializeField] private GameObject busPrefab;
        [SerializeField] private GameObject carCollisionProxyPrefab;
        [SerializeField] private GameObject miniBusCollisionProxyPrefab;
        [SerializeField] private GameObject busCollisionProxyPrefab;
        [SerializeField] private GameObject rolePrefab;
        [SerializeField] private GameObject[] emojiPrefabs;
        [SerializeField] private GameObject seatPrefab;
        [SerializeField] private GameObject uiRootPrefab;
        [SerializeField] private GameObject uiHomeBgPrefab;
        [SerializeField] private GameObject uiGamePrefab;
        [SerializeField] private GameObject uiLoginPrefab;
        [SerializeField] private GameObject uiWellDonePrefab;
        [SerializeField] private GameObject uiFailPrefab;
        [SerializeField] private GameObject uiFailAddParkPrefab;
        [SerializeField] private GameObject uiFailSortPassengerPrefab;
        [SerializeField] private GameObject uiSettingPrefab;
        [SerializeField] private GameObject uiSettingInGamePrefab;
        [SerializeField] private GameObject uiLanguagePrefab;
        [SerializeField] private GameObject uiPrivacyPrefab;
        [SerializeField] private GameObject uiUserRightPrefab;
        [SerializeField] private GameObject uiFeedbackPrefab;
        [SerializeField] private GameObject uiExitPrefab;
        [SerializeField] private GameObject uiReplayPrefab;
        [SerializeField] private GameObject uiGamePropPrefab;
        [SerializeField] private GameObject uiStorePrefab;
        [SerializeField] private GameObject uiRemoveAdPrefab;
        [SerializeField] private GameObject uiAdPackPrefab;
        [SerializeField] private GameObject uiCheerPackPrefab;
        [SerializeField] private GameObject uiStarterPackPrefab;
        [SerializeField] private GameObject uiThreeForOnePackPrefab;
        [SerializeField] private GameObject uiThreeForOnePrefab;
        [SerializeField] private GameObject uiDailyBonusPrefab;
        [SerializeField] private GameObject uiDailyRewardPrefab;
        [SerializeField] private GameObject uiDailyTaskPrefab;
        [SerializeField] private GameObject uiPrizeWheelPrefab;
        [SerializeField] private GameObject uiRewardPrefab;
        [SerializeField] private GameObject uiRewardChestPrefab;
        [SerializeField] private GameObject flyPropPrefab;
        [SerializeField] private GameObject uiCollectionPrefab;
        [SerializeField] private GameObject uiGuideGaragePrefab;
        [SerializeField] private GameObject uiGuideBlindPrefab;
        [SerializeField] private GameObject uiGuideConveyPrefab;
        [SerializeField] private GameObject garagePrefab;
        [SerializeField] private GameObject conveyorBeltPrefab;
        [SerializeField] private GameObject conveyorBeltItemPrefab;
        [SerializeField] private GameObject conveyorBeltPalletPrefab;
        [SerializeField] private GameObject helicopterPrefab;
        [SerializeField] private GameObject signPrefab;

        [Header("Recovered effects")]
        [SerializeField] private GameObject exhaustEffectPrefab;
        [SerializeField] private GameObject boardingExhaustEffectPrefab;
        [SerializeField] private GameObject roleBoardingEffectPrefab;
        [SerializeField] private GameObject vipParkingEffectPrefab;
        [SerializeField] private GameObject collideEffectPrefab;
        [SerializeField] private GameObject blindRefreshEffectPrefab;

        [Header("Recovered audio")]
        [SerializeField] private AudioClip musicClip;
        [SerializeField] private AudioClip touchClip;
        [SerializeField] private AudioClip changeCarClip;
        [SerializeField] private AudioClip vehicleMoveClip;
        [SerializeField] private AudioClip carEnterClip;
        [SerializeField] private AudioClip getInTheCarClip;
        [SerializeField] private AudioClip vehicleFullClip;
        [SerializeField] private AudioClip vehicleAwayClip;
        [SerializeField] private AudioClip crashClip;
        [SerializeField] private AudioClip failedClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip changeManClip;
        [SerializeField] private AudioClip helicopterClip;

        [Header("Runtime")]
        [SerializeField] private Transform runtimeRoot;
        [SerializeField] private TextMesh statusText;

        private BusGoOriginalFlowController runtimeController;

        private void Start()
        {
            if (autoStart)
            {
                Boot();
            }
        }

        public void Boot()
        {
            var root = EnsureRuntimeRoot();
            ConfigureCamera();
            HideOriginalLoadingSurface();

            runtimeController = root.GetComponent<BusGoOriginalFlowController>();
            if (runtimeController == null)
            {
                runtimeController = root.gameObject.AddComponent<BusGoOriginalFlowController>();
            }

            runtimeController.SetLoadOnStart(false);
            runtimeController.SetLevelDataFolder(levelDataFolder);
            runtimeController.SetRecoveredPrefabs(carPrefab, miniBusPrefab, busPrefab, rolePrefab);
            runtimeController.SetRecoveredEmojiPrefabs(emojiPrefabs);
            runtimeController.SetRecoveredSeatPrefab(seatPrefab);
            runtimeController.SetRecoveredSceneAndMenu(sceneAnchorPrefab, uiLoginPrefab);
            runtimeController.SetRecoveredCollisionProxies(carCollisionProxyPrefab, miniBusCollisionProxyPrefab, busCollisionProxyPrefab);
            runtimeController.SetRecoveredUiRoot(uiRootPrefab);
            runtimeController.SetRecoveredHomeBackground(uiHomeBgPrefab);
            runtimeController.SetRecoveredUi(uiGamePrefab);
            runtimeController.SetRecoveredPopups(uiWellDonePrefab, uiFailPrefab, uiFailAddParkPrefab, uiFailSortPassengerPrefab);
            runtimeController.SetRecoveredSettings(uiSettingPrefab, uiSettingInGamePrefab, uiLanguagePrefab, uiPrivacyPrefab, uiUserRightPrefab, uiFeedbackPrefab, uiExitPrefab);
            runtimeController.SetRecoveredHomeMenus(uiStorePrefab, uiDailyBonusPrefab, uiDailyRewardPrefab, uiDailyTaskPrefab, uiPrizeWheelPrefab, uiCollectionPrefab);
            runtimeController.SetRecoveredRewardSettlement(uiRewardPrefab, uiRewardChestPrefab, flyPropPrefab);
            runtimeController.SetRecoveredPurchaseMenus(uiRemoveAdPrefab, uiAdPackPrefab, uiCheerPackPrefab, uiStarterPackPrefab, uiThreeForOnePackPrefab, uiThreeForOnePrefab);
            runtimeController.SetRecoveredGuidePrefabs(uiGuideGaragePrefab, uiGuideBlindPrefab, uiGuideConveyPrefab);
            runtimeController.SetRecoveredReplay(uiReplayPrefab);
            runtimeController.SetRecoveredPropAcquire(uiGamePropPrefab);
            runtimeController.SetRecoveredMechanicPrefabs(garagePrefab, conveyorBeltPrefab, conveyorBeltItemPrefab, conveyorBeltPalletPrefab, helicopterPrefab);
            runtimeController.SetRecoveredSceneDetailPrefabs(signPrefab);
            runtimeController.SetRecoveredVehicleEffects(exhaustEffectPrefab, boardingExhaustEffectPrefab, roleBoardingEffectPrefab, vipParkingEffectPrefab, collideEffectPrefab, blindRefreshEffectPrefab);
            runtimeController.SetRecoveredAudio(musicClip, touchClip, changeCarClip, vehicleMoveClip, carEnterClip, getInTheCarClip, vehicleFullClip, vehicleAwayClip, crashClip, failedClip, winClip, changeManClip, helicopterClip);
            runtimeController.SetStatusText(EnsureStatusText(root));
            runtimeController.LoadLevel(levelNumber);
        }

        private Transform EnsureRuntimeRoot()
        {
            if (runtimeRoot != null)
            {
                return runtimeRoot;
            }

            var existing = GameObject.Find("BusGoReconstructedRuntime");
            if (existing != null)
            {
                runtimeRoot = existing.transform;
                return runtimeRoot;
            }

            runtimeRoot = new GameObject("BusGoReconstructedRuntime").transform;
            runtimeRoot.position = Vector3.zero;
            return runtimeRoot;
        }

        private TextMesh EnsureStatusText(Transform root)
        {
            if (statusText != null)
            {
                return statusText;
            }

            var statusObject = new GameObject("Recovered Chain Status");
            statusObject.transform.SetParent(root, false);
            statusObject.SetActive(false);
            statusObject.transform.position = new Vector3(0f, 0.2f, 7.2f);
            statusObject.transform.rotation = Quaternion.Euler(70f, 0f, 0f);

            statusText = statusObject.AddComponent<TextMesh>();
            statusText.anchor = TextAnchor.MiddleCenter;
            statusText.alignment = TextAlignment.Center;
            statusText.fontSize = 64;
            statusText.characterSize = 0.22f;
            statusText.color = Color.white;
            return statusText;
        }

        private void ConfigureCamera()
        {
            if (sceneCamera == null)
            {
                sceneCamera = Camera.main;
            }

            if (sceneCamera == null)
            {
                var originalMain = GameObject.Find("Main Camera");
                sceneCamera = originalMain != null ? originalMain.GetComponent<Camera>() : null;
            }

            if (sceneCamera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                sceneCamera = cameraObject.AddComponent<Camera>();
            }

            sceneCamera.enabled = true;
            sceneCamera.depth = 0f;
            sceneCamera.orthographic = true;
            sceneCamera.orthographicSize = 22f;
            sceneCamera.clearFlags = CameraClearFlags.Skybox;
            sceneCamera.backgroundColor = new Color(0f, 0.32834578f, 1f);
            sceneCamera.transform.position = new Vector3(0f, 44f, -18.5f);
            sceneCamera.transform.rotation = Quaternion.Euler(70f, 0f, 0f);

            sceneCamera.gameObject.tag = "MainCamera";

            var obsolete = GameObject.Find("BusGo Reconstruction Camera");
            if (obsolete != null && obsolete.GetComponent<Camera>() != sceneCamera)
            {
                obsolete.SetActive(false);
            }

            if (FindObjectsOfType<AudioListener>(true).Length == 0 && sceneCamera.GetComponent<AudioListener>() == null)
            {
                sceneCamera.gameObject.AddComponent<AudioListener>();
            }
        }

        private void HideOriginalLoadingSurface()
        {
            if (!hideOriginalLoadingCanvas)
            {
                return;
            }

            if (originalLoadingRoot == null)
            {
                var loading = GameObject.Find("Loading");
                originalLoadingRoot = loading;
            }

            if (originalLoadingRoot == null)
            {
                return;
            }

            var canvases = originalLoadingRoot.GetComponentsInChildren<Canvas>(true);
            for (var i = 0; i < canvases.Length; i++)
            {
                canvases[i].enabled = false;
            }

            var raycasters = originalLoadingRoot.GetComponentsInChildren<GraphicRaycaster>(true);
            for (var i = 0; i < raycasters.Length; i++)
            {
                raycasters[i].enabled = false;
            }

            var groups = originalLoadingRoot.GetComponentsInChildren<CanvasGroup>(true);
            for (var i = 0; i < groups.Length; i++)
            {
                groups[i].alpha = 0f;
                groups[i].interactable = false;
                groups[i].blocksRaycasts = false;
            }
        }
    }
#pragma warning restore 0649
}
