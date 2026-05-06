using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BusGo.Runtime
{
#pragma warning disable 0649
    public sealed class BusGoOriginalFlowController : MonoBehaviour
    {
        private const int MaxLevelNumber = 1000;
        private const int RecoveredPropCoinCost = 120;
        public const string PrizeWheelAdPlacement = "PrizeWheel.AdSpin";
        public const float RecoveredClockPointerWidth = 16f;
        public const float RecoveredClockPointerHeight = 30f;
        public const int InferredPrizeWheelAnimRotateCount = 3;
        public const float InferredPrizeWheelRotateAnimTime = 1.2f;
        public const float InferredPrizeWheelRotateEndWaitTime = 0.15f;

        [SerializeField] private int levelNumber = 1;
        [SerializeField] private string levelDataFolder = "Assets/1_Res/Addr/Level/Data";
        [SerializeField] private string sceneAnimDataPath = "Assets/MonoBehaviour/SceneAnimData.asset";
        [SerializeField] private string vehicleMatDataPath = "Assets/Resources/VehicleMatData.asset";
        [SerializeField] private string passengerGeneratorConfigPath = "Assets/1_Res/Addr/Config/PassengerGeneratorConfig.asset";
        [SerializeField] private bool loadOnStart = true;
        [SerializeField] private bool showLoginMenu = true;
        [SerializeField] private string environmentSceneName = "Scene0";
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [SerializeField] private bool debugCheatsEnabled = true;
#endif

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
        [SerializeField] private Sprite rewardCoinSprite;
        [SerializeField] private Sprite rewardRearrangeSprite;
        [SerializeField] private Sprite rewardSortSprite;
        [SerializeField] private Sprite rewardVipSprite;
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
        [SerializeField] private GameObject exhaustEffectPrefab;
        [SerializeField] private GameObject boardingExhaustEffectPrefab;
        [SerializeField] private GameObject roleBoardingEffectPrefab;
        [SerializeField] private GameObject vipParkingEffectPrefab;
        [SerializeField] private GameObject collideEffectPrefab;
        [SerializeField] private GameObject blindRefreshEffectPrefab;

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

        [SerializeField] private TextMesh statusText;

        private BusGoLevelData currentLevel;
        private GameObject sceneAnchor;
        private BusGoRecoveredSceneAnimData animData = BusGoRecoveredSceneAnimData.Default;
        private BusGoRecoveredColorPalette palette;
        private BusGoRecoveredPassengerGeneratorConfig passengerGeneratorConfig = BusGoRecoveredPassengerGeneratorConfig.Default;
        private BusGoRecoveredPurchaseCatalog purchaseCatalog = BusGoRecoveredPurchaseCatalog.Empty;
        private readonly BusGoRecoveredPurchaseService purchaseService = new BusGoRecoveredPurchaseService(new BusGoRecoveredNullPurchaseSdk());
        private readonly BusGoRecoveredAdService adService = new BusGoRecoveredAdService(new BusGoRecoveredNullAdSdk());
        private BusGoRecoveredHomeFeatureConfig homeFeatureConfig;
        private BusGoRecoveredHomeFeatureState homeFeatureState;
        private readonly BusGoRecoveredPropInventory propInventory = new BusGoRecoveredPropInventory();
        private BusGoRecoveredUiController ui;
        private BusGoRecoveredLevelSceneController levelScene;
        private AudioSource musicSource;
        private AudioSource sfxSource;
        private int recoveredCoinBalance = 1500;
        private bool recoveredAdsRemoved;
        private DateTime recoveredVipPassUntil;
        private bool gameplayStarted;
        private bool environmentLoadRequested;
        private bool environmentSceneActivated;
        private int generation;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private string debugCheatBuffer = string.Empty;
#endif

        public int LevelNumber { get { return levelNumber; } }
        public bool IsLevelEnded { get { return levelScene != null && levelScene.IsLevelEnded; } }
        public bool IsLevelCompleted { get { return levelScene != null && levelScene.IsLevelCompleted; } }
        public int PassengerQueueCount { get { return levelScene == null ? 0 : levelScene.PassengerQueueCount; } }
        public int ActiveVehicleCount { get { return levelScene == null ? 0 : levelScene.ActiveVehicleCount; } }
        public int ParkedVehicleCount { get { return levelScene == null ? 0 : levelScene.ParkedVehicleCount; } }
        public int ClearedVehicleCount { get { return levelScene == null ? 0 : levelScene.ClearedVehicleCount; } }
        public int GetRecoveredPropStock(BusGoRecoveredPropType propType) { return propInventory.GetCount(propType); }
        public int GetRecoveredPropCoinCost(BusGoRecoveredPropType propType) { return RecoveredPropCoinCost; }
        public bool DebugValidateSortCarRefreshPreservesVehicleData()
        {
            return levelScene != null && levelScene.DebugValidateSortCarRefreshPreservesVehicleData();
        }
        public int RecoveredCoinBalance { get { return recoveredCoinBalance; } }
        public bool RecoveredAdsRemoved { get { return recoveredAdsRemoved; } }
        public bool RecoveredVipPassActive { get { return recoveredVipPassUntil > DateTime.Now; } }
        public DateTime RecoveredVipPassUntil { get { return recoveredVipPassUntil; } }
        public int PendingVehicleCount { get { return levelScene == null ? 0 : levelScene.PendingVehicleCount; } }
        public int BlockedPendingVehicleCount { get { return levelScene == null ? 0 : levelScene.BlockedPendingVehicleCount; } }
        public int ActiveConveyorVehicleCount { get { return levelScene == null ? 0 : levelScene.ActiveConveyorVehicleCount; } }
        public int ActiveGarageVehicleCount { get { return levelScene == null ? 0 : levelScene.ActiveGarageVehicleCount; } }
        internal Camera SceneCamera { get { return ResolveSceneCamera(); } }

        public int[] GetRecoveredPassengerQueueColorSnapshot()
        {
            return levelScene == null ? new int[0] : levelScene.GetPassengerQueueColorSnapshot();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public void DebugSetRecoveredCoins(int amount)
        {
            recoveredCoinBalance = Mathf.Max(0, amount);
            RefreshStoreUi();
        }

        public void DebugSetRecoveredPropStock(BusGoRecoveredPropType propType, int amount)
        {
            propInventory.SetCount(propType, amount);
            RefreshPropUi();
        }

        public void DebugResetRecoveredHomeFeatureState()
        {
            BusGoRecoveredHomeFeatureState.DeleteSavedState();
            homeFeatureState = BusGoRecoveredHomeFeatureState.Load();
            RefreshStoreUi();
        }

        public void DebugAddRecoveredHomeTaskProgress(BusGoRecoveredDailyTaskType type, int amount)
        {
            RecordRecoveredHomeTaskProgress(type, amount);
        }

        public void DebugAddRecoveredPrizeWheelProgress(int amount)
        {
            RecordRecoveredPrizeWheelProgress(amount);
        }

        public bool DebugIsRecoveredRewardedAdReady(string placement)
        {
            return IsRecoveredRewardedAdReady(placement);
        }

        public int[] DebugBuildRecoveredSortPassengerExpectedFront(int count)
        {
            return levelScene == null ? new int[0] : levelScene.DebugBuildSortPassengerExpectedFront(count).ToArray();
        }

        public bool DebugApplyRecoveredSortPassengerImmediate()
        {
            return levelScene != null && levelScene.DebugApplySortPassengerImmediate();
        }

        public bool DebugBindNextRecoveredConveyorVehicle()
        {
            return levelScene != null && levelScene.DebugBindNextConveyorVehicle();
        }

        public bool DebugValidateRecoveredConveyorDirection()
        {
            return levelScene != null && levelScene.DebugValidateConveyorDirection();
        }

        public bool DebugValidateRecoveredConveyorBlockedExit()
        {
            return levelScene != null && levelScene.DebugValidateConveyorBlockedExit();
        }

        public bool DebugValidateRecoveredConveyorVerticalRayExit()
        {
            return levelScene != null && levelScene.DebugValidateConveyorVerticalRayExit();
        }
#endif

        private void Start()
        {
            if (loadOnStart)
            {
                LoadLevel(levelNumber);
            }
        }

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            HandleDebugCheatInput();
#endif
        }

        public void SetLoadOnStart(bool value)
        {
            loadOnStart = value;
        }

        public void SetLevelDataFolder(string folder)
        {
            if (!string.IsNullOrWhiteSpace(folder))
            {
                levelDataFolder = folder;
            }
        }

        public void SetRecoveredPrefabs(GameObject car, GameObject miniBus, GameObject bus, GameObject role)
        {
            carPrefab = car;
            miniBusPrefab = miniBus;
            busPrefab = bus;
            rolePrefab = role;
        }

        public void SetRecoveredEmojiPrefabs(params GameObject[] prefabs)
        {
            emojiPrefabs = prefabs == null ? null : (GameObject[])prefabs.Clone();
        }

        public void SetRecoveredSeatPrefab(GameObject seat)
        {
            seatPrefab = seat;
        }

        public void SetRecoveredSceneAndMenu(GameObject sceneAnchorAsset, GameObject uiLogin)
        {
            sceneAnchorPrefab = sceneAnchorAsset;
            uiLoginPrefab = uiLogin;
        }

        public void SetRecoveredCollisionProxies(GameObject carProxy, GameObject miniBusProxy, GameObject busProxy)
        {
            carCollisionProxyPrefab = carProxy;
            miniBusCollisionProxyPrefab = miniBusProxy;
            busCollisionProxyPrefab = busProxy;
        }

        public void SetRecoveredUi(GameObject uiGame)
        {
            uiGamePrefab = uiGame;
        }

        public void SetRecoveredUiRoot(GameObject uiRoot)
        {
            uiRootPrefab = uiRoot;
        }

        public void SetRecoveredHomeBackground(GameObject homeBg)
        {
            uiHomeBgPrefab = homeBg;
        }

        public void SetRecoveredPopups(GameObject wellDone, GameObject fail, GameObject failAddPark, GameObject failSortPassenger)
        {
            uiWellDonePrefab = wellDone;
            uiFailPrefab = fail;
            uiFailAddParkPrefab = failAddPark;
            uiFailSortPassengerPrefab = failSortPassenger;
        }

        public void SetRecoveredSettings(
            GameObject setting,
            GameObject settingInGame,
            GameObject language,
            GameObject privacy,
            GameObject userRight,
            GameObject feedback,
            GameObject exit)
        {
            uiSettingPrefab = setting;
            uiSettingInGamePrefab = settingInGame;
            uiLanguagePrefab = language;
            uiPrivacyPrefab = privacy;
            uiUserRightPrefab = userRight;
            uiFeedbackPrefab = feedback;
            uiExitPrefab = exit;
        }

        public void SetRecoveredHomeMenus(
            GameObject store,
            GameObject dailyBonus,
            GameObject dailyReward,
            GameObject dailyTask,
            GameObject prizeWheel,
            GameObject collection)
        {
            uiStorePrefab = store;
            uiDailyBonusPrefab = dailyBonus;
            uiDailyRewardPrefab = dailyReward;
            uiDailyTaskPrefab = dailyTask;
            uiPrizeWheelPrefab = prizeWheel;
            uiCollectionPrefab = collection;
        }

        public void SetRecoveredRewardSettlement(GameObject reward, GameObject rewardChest, GameObject flyProp)
        {
            uiRewardPrefab = reward;
            uiRewardChestPrefab = rewardChest;
            flyPropPrefab = flyProp;
        }

        public void SetRecoveredPurchaseMenus(
            GameObject removeAd,
            GameObject adPack,
            GameObject cheerPack,
            GameObject starterPack,
            GameObject threeForOnePack,
            GameObject threeForOne)
        {
            uiRemoveAdPrefab = removeAd;
            uiAdPackPrefab = adPack;
            uiCheerPackPrefab = cheerPack;
            uiStarterPackPrefab = starterPack;
            uiThreeForOnePackPrefab = threeForOnePack;
            uiThreeForOnePrefab = threeForOne;
        }

        public void SetRecoveredGuidePrefabs(GameObject garageGuide, GameObject blindGuide, GameObject conveyGuide)
        {
            uiGuideGaragePrefab = garageGuide;
            uiGuideBlindPrefab = blindGuide;
            uiGuideConveyPrefab = conveyGuide;
        }

        public void SetRecoveredReplay(GameObject replay)
        {
            uiReplayPrefab = replay;
        }

        public void SetRecoveredPropAcquire(GameObject gameProp)
        {
            uiGamePropPrefab = gameProp;
        }

        public void SetRecoveredMechanicPrefabs(GameObject garage, GameObject conveyorBelt, GameObject helicopter)
        {
            garagePrefab = garage;
            conveyorBeltPrefab = conveyorBelt;
            helicopterPrefab = helicopter;
        }

        public void SetRecoveredMechanicPrefabs(GameObject garage, GameObject conveyorBelt, GameObject conveyorBeltItem, GameObject conveyorBeltPallet, GameObject helicopter)
        {
            garagePrefab = garage;
            conveyorBeltPrefab = conveyorBelt;
            conveyorBeltItemPrefab = conveyorBeltItem;
            conveyorBeltPalletPrefab = conveyorBeltPallet;
            helicopterPrefab = helicopter;
        }

        public void SetRecoveredSceneDetailPrefabs(GameObject sign)
        {
            signPrefab = sign;
        }

        public void SetRecoveredVehicleEffects(GameObject exhaust, GameObject boardingExhaust, GameObject collide, GameObject blindRefresh)
        {
            exhaustEffectPrefab = exhaust;
            boardingExhaustEffectPrefab = boardingExhaust;
            collideEffectPrefab = collide;
            blindRefreshEffectPrefab = blindRefresh;
        }

        public void SetRecoveredVehicleEffects(GameObject exhaust, GameObject boardingExhaust, GameObject roleBoarding, GameObject vipParking, GameObject collide, GameObject blindRefresh)
        {
            exhaustEffectPrefab = exhaust;
            boardingExhaustEffectPrefab = boardingExhaust;
            roleBoardingEffectPrefab = roleBoarding;
            vipParkingEffectPrefab = vipParking;
            collideEffectPrefab = collide;
            blindRefreshEffectPrefab = blindRefresh;
        }

        public void SetRecoveredAudio(
            AudioClip music,
            AudioClip touch,
            AudioClip changeCar,
            AudioClip vehicleMove,
            AudioClip carEnter,
            AudioClip getInTheCar,
            AudioClip vehicleFull,
            AudioClip vehicleAway,
            AudioClip crash,
            AudioClip failed,
            AudioClip win,
            AudioClip changeMan,
            AudioClip helicopter)
        {
            musicClip = music;
            touchClip = touch;
            changeCarClip = changeCar;
            vehicleMoveClip = vehicleMove;
            carEnterClip = carEnter;
            getInTheCarClip = getInTheCar;
            vehicleFullClip = vehicleFull;
            vehicleAwayClip = vehicleAway;
            crashClip = crash;
            failedClip = failed;
            winClip = win;
            changeManClip = changeMan;
            helicopterClip = helicopter;
        }

        public void SetStatusText(TextMesh text)
        {
            statusText = text;
        }

        public void LoadLevel(int level)
        {
            levelNumber = Mathf.Clamp(level, 1, MaxLevelNumber);
            LoadCurrentLevel();
        }

        public void RestartLevel()
        {
            PlaySound(touchClip);
            if (ui != null)
            {
                ui.ClosePopup();
            }
            LoadCurrentLevel();
            if (!gameplayStarted)
            {
                StartGameFromLogin();
            }
        }

        public void LoadNextLevel()
        {
            PlaySound(touchClip);
            if (ui != null)
            {
                ui.ClosePopup();
            }
            LoadLevel(levelNumber >= MaxLevelNumber ? 1 : levelNumber + 1);
            StartGameFromLogin();
        }

        public void LoadPreviousLevel()
        {
            PlaySound(touchClip);
            LoadLevel(levelNumber <= 1 ? MaxLevelNumber : levelNumber - 1);
            StartGameFromLogin();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public void DebugLoadNextLevel()
        {
            if (!debugCheatsEnabled)
            {
                return;
            }

            LoadNextLevel();
            SetStatus("Debug cheat loaded next level: " + levelNumber.ToString(CultureInfo.InvariantCulture));
        }

        public void DebugLoadPreviousLevel()
        {
            if (!debugCheatsEnabled)
            {
                return;
            }

            LoadPreviousLevel();
            SetStatus("Debug cheat loaded previous level: " + levelNumber.ToString(CultureInfo.InvariantCulture));
        }

        public void DebugLoadLevel(int level)
        {
            if (!debugCheatsEnabled)
            {
                return;
            }

            LoadLevel(level);
            StartGameFromLogin();
            SetStatus("Debug cheat loaded level: " + levelNumber.ToString(CultureInfo.InvariantCulture));
        }

        private void HandleDebugCheatInput()
        {
            if (!debugCheatsEnabled || !Application.isPlaying)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.F6) || Input.GetKeyDown(KeyCode.PageUp))
            {
                DebugLoadNextLevel();
                return;
            }

            if (Input.GetKeyDown(KeyCode.F5) || Input.GetKeyDown(KeyCode.PageDown))
            {
                DebugLoadPreviousLevel();
                return;
            }

            var typed = Input.inputString;
            if (string.IsNullOrEmpty(typed))
            {
                return;
            }

            for (var i = 0; i < typed.Length; i++)
            {
                var ch = char.ToUpperInvariant(typed[i]);
                if (!char.IsLetterOrDigit(ch))
                {
                    continue;
                }

                debugCheatBuffer += ch;
            }

            if (debugCheatBuffer.Length > 16)
            {
                debugCheatBuffer = debugCheatBuffer.Substring(debugCheatBuffer.Length - 16);
            }

            if (debugCheatBuffer.EndsWith("NEXT", StringComparison.Ordinal))
            {
                debugCheatBuffer = string.Empty;
                DebugLoadNextLevel();
            }
            else if (debugCheatBuffer.EndsWith("PREV", StringComparison.Ordinal))
            {
                debugCheatBuffer = string.Empty;
                DebugLoadPreviousLevel();
            }
            else
            {
                int targetLevel;
                if (TryReadDebugLevelCheat(debugCheatBuffer, out targetLevel))
                {
                    debugCheatBuffer = string.Empty;
                    DebugLoadLevel(targetLevel);
                }
            }
        }

        private static bool TryReadDebugLevelCheat(string buffer, out int level)
        {
            level = 0;
            var match = Regex.Match(buffer, "(?:LEVEL|LV|GOTO)(\\d{1,4})$", RegexOptions.CultureInvariant);
            if (!match.Success)
            {
                return false;
            }

            return int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out level);
        }
#endif

        public void LoadCurrentLevel()
        {
            generation++;
            EnsureRecoveredEnvironment();
            EnsureSingleEventSystem();
            EnsureSingleAudioListener();
            EnsureAudio();
            EnsureSceneAnchor();
            EnsureAnimData();
            EnsurePalette();
            EnsurePassengerGeneratorConfig();
            EnsureUi();

            var path = ResolveLevelPath(levelNumber);
            if (!File.Exists(path))
            {
                SetStatus("Missing level file: " + path);
                return;
            }

            currentLevel = BusGoLevelYamlParser.Parse(File.ReadAllText(path));
            EnsurePurchaseCatalog();
            if (levelScene == null)
            {
                levelScene = new BusGoRecoveredLevelSceneController(this);
            }

            levelScene.CusStart(ui, sceneAnchor, rolePrefab, seatPrefab, carPrefab, miniBusPrefab, busPrefab, carCollisionProxyPrefab, miniBusCollisionProxyPrefab, busCollisionProxyPrefab, garagePrefab, conveyorBeltPrefab, conveyorBeltItemPrefab, conveyorBeltPalletPrefab, helicopterPrefab, animData, palette, passengerGeneratorConfig);
            levelScene.Initialize(currentLevel, generation);
            ui.Refresh(levelNumber, recoveredCoinBalance, currentLevel.hardType);
            RefreshPropUi();
            RefreshMenuVisibility();
            SetStatus(string.Format(CultureInfo.InvariantCulture, "OriginalFlow level {0}: vehicles={1}, queue={2}", levelNumber, levelScene.ActiveVehicleCount, levelScene.PassengerQueueCount));
        }

        public void StartGameFromLogin()
        {
            PlaySound(touchClip);
            gameplayStarted = true;
            EnsureUi();
            RefreshMenuVisibility();
            ui.PlayGameStart();
            if (levelScene != null)
            {
                levelScene.PlayStartAnim();
                levelScene.TryPollBoarding();
            }
        }

        public void ShowSettings()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowSettings(gameplayStarted);
        }

        public void ShowLanguage()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowLanguage();
        }

        public void ShowPrivacy()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowPrivacy();
        }

        public void ShowUserRight()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowUserRight();
        }

        public void ShowFeedback()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowFeedback();
        }

        public void ShowExitConfirm()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowExitConfirm();
        }

        public void ShowStore()
        {
            PlaySound(touchClip);
            EnsurePurchaseCatalog();
            EnsureUi();
            ui.ShowStore();
            RefreshStoreUi();
        }

        public void ShowRemoveAdPurchase()
        {
            PlaySound(touchClip);
            EnsurePurchaseCatalog();
            EnsureUi();
            ui.ShowRemoveAdPurchase();
            RefreshStoreUi();
        }

        public void ShowAdPackPurchase()
        {
            PlaySound(touchClip);
            EnsurePurchaseCatalog();
            EnsureUi();
            ui.ShowAdPackPurchase();
            RefreshStoreUi();
        }

        public void ShowCheerPackPurchase()
        {
            PlaySound(touchClip);
            EnsurePurchaseCatalog();
            EnsureUi();
            ui.ShowCheerPackPurchase();
            RefreshStoreUi();
        }

        public void ShowStarterPackPurchase()
        {
            PlaySound(touchClip);
            EnsurePurchaseCatalog();
            EnsureUi();
            ui.ShowStarterPackPurchase();
            RefreshStoreUi();
        }

        public void ShowThreeForOnePackPurchase()
        {
            PlaySound(touchClip);
            EnsurePurchaseCatalog();
            EnsureUi();
            ui.ShowThreeForOnePackPurchase();
            RefreshStoreUi();
        }

        public void ShowThreeForOne()
        {
            PlaySound(touchClip);
            EnsurePurchaseCatalog();
            EnsureUi();
            ui.ShowThreeForOne();
            RefreshStoreUi();
        }

        public void ShowDailyBonus()
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            EnsureUi();
            ui.ShowDailyBonus();
            RefreshStoreUi();
        }

        public void ShowDailyReward()
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            EnsureUi();
            ui.ShowDailyReward();
            RefreshStoreUi();
        }

        public void ShowDailyTask()
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            EnsureUi();
            ui.ShowDailyTask();
            RefreshStoreUi();
        }

        public void ShowPrizeWheel()
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            EnsureUi();
            ui.ShowPrizeWheel();
            RefreshStoreUi();
        }

        public void ShowCollection()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowCollection();
        }

        public void ToggleMusic()
        {
            PlaySound(touchClip);
            EnsureAudio();
            musicSource.mute = !musicSource.mute;
            SetStatus("Music " + (musicSource.mute ? "off" : "on") + ".");
        }

        public void ToggleSound()
        {
            EnsureAudio();
            sfxSource.mute = !sfxSource.mute;
            SetStatus("Sound " + (sfxSource.mute ? "off" : "on") + ".");
        }

        public void ToggleVibrate()
        {
            PlaySound(touchClip);
            SetStatus("Vibration toggled in editor reconstruction.");
        }

        public void ClosePopup()
        {
            PlaySound(touchClip);
            if (ui != null)
            {
                ui.ClosePopup();
            }
        }

        public void CloseRecoveredRewardPopup()
        {
            PlaySound(touchClip);
            if (ui != null)
            {
                ui.CloseRewardPopup();
            }
        }

        public bool IsRecoveredWorldInputBlocked()
        {
            if (ui != null && ui.IsWorldInputBlocked())
            {
                return true;
            }

            var eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            if (eventSystem.IsPointerOverGameObject())
            {
                return true;
            }

            for (var i = 0; i < Input.touchCount; i++)
            {
                if (eventSystem.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                {
                    return true;
                }
            }

            return false;
        }

        public void ReturnHome()
        {
            PlaySound(touchClip);
            gameplayStarted = false;
            if (ui != null)
            {
                ui.ClosePopup();
            }
            RefreshMenuVisibility();
        }

        public void ShowReplay()
        {
            PlaySound(touchClip);
            EnsureUi();
            ui.ShowReplay();
        }

        public void RestorePurchases()
        {
            PlaySound(touchClip);
            purchaseService.RestorePurchases(delegate(bool success, string message)
            {
                if (success)
                {
                    recoveredAdsRemoved = true;
                }
                SetStatus(message);
                RefreshStoreUi();
            });
        }

        public void PurchaseRecoveredProduct(BusGoRecoveredPurchaseProductType type)
        {
            EnsurePurchaseCatalog();
            BusGoRecoveredPurchaseProduct product;
            if (!purchaseCatalog.TryGetProduct(type, out product))
            {
                SetStatus("Recovered purchase product is missing from ConfIap: " + type + ".");
                return;
            }

            PlaySound(touchClip);
            purchaseService.Purchase(product, delegate(bool success, string message)
            {
                if (success)
                {
                    ApplyRecoveredPurchaseReward(product);
                    if (ui != null)
                    {
                        ui.ClosePopup();
                    }
                }
                SetStatus(message);
                RefreshStoreUi();
            });
        }

        public void PurchaseRecoveredStoreItemFromName(string hierarchyName)
        {
            BusGoRecoveredPurchaseProductType type;
            if (!BusGoRecoveredPurchaseCatalog.TryResolveProductTypeFromHierarchy(hierarchyName, out type))
            {
                ShowStore();
                return;
            }
            PurchaseRecoveredProduct(type);
        }

        public void AddParkingSlot()
        {
            PlaySound(touchClip);
            if (ui != null)
            {
                ui.ClosePopup();
            }

            if (levelScene == null || !levelScene.UnlockNextParkingSlot())
            {
                SetStatus("Recovered parking slots are already unlocked.");
            }
        }

        public void UnlockParkingSlot(int index)
        {
            PlaySound(touchClip);
            if (levelScene == null)
            {
                return;
            }

            levelScene.UnlockParking(index);
        }

        public void SortParkedVehiclesForQueue()
        {
            UseProp(BusGoRecoveredPropType.SortCar);
        }

        public void SortQueueForParkedVehicles()
        {
            UseProp(BusGoRecoveredPropType.SortPassenger);
        }

        public void ForceReleasePendingVehicle()
        {
            UseProp(BusGoRecoveredPropType.Vip);
        }

        private void UseProp(BusGoRecoveredPropType propType)
        {
            switch (propType)
            {
                case BusGoRecoveredPropType.SortCar:
                    PlaySound(changeCarClip != null ? changeCarClip : touchClip);
                    break;
                case BusGoRecoveredPropType.SortPassenger:
                    PlaySound(changeManClip != null ? changeManClip : touchClip);
                    break;
                case BusGoRecoveredPropType.Vip:
                    PlaySound(helicopterClip != null ? helicopterClip : touchClip);
                    break;
                default:
                    PlaySound(touchClip);
                    break;
            }

            if (ui != null)
            {
                ui.ClosePopup();
            }

            BusGoRecoveredPropUseChannel channel;
            if (!propInventory.TryConsume(propType, out channel))
            {
                SetStatus("Recovered prop stock is empty: " + propType + ". Opening original UIProp coin/ad acquire path.");
                if (ui != null)
                {
                    ui.ShowPropAcquire(propType, GetRecoveredPropCoinCost(propType), recoveredCoinBalance);
                }
                RefreshPropUi();
                return;
            }

            if (!ExecuteRecoveredProp(propType, channel))
            {
                propInventory.Restore(propType);
            }
            RefreshPropUi();
        }

        public void BuyRecoveredPropWithCoins(BusGoRecoveredPropType propType)
        {
            PlaySound(touchClip);
            var cost = GetRecoveredPropCoinCost(propType);
            if (!TrySpendRecoveredCoins(cost, "UIProp:" + propType))
            {
                RefreshStoreUi();
                return;
            }

            if (ui != null)
            {
                ui.ClosePopup();
            }

            if (!ExecuteRecoveredProp(propType, BusGoRecoveredPropUseChannel.Coin))
            {
                AddRecoveredCoins(cost, "UIProp refund:" + propType);
            }
            RefreshStoreUi();
        }

        public void UseRecoveredPropFromAd(BusGoRecoveredPropType propType)
        {
            PlaySound(touchClip);
            if (ui != null)
            {
                ui.ClosePopup();
            }

            ShowRecoveredRewardedAd("UIProp." + propType, delegate(bool rewarded)
            {
                if (rewarded)
                {
                    ExecuteRecoveredProp(propType, BusGoRecoveredPropUseChannel.Ad);
                }
                RefreshStoreUi();
            });
        }

        private bool ExecuteRecoveredProp(BusGoRecoveredPropType propType, BusGoRecoveredPropUseChannel channel)
        {
            if (levelScene == null || !levelScene.RequestUseProp(propType, channel))
            {
                return false;
            }

            if (ui != null)
            {
                ui.PlayPropUseFeedback(propType);
            }
            RecordRecoveredHomeTaskProgress(GetTaskTypeForRecoveredProp(propType), 1);
            return true;
        }

        public void SelectVehicle(BusGoRecoveredVehicleEntity vehicle)
        {
            if (levelScene != null)
            {
                levelScene.SelectVehicle(vehicle);
            }
        }

        public void AutoStep()
        {
            if (!gameplayStarted)
            {
                StartGameFromLogin();
            }

            if (levelScene != null)
            {
                levelScene.AutoStep();
            }
        }

        public Color GetColorForIndex(int colorIndex)
        {
            EnsurePalette();
            return palette.GetVehicleColor(colorIndex).MainColor;
        }

        public BusGoRecoveredMaterialConfig GetVehicleMaterialConfig(int colorIndex)
        {
            EnsurePalette();
            return palette.GetVehicleColor(colorIndex);
        }

        public BusGoRecoveredMaterialConfig GetBlindVehicleMaterialConfig()
        {
            EnsurePalette();
            return palette.GetBlindVehicleColor();
        }

        public BusGoRecoveredMaterialConfig GetRoleMaterialConfig(int colorIndex)
        {
            EnsurePalette();
            return palette.GetRoleColor(colorIndex);
        }

        public void RefreshPropUi()
        {
            if (ui == null)
            {
                return;
            }
            ui.RefreshPropCounts(
                propInventory.GetCount(BusGoRecoveredPropType.SortCar),
                propInventory.GetCount(BusGoRecoveredPropType.SortPassenger),
                propInventory.GetCount(BusGoRecoveredPropType.Vip));
        }

        private void RefreshStoreUi()
        {
            EnsureHomeFeatures();
            if (ui != null)
            {
                ui.Refresh(levelNumber, recoveredCoinBalance, currentLevel == null ? 0 : currentLevel.hardType);
                ui.RefreshStoreState(recoveredCoinBalance, recoveredAdsRemoved, purchaseCatalog);
                ui.RefreshHomeFeatureState(homeFeatureConfig, homeFeatureState);
            }
            RefreshPropUi();
        }

        internal BusGoRecoveredHomeFeatureConfig RecoveredHomeFeatureConfig
        {
            get
            {
                EnsureHomeFeatures();
                return homeFeatureConfig;
            }
        }

        internal BusGoRecoveredHomeFeatureState RecoveredHomeFeatureState
        {
            get
            {
                EnsureHomeFeatures();
                return homeFeatureState;
            }
        }

        private void EnsureHomeFeatures()
        {
            if (homeFeatureConfig == null)
            {
                homeFeatureConfig = BusGoRecoveredHomeFeatureConfig.LoadFromProject();
            }
            if (homeFeatureState == null)
            {
                homeFeatureState = BusGoRecoveredHomeFeatureState.Load();
            }
            homeFeatureState.ResetIfNeeded(DateTime.Now);
        }

        private void RefreshHomeFeatureUi()
        {
            if (ui == null)
            {
                return;
            }

            EnsureHomeFeatures();
            ui.RefreshHomeFeatureState(homeFeatureConfig, homeFeatureState);
            ui.RefreshOpenHomeFeaturePopup();
        }

        public void HandleRecoveredHomeFeatureAction(BusGoRecoveredHomeFeatureAction action, int index)
        {
            switch (action)
            {
                case BusGoRecoveredHomeFeatureAction.DailyBonusClaim:
                    ClaimRecoveredDailyBonus(false);
                    break;
                case BusGoRecoveredHomeFeatureAction.DailyBonusAdClaim:
                    ClaimRecoveredDailyBonus(true);
                    break;
                case BusGoRecoveredHomeFeatureAction.DailyRewardClaim:
                    ClaimRecoveredDailyReward(index, false);
                    break;
                case BusGoRecoveredHomeFeatureAction.DailyRewardAdClaim:
                    ClaimRecoveredDailyReward(index, true);
                    break;
                case BusGoRecoveredHomeFeatureAction.DailyTaskClaim:
                    ClaimRecoveredDailyTask(false, index);
                    break;
                case BusGoRecoveredHomeFeatureAction.WeeklyTaskClaim:
                    ClaimRecoveredDailyTask(true, index);
                    break;
                case BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim:
                    ClaimRecoveredDailyTaskReward(false, index);
                    break;
                case BusGoRecoveredHomeFeatureAction.WeeklyTaskRewardClaim:
                    ClaimRecoveredDailyTaskReward(true, index);
                    break;
                case BusGoRecoveredHomeFeatureAction.PrizeWheelSpin:
                    SpinRecoveredPrizeWheel(false);
                    break;
                case BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin:
                    SpinRecoveredPrizeWheel(true);
                    break;
            }
        }

        public void ClaimRecoveredDailyBonus(bool rewardedAd)
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            if (rewardedAd)
            {
                ShowRecoveredRewardedAd("DailyBonus", delegate(bool rewarded)
                {
                    if (rewarded)
                    {
                        GrantRecoveredDailyBonus();
                    }
                    RefreshHomeFeatureUi();
                });
                return;
            }

            GrantRecoveredDailyBonus();
            RefreshHomeFeatureUi();
        }

        private void GrantRecoveredDailyBonus()
        {
            EnsureHomeFeatures();
            var now = DateTime.Now;
            if (!homeFeatureState.CanClaimDailyBonus(now))
            {
                SetStatus("Recovered daily sign-in already claimed today.");
                return;
            }

            var index = homeFeatureState.GetDailyBonusIndex(homeFeatureConfig.DailyBonusRewards.Count);
            if (index < 0)
            {
                SetStatus("Recovered ConfDailyBonus has no reward rows.");
                return;
            }

            var reward = homeFeatureConfig.DailyBonusRewards[index];
            var source = "UIDailyBonus day " + (index + 1).ToString(CultureInfo.InvariantCulture);
            ApplyRecoveredRewardItems(reward.Rewards, 1, source);
            homeFeatureState.MarkDailyBonusClaimed(now);
            ShowRecoveredRewardSettlement(reward.Rewards, source, false, 0f);
            SetStatus("Recovered daily sign-in claimed day " + (index + 1).ToString(CultureInfo.InvariantCulture) + ": " + reward.Describe() + ".");
        }

        public void ClaimRecoveredDailyReward(int index, bool rewardedAd)
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            if (index < 0)
            {
                index = homeFeatureState.GetNextDailyRewardIndex(homeFeatureConfig.DailyRewardCoins.Count);
            }

            if (index < 0 || index >= homeFeatureConfig.DailyRewardCoins.Count)
            {
                SetStatus("Recovered daily reward is fully claimed for today.");
                RefreshHomeFeatureUi();
                return;
            }

            if (homeFeatureState.IsDailyRewardClaimed(index))
            {
                SetStatus("Recovered daily reward item already claimed: " + index.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }

            if (rewardedAd)
            {
                var capturedIndex = index;
                ShowRecoveredRewardedAd("DailyReward." + capturedIndex.ToString(CultureInfo.InvariantCulture), delegate(bool rewarded)
                {
                    if (rewarded)
                    {
                        GrantRecoveredDailyReward(capturedIndex);
                    }
                    RefreshHomeFeatureUi();
                });
                return;
            }

            GrantRecoveredDailyReward(index);
            RefreshHomeFeatureUi();
        }

        private void GrantRecoveredDailyReward(int index)
        {
            var coins = Mathf.Max(0, homeFeatureConfig.DailyRewardCoins[index]);
            var source = "UIDailyReward item " + index.ToString(CultureInfo.InvariantCulture);
            GrantRecoveredRewardItem((int)BusGoRecoveredRewardProp.Coins, coins, source);
            homeFeatureState.MarkDailyRewardClaimed(index);
            ShowRecoveredRewardSettlement(
                new List<BusGoRecoveredRewardItem> { new BusGoRecoveredRewardItem { Prop = (int)BusGoRecoveredRewardProp.Coins, Num = coins } },
                source,
                false,
                0f);
            SetStatus("Recovered daily reward claimed: " + coins.ToString(CultureInfo.InvariantCulture) + " coins.");
        }

        public void ClaimRecoveredDailyTask(bool weekly, int taskIndex)
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            BusGoRecoveredDailyTaskInfo task;
            if (!TryGetRecoveredTask(weekly, taskIndex, out task))
            {
                SetStatus("Recovered " + (weekly ? "weekly" : "daily") + " task index is missing: " + taskIndex.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }

            if (task.UnlockLevel > 0 && levelNumber < task.UnlockLevel)
            {
                SetStatus("Recovered task is locked until level " + task.UnlockLevel.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }

            if (homeFeatureState.IsTaskClaimed(weekly, task.Id))
            {
                SetStatus("Recovered task already submitted: " + task.Id.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }

            var progress = weekly ? homeFeatureState.GetWeeklyProgress(task.Type) : homeFeatureState.GetDailyProgress(task.Type);
            if (progress < task.Target)
            {
                SetStatus("Recovered task is not finished: " + progress.ToString(CultureInfo.InvariantCulture) + "/" + task.Target.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }

            homeFeatureState.MarkTaskClaimed(weekly, task.Id, task.Star);
            SetStatus("Recovered " + (weekly ? "weekly" : "daily") + " task submitted: +" + task.Star.ToString(CultureInfo.InvariantCulture) + " stars.");
            RefreshHomeFeatureUi();
        }

        public void ClaimRecoveredDailyTaskReward(bool weekly, int rewardIndex)
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            var rewards = weekly ? homeFeatureConfig.WeeklyTaskRewards : homeFeatureConfig.DailyTaskRewards;
            if (rewardIndex < 0 || rewardIndex >= rewards.Count)
            {
                SetStatus("Recovered " + (weekly ? "weekly" : "daily") + " task reward index is missing: " + rewardIndex.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }

            var reward = rewards[rewardIndex];
            var stars = weekly ? homeFeatureState.WeeklyTaskStar : homeFeatureState.DailyTaskStar;
            if (homeFeatureState.IsTaskRewardClaimed(weekly, rewardIndex))
            {
                SetStatus("Recovered task chest already claimed: " + rewardIndex.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }
            if (stars < reward.Require)
            {
                SetStatus("Recovered task chest needs " + reward.Require.ToString(CultureInfo.InvariantCulture) + " stars; current " + stars.ToString(CultureInfo.InvariantCulture) + ".");
                RefreshHomeFeatureUi();
                return;
            }

            var source = (weekly ? "UIWeeklyTaskReward " : "UIDailyTaskReward ") + rewardIndex.ToString(CultureInfo.InvariantCulture);
            ApplyRecoveredRewardItems(reward.Rewards, 1, source);
            homeFeatureState.MarkTaskRewardClaimed(weekly, rewardIndex);
            ShowRecoveredRewardSettlement(reward.Rewards, source, true, 0f);
            SetStatus("Recovered task chest claimed: " + reward.Describe() + ".");
            RefreshHomeFeatureUi();
        }

        public void SpinRecoveredPrizeWheel(bool rewardedAd)
        {
            PlaySound(touchClip);
            EnsureHomeFeatures();
            if (homeFeatureConfig.PrizeWheelRewards.Count == 0)
            {
                SetStatus("Recovered ConfPrizeWheel has no rewards.");
                RefreshHomeFeatureUi();
                return;
            }

            if (rewardedAd)
            {
                if (!homeFeatureState.CanAdSpin(homeFeatureConfig, DateTime.Now))
                {
                    var remaining = homeFeatureState.GetPrizeWheelAdRemaining(homeFeatureConfig, DateTime.Now);
                    SetStatus("Recovered prize wheel ad spin is cooling down: " + FormatTimeSpan(remaining) + ".");
                    RefreshHomeFeatureUi();
                    return;
                }

                if (!IsRecoveredRewardedAdReady(PrizeWheelAdPlacement))
                {
                    SetStatus("Recovered prize wheel ad spin is unavailable because rewarded ad SDK is not ready.");
                    RefreshHomeFeatureUi();
                    return;
                }

                ShowRecoveredRewardedAd(PrizeWheelAdPlacement, delegate(bool rewarded)
                {
                    if (rewarded)
                    {
                        GrantRecoveredPrizeWheelReward(true);
                    }
                    RefreshHomeFeatureUi();
                });
                return;
            }

            if (!homeFeatureState.CanFreeSpin(homeFeatureConfig))
            {
                SetStatus("Recovered prize wheel needs " + homeFeatureState.GetPrizeWheelTarget(homeFeatureConfig).ToString(CultureInfo.InvariantCulture) + " wins.");
                RefreshHomeFeatureUi();
                return;
            }

            GrantRecoveredPrizeWheelReward(false);
            RefreshHomeFeatureUi();
        }

        private void GrantRecoveredPrizeWheelReward(bool adSpin)
        {
            var index = SelectRecoveredPrizeWheelRewardIndex();
            if (index < 0)
            {
                return;
            }

            if (adSpin)
            {
                homeFeatureState.MarkAdSpin(DateTime.Now);
            }
            else
            {
                homeFeatureState.ConsumeFreeSpin(homeFeatureConfig);
            }

            var reward = homeFeatureConfig.PrizeWheelRewards[index];
            var source = "UIPrizeWheel slot " + (index + 1).ToString(CultureInfo.InvariantCulture);
            GrantRecoveredRewardItem(reward.Prop, reward.Num, source);
            if (ui != null)
            {
                ui.PlayPrizeWheelResult(index);
            }
            ShowRecoveredRewardSettlement(
                new List<BusGoRecoveredRewardItem> { reward.CloneWithMultiplier(1) },
                source,
                false,
                BusGoOriginalFlowController.InferredPrizeWheelRotateAnimTime + BusGoOriginalFlowController.InferredPrizeWheelRotateEndWaitTime);
            SetStatus("Recovered prize wheel landed on slot " + (index + 1).ToString(CultureInfo.InvariantCulture) + ": " + reward.Describe() + ".");
        }

        public void RecordRecoveredHomeTaskProgress(BusGoRecoveredDailyTaskType type, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            EnsureHomeFeatures();
            homeFeatureState.AddTaskProgress(type, amount);
            RefreshHomeFeatureUi();
        }

        private void RecordRecoveredPrizeWheelProgress(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            EnsureHomeFeatures();
            homeFeatureState.PrizeWheelProgress += amount;
            homeFeatureState.Save();
            RefreshHomeFeatureUi();
        }

        private void ApplyRecoveredRewardItems(List<BusGoRecoveredRewardItem> rewards, int multiplier, string source)
        {
            if (rewards == null)
            {
                return;
            }

            for (var i = 0; i < rewards.Count; i++)
            {
                var reward = rewards[i];
                if (reward == null)
                {
                    continue;
                }
                var scaled = reward.CloneWithMultiplier(multiplier);
                GrantRecoveredRewardItem(scaled.Prop, scaled.Num, source);
            }
        }

        private void ShowRecoveredRewardSettlement(List<BusGoRecoveredRewardItem> rewards, string source, bool chest, float delay)
        {
            if (rewards == null || rewards.Count == 0)
            {
                return;
            }

            EnsureUi();
            if (ui != null)
            {
                ui.ShowRewardSettlement(rewards, source, chest, delay);
            }
        }

        private int SelectRecoveredPrizeWheelRewardIndex()
        {
            var rewards = homeFeatureConfig.PrizeWheelRewards;
            if (rewards.Count == 0)
            {
                return -1;
            }

            var total = 0;
            for (var i = 0; i < homeFeatureConfig.PrizeWheelWeights.Count; i++)
            {
                total += Mathf.Max(0, homeFeatureConfig.PrizeWheelWeights[i]);
            }
            if (total <= 0)
            {
                return UnityEngine.Random.Range(0, rewards.Count);
            }

            var roll = UnityEngine.Random.Range(0, total);
            for (var i = 0; i < homeFeatureConfig.PrizeWheelWeights.Count && i < rewards.Count; i++)
            {
                roll -= Mathf.Max(0, homeFeatureConfig.PrizeWheelWeights[i]);
                if (roll < 0)
                {
                    return i;
                }
            }
            return rewards.Count - 1;
        }

        private bool TryGetRecoveredTask(bool weekly, int taskIndex, out BusGoRecoveredDailyTaskInfo task)
        {
            var tasks = weekly ? homeFeatureConfig.WeeklyTasks : homeFeatureConfig.DailyTasks;
            if (taskIndex >= 0 && taskIndex < tasks.Count)
            {
                task = tasks[taskIndex];
                return task != null;
            }
            task = null;
            return false;
        }

        private void ShowRecoveredRewardedAd(string placement, Action<bool> completed)
        {
            adService.ShowRewardedAd(placement, delegate(bool success, string message)
            {
                SetStatus(message);
                if (completed != null)
                {
                    completed(success);
                }
            });
        }

        internal bool IsRecoveredRewardedAdReady(string placement)
        {
            return adService.IsRewardedAdReady(placement);
        }

        private static BusGoRecoveredDailyTaskType GetTaskTypeForRecoveredProp(BusGoRecoveredPropType propType)
        {
            switch (propType)
            {
                case BusGoRecoveredPropType.SortCar:
                    return BusGoRecoveredDailyTaskType.SortCar;
                case BusGoRecoveredPropType.SortPassenger:
                    return BusGoRecoveredDailyTaskType.SortPassenger;
                case BusGoRecoveredPropType.Vip:
                    return BusGoRecoveredDailyTaskType.Helicopter;
                default:
                    return BusGoRecoveredDailyTaskType.Passenger;
            }
        }

        private static string FormatTimeSpan(TimeSpan time)
        {
            if (time <= TimeSpan.Zero)
            {
                return "0m";
            }
            if (time.TotalHours >= 1d)
            {
                return Mathf.CeilToInt((float)time.TotalHours).ToString(CultureInfo.InvariantCulture) + "h";
            }
            return Mathf.CeilToInt((float)time.TotalMinutes).ToString(CultureInfo.InvariantCulture) + "m";
        }

        public void AddRecoveredCoins(int amount, string source)
        {
            if (amount <= 0)
            {
                return;
            }

            recoveredCoinBalance += amount;
            if (!string.IsNullOrEmpty(source))
            {
                SetStatus("Recovered coins +" + amount.ToString(CultureInfo.InvariantCulture) + " from " + source + ".");
            }
            RefreshStoreUi();
        }

        public bool TrySpendRecoveredCoins(int amount, string source)
        {
            if (amount <= 0)
            {
                return true;
            }

            if (recoveredCoinBalance < amount)
            {
                SetStatus("Recovered coin balance is too low for " + source + ": need " + amount.ToString(CultureInfo.InvariantCulture) + ", have " + recoveredCoinBalance.ToString(CultureInfo.InvariantCulture) + ".");
                return false;
            }

            recoveredCoinBalance -= amount;
            if (!string.IsNullOrEmpty(source))
            {
                SetStatus("Recovered coins -" + amount.ToString(CultureInfo.InvariantCulture) + " for " + source + ".");
            }
            RefreshStoreUi();
            return true;
        }

        public void GrantRecoveredRewardItem(int originalRewardProp, int amount, string source)
        {
            if (amount <= 0)
            {
                return;
            }

            if (originalRewardProp == (int)BusGoRecoveredRewardProp.Coins)
            {
                AddRecoveredCoins(amount, source);
                return;
            }

            BusGoRecoveredPropType propType;
            if (TryMapOriginalRewardProp(originalRewardProp, out propType))
            {
                propInventory.Add(propType, amount);
                if (!string.IsNullOrEmpty(source))
                {
                    SetStatus("Recovered prop +" + amount.ToString(CultureInfo.InvariantCulture) + " " + propType + " from " + source + ".");
                }
                RefreshStoreUi();
            }
        }

        private static bool TryMapOriginalRewardProp(int originalRewardProp, out BusGoRecoveredPropType propType)
        {
            switch ((BusGoRecoveredRewardProp)originalRewardProp)
            {
                case BusGoRecoveredRewardProp.Rearrange:
                    propType = BusGoRecoveredPropType.SortCar;
                    return true;
                case BusGoRecoveredRewardProp.Sort:
                    propType = BusGoRecoveredPropType.SortPassenger;
                    return true;
                case BusGoRecoveredRewardProp.Vip:
                    propType = BusGoRecoveredPropType.Vip;
                    return true;
                default:
                    propType = BusGoRecoveredPropType.SortCar;
                    return false;
            }
        }

        private void ApplyRecoveredPurchaseReward(BusGoRecoveredPurchaseProduct product)
        {
            if (product == null)
            {
                return;
            }

            AddRecoveredCoins(Mathf.Max(0, product.Coin), "ConfIap:" + product.Type);
            propInventory.Add(BusGoRecoveredPropType.Vip, product.Helicopter);
            propInventory.Add(BusGoRecoveredPropType.SortCar, product.SortCar);
            propInventory.Add(BusGoRecoveredPropType.SortPassenger, product.SortPassenger);
            if (product.Type == BusGoRecoveredPurchaseProductType.RemoveAd || product.Type == BusGoRecoveredPurchaseProductType.RemoveAdOld || product.Type == BusGoRecoveredPurchaseProductType.AdPack)
            {
                recoveredAdsRemoved = true;
            }
            ApplyRecoveredVipPass(product.Type);
            RefreshHomeFeatureUi();
        }

        private void ApplyRecoveredVipPass(BusGoRecoveredPurchaseProductType productType)
        {
            var days = 0;
            switch (productType)
            {
                case BusGoRecoveredPurchaseProductType.Vip1:
                    days = 3;
                    break;
                case BusGoRecoveredPurchaseProductType.Vip2:
                    days = 7;
                    break;
                case BusGoRecoveredPurchaseProductType.Vip3:
                    days = 15;
                    break;
            }

            if (days <= 0)
            {
                return;
            }

            var now = DateTime.Now;
            var start = recoveredVipPassUntil > now ? recoveredVipPassUntil : now;
            recoveredVipPassUntil = start.AddDays(days);
        }

        private void EnsurePurchaseCatalog()
        {
            if (purchaseCatalog != null && purchaseCatalog.Count > 0)
            {
                return;
            }

            var path = Path.Combine(Application.dataPath, "1_Res/Addr/Config/ConfIap.asset");
            purchaseCatalog = File.Exists(path) ? BusGoRecoveredPurchaseCatalog.Parse(File.ReadAllText(path)) : BusGoRecoveredPurchaseCatalog.Empty;
        }

        public float GetVehicleTravelDuration(Vector3 start, Vector3 end, float fallback)
        {
            if (animData.VehicleToParkingSpeed <= 0.01f)
            {
                return Mathf.Max(0.01f, fallback);
            }

            return Mathf.Max(0.08f, Vector3.Distance(start, end) / animData.VehicleToParkingSpeed);
        }

        public void OnLevelCompleted()
        {
            PlaySound(winClip);
            RecordRecoveredHomeTaskProgress(BusGoRecoveredDailyTaskType.Win, 1);
            RecordRecoveredPrizeWheelProgress(1);
            EnsureUi();
            ui.ShowWellDone();
        }

        public void OnLevelFailed(bool sortPassengerFail)
        {
            PlaySound(failedClip);
            EnsureUi();
            if (sortPassengerFail)
            {
                ui.ShowFailSortPassenger();
            }
            else
            {
                ui.ShowFailAddPark();
            }
        }

        public Coroutine Run(IEnumerator routine)
        {
            if (!Application.isPlaying)
            {
                return null;
            }

            return StartCoroutine(routine);
        }

        public void StopRunning(Coroutine routine)
        {
            if (routine != null)
            {
                StopCoroutine(routine);
            }
        }

        public void PlaySound(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }

            EnsureAudio();
            sfxSource.PlayOneShot(clip);
        }

        internal void PlayVehicleMoveSound()
        {
            PlaySound(vehicleMoveClip);
        }

        internal void PlayCarEnterSound()
        {
            PlaySound(carEnterClip);
        }

        internal void PlayGetInTheCarSound()
        {
            PlaySound(getInTheCarClip);
        }

        internal void PlayVehicleFullSound()
        {
            PlaySound(vehicleFullClip);
        }

        internal void PlayVehicleAwaySound()
        {
            PlaySound(vehicleAwayClip);
        }

        internal void PlayCrashSound()
        {
            PlaySound(crashClip);
        }

        internal GameObject ExhaustEffectPrefab { get { return exhaustEffectPrefab; } }
        internal GameObject BoardingExhaustEffectPrefab { get { return boardingExhaustEffectPrefab; } }
        internal GameObject RoleBoardingEffectPrefab { get { return roleBoardingEffectPrefab; } }
        internal GameObject VipParkingEffectPrefab { get { return vipParkingEffectPrefab; } }
        internal GameObject CollideEffectPrefab { get { return collideEffectPrefab; } }
        internal GameObject BlindRefreshEffectPrefab { get { return blindRefreshEffectPrefab; } }
        internal GameObject[] EmojiPrefabs { get { return ResolveEmojiPrefabs(); } }

        private GameObject[] ResolveEmojiPrefabs()
        {
#if UNITY_EDITOR
            var names = new[]
            {
                "Happy",
                "Laugh",
                "Loving",
                "Proud",
                "Sad",
                "Cry",
                "Angry",
                "Anger"
            };

            if (emojiPrefabs == null || emojiPrefabs.Length != names.Length || !HasAllNamedPrefabs(emojiPrefabs, names))
            {
                var recovered = new GameObject[names.Length];
                for (var i = 0; i < names.Length; i++)
                {
                    recovered[i] = FindEmojiPrefab(emojiPrefabs, names[i]) ??
                        AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/Game/Emoji/" + names[i] + ".prefab");
                }
                emojiPrefabs = recovered;
            }
#endif
            return emojiPrefabs;
        }

        private static bool HasAnyPrefab(GameObject[] prefabs)
        {
            if (prefabs == null)
            {
                return false;
            }

            for (var i = 0; i < prefabs.Length; i++)
            {
                if (prefabs[i] != null)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasAllNamedPrefabs(GameObject[] prefabs, string[] names)
        {
            if (prefabs == null || names == null || prefabs.Length < names.Length)
            {
                return false;
            }

            for (var i = 0; i < names.Length; i++)
            {
                if (FindEmojiPrefab(prefabs, names[i]) == null)
                {
                    return false;
                }
            }

            return true;
        }

        private static GameObject FindEmojiPrefab(GameObject[] prefabs, string name)
        {
            if (prefabs == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            for (var i = 0; i < prefabs.Length; i++)
            {
                if (prefabs[i] != null && string.Equals(prefabs[i].name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return prefabs[i];
                }
            }

            return null;
        }

        public void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }

            Debug.Log(message);
        }

        private void EnsureSceneAnchor()
        {
            if (sceneAnchor != null)
            {
                return;
            }

            if (sceneAnchorPrefab == null)
            {
                sceneAnchor = new GameObject("SceneAnchor_MissingRecoveredPrefab");
                sceneAnchor.transform.SetParent(transform, false);
                return;
            }

            sceneAnchor = BusGoRecoveredPrefabUtility.Instantiate(sceneAnchorPrefab, transform);
            sceneAnchor.name = "SceneAnchor_OriginalFlow";
            sceneAnchor.SetActive(true);
            EnsureRecoveredSceneDetails();
            BusGoRecoveredPrefabUtility.PlayAnimations(sceneAnchor);
        }

        private void EnsureRecoveredSceneDetails()
        {
            if (sceneAnchor == null
                || signPrefab == null
                || BusGoRecoveredPrefabUtility.FindChildByName(sceneAnchor.transform, "Sign") != null
                || BusGoRecoveredPrefabUtility.FindChildByName(sceneAnchor.transform, "Sign_RecoveredOriginal") != null)
            {
                return;
            }

            var sign = BusGoRecoveredPrefabUtility.Instantiate(signPrefab, sceneAnchor.transform);
            if (sign == null)
            {
                return;
            }

            sign.name = "Sign";
            sign.transform.localPosition = Vector3.zero;
            sign.transform.localRotation = Quaternion.identity;
            sign.transform.localScale = Vector3.one;
            BusGoRecoveredPrefabUtility.PlayAnimations(sign);
        }

        internal void PlayRoleBoardingEffect(Vector3 position, Quaternion rotation)
        {
            PlayOneShotEffect(roleBoardingEffectPrefab, position, rotation, sceneAnchor == null ? transform : sceneAnchor.transform, 1f);
        }

        internal void PlayVipParkingEffect(Vector3 position, Quaternion rotation)
        {
            PlayOneShotEffect(vipParkingEffectPrefab, position, rotation, sceneAnchor == null ? transform : sceneAnchor.transform, 1.2f);
        }

        internal void PlayOneShotEffect(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent, float fallbackLifetime)
        {
            if (prefab == null)
            {
                return;
            }

            var effect = BusGoRecoveredPrefabUtility.Instantiate(prefab, parent);
            if (effect == null)
            {
                return;
            }

            effect.name = "RecoveredOneShot_" + prefab.name;
            effect.transform.position = position;
            effect.transform.rotation = rotation;
            effect.transform.localScale = Vector3.one;
            var lifetime = BusGoRecoveredPrefabUtility.ActivateAndPlayEffect(effect, fallbackLifetime);
            Run(DestroyRecoveredOneShotEffect(effect, lifetime));
        }

        private IEnumerator DestroyRecoveredOneShotEffect(GameObject effect, float lifetime)
        {
            yield return new WaitForSeconds(Mathf.Max(0.05f, lifetime));
            if (effect != null)
            {
                BusGoRecoveredPrefabUtility.DestroyRuntimeObject(effect);
            }
        }

        private void EnsureUi()
        {
            if (ui == null)
            {
                ui = new BusGoRecoveredUiController(
                    this,
                    ResolveUiRootPrefab(),
                    ResolveHomeBackgroundPrefab(),
                    uiLoginPrefab,
                    uiGamePrefab,
                    uiWellDonePrefab,
                    uiFailPrefab,
                    uiFailAddParkPrefab,
                    uiFailSortPassengerPrefab,
                    uiSettingPrefab,
                    uiSettingInGamePrefab,
                    uiLanguagePrefab,
                    uiPrivacyPrefab,
                    uiUserRightPrefab,
                    uiFeedbackPrefab,
                    uiExitPrefab,
                    uiReplayPrefab,
                    uiGamePropPrefab,
                    uiStorePrefab,
                    uiRemoveAdPrefab,
                    uiAdPackPrefab,
                    uiCheerPackPrefab,
                    uiStarterPackPrefab,
                    uiThreeForOnePackPrefab,
                    uiThreeForOnePrefab,
                    uiDailyBonusPrefab,
                    uiDailyRewardPrefab,
                    uiDailyTaskPrefab,
                    uiPrizeWheelPrefab,
                    ResolveUiRewardPrefab(),
                    ResolveUiRewardChestPrefab(),
                    ResolveFlyPropPrefab(),
                    uiCollectionPrefab,
                    uiGuideGaragePrefab,
                    uiGuideBlindPrefab,
                    uiGuideConveyPrefab);
            }

            ui.Ensure();
            RefreshMenuVisibility();
        }

        private GameObject ResolveUiRootPrefab()
        {
#if UNITY_EDITOR
            if (uiRootPrefab == null || !LooksLikeRecoveredUiRoot(uiRootPrefab))
            {
                uiRootPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/UI/Root/UIRoot.prefab");
            }
#endif
            return uiRootPrefab;
        }

        private static bool LooksLikeRecoveredUiRoot(GameObject root)
        {
            return root != null
                && root.transform.Find("Bg") != null
                && root.transform.Find("Main") != null
                && root.transform.Find("Middle") != null
                && root.GetComponentsInChildren<Canvas>(true).Length > 0;
        }

        private GameObject ResolveHomeBackgroundPrefab()
        {
#if UNITY_EDITOR
            if (uiHomeBgPrefab == null)
            {
                uiHomeBgPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/UI/Festival/Normal/Bg0.prefab");
            }
#endif
            return uiHomeBgPrefab;
        }

        private GameObject ResolveUiRewardPrefab()
        {
#if UNITY_EDITOR
            if (uiRewardPrefab == null)
            {
                uiRewardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/UI/DailyBonus/UIReward.prefab");
            }
#endif
            return uiRewardPrefab;
        }

        private GameObject ResolveUiRewardChestPrefab()
        {
#if UNITY_EDITOR
            if (uiRewardChestPrefab == null)
            {
                uiRewardChestPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/UI/DailyBonus/UIRewardChest.prefab");
            }
#endif
            return uiRewardChestPrefab;
        }

        private GameObject ResolveFlyPropPrefab()
        {
#if UNITY_EDITOR
            if (flyPropPrefab == null)
            {
                flyPropPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameObject/FlyProp.prefab");
            }
#endif
            return flyPropPrefab;
        }

        internal Sprite ResolveRecoveredRewardSprite(int originalRewardProp)
        {
            switch ((BusGoRecoveredRewardProp)originalRewardProp)
            {
                case BusGoRecoveredRewardProp.Coins:
                    return ResolveRewardSprite(ref rewardCoinSprite, "Assets/Sprite/Icon_coin.asset", "Assets/Sprite/Coins.asset");
                case BusGoRecoveredRewardProp.Rearrange:
                    return ResolveRewardSprite(ref rewardRearrangeSprite, "Assets/Sprite/Rearrange.asset", null);
                case BusGoRecoveredRewardProp.Sort:
                    return ResolveRewardSprite(ref rewardSortSprite, "Assets/Sprite/Sort.asset", null);
                case BusGoRecoveredRewardProp.Vip:
                    return ResolveRewardSprite(ref rewardVipSprite, "Assets/Sprite/Vip.asset", null);
                default:
                    return null;
            }
        }

        private static Sprite ResolveRewardSprite(ref Sprite cache, string primaryPath, string fallbackPath)
        {
#if UNITY_EDITOR
            if (cache == null && !string.IsNullOrEmpty(primaryPath))
            {
                cache = AssetDatabase.LoadAssetAtPath<Sprite>(primaryPath);
            }
            if (cache == null && !string.IsNullOrEmpty(fallbackPath))
            {
                cache = AssetDatabase.LoadAssetAtPath<Sprite>(fallbackPath);
            }
#endif
            return cache;
        }

        private void RefreshMenuVisibility()
        {
            if (ui == null)
            {
                return;
            }

            if (showLoginMenu)
            {
                ui.SetLoginVisible(!gameplayStarted);
                ui.SetGameVisible(gameplayStarted);
                ui.SetHomeBackgroundVisible(!gameplayStarted);
            }
            else
            {
                ui.SetLoginVisible(false);
                ui.SetGameVisible(true);
                ui.SetHomeBackgroundVisible(false);
            }
        }

        private void EnsureAnimData()
        {
            animData = BusGoRecoveredSceneAnimData.Load(ResolveProjectPath(sceneAnimDataPath));
        }

        private void EnsurePalette()
        {
            if (palette == null)
            {
                palette = BusGoRecoveredColorPalette.Load(ResolveProjectPath(vehicleMatDataPath));
            }
        }

        private void EnsurePassengerGeneratorConfig()
        {
            passengerGeneratorConfig = BusGoRecoveredPassengerGeneratorConfig.Load(ResolveProjectPath(passengerGeneratorConfigPath));
        }

        private void EnsureAudio()
        {
            if (musicSource == null)
            {
                var musicObject = new GameObject("OriginalFlowAudioMusic");
                musicObject.transform.SetParent(transform, false);
                musicSource = musicObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
                musicSource.clip = musicClip;
                if (musicClip != null && Application.isPlaying)
                {
                    musicSource.Play();
                }
            }

            if (sfxSource == null)
            {
                var sfxObject = new GameObject("OriginalFlowAudioSfx");
                sfxObject.transform.SetParent(transform, false);
                sfxSource = sfxObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
        }

        private void EnsureSingleAudioListener()
        {
            var listeners = FindObjectsOfType<AudioListener>(true);
            AudioListener keeper = null;
            var main = ResolveSceneCamera();
            if (main != null)
            {
                keeper = main.GetComponent<AudioListener>();
                if (keeper == null)
                {
                    keeper = main.gameObject.AddComponent<AudioListener>();
                }
            }

            if (keeper == null)
            {
                var camera = FindObjectOfType<Camera>();
                if (camera != null)
                {
                    keeper = camera.GetComponent<AudioListener>();
                    if (keeper == null)
                    {
                        keeper = camera.gameObject.AddComponent<AudioListener>();
                    }
                }
            }

            if (keeper == null)
            {
                keeper = gameObject.GetComponent<AudioListener>();
                if (keeper == null)
                {
                    keeper = gameObject.AddComponent<AudioListener>();
                }
            }

            keeper.enabled = true;
            for (var i = 0; i < listeners.Length; i++)
            {
                if (listeners[i] != null && listeners[i] != keeper)
                {
                    BusGoRecoveredPrefabUtility.DestroyRuntimeComponent(listeners[i]);
                }
            }
        }

        private Camera ResolveSceneCamera()
        {
            var main = Camera.main;
            if (main != null)
            {
                return main;
            }

            return FindObjectOfType<Camera>();
        }

        private static void EnsureSingleEventSystem()
        {
            var systems = FindObjectsOfType<EventSystem>(true);
            EventSystem keeper = EventSystem.current;
            if (keeper == null)
            {
                for (var i = 0; i < systems.Length; i++)
                {
                    if (systems[i] != null)
                    {
                        keeper = systems[i];
                        break;
                    }
                }
            }

            if (keeper == null)
            {
                var eventObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                keeper = eventObject.GetComponent<EventSystem>();
            }

            keeper.gameObject.SetActive(true);
            if (keeper.GetComponent<BaseInputModule>() == null)
            {
                keeper.gameObject.AddComponent<StandaloneInputModule>();
            }

            for (var i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null && systems[i] != keeper)
                {
                    BusGoRecoveredPrefabUtility.DestroyRuntimeObject(systems[i].gameObject);
                }
            }
        }

        private void EnsureRecoveredEnvironment()
        {
            if (environmentLoadRequested || string.IsNullOrEmpty(environmentSceneName) || !Application.isPlaying)
            {
                return;
            }

            environmentLoadRequested = true;
            var loaded = SceneManager.GetSceneByName(environmentSceneName);
            if (loaded.IsValid() && loaded.isLoaded)
            {
                ActivateRecoveredEnvironmentScene(loaded);
                return;
            }

            if (Application.CanStreamedLevelBeLoaded(environmentSceneName))
            {
                SceneManager.sceneLoaded -= OnRecoveredEnvironmentSceneLoaded;
                SceneManager.sceneLoaded += OnRecoveredEnvironmentSceneLoaded;
                SceneManager.LoadScene(environmentSceneName, LoadSceneMode.Additive);
            }
        }

        private void OnRecoveredEnvironmentSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != environmentSceneName)
            {
                return;
            }

            SceneManager.sceneLoaded -= OnRecoveredEnvironmentSceneLoaded;
            ActivateRecoveredEnvironmentScene(scene);
        }

        private void ActivateRecoveredEnvironmentScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded || environmentSceneActivated)
            {
                return;
            }

            environmentSceneActivated = true;
            SceneManager.SetActiveScene(scene);
            ApplyRecoveredEnvironmentRenderSettings();
        }

        private static void ApplyRecoveredEnvironmentRenderSettings()
        {
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.59607846f, 0.74509805f, 0.81960785f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.62352943f, 0.47843137f, 0.6117647f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.8509804f, 0.7019608f, 0.5882353f, 1f);
            RenderSettings.ambientIntensity = 1.3f;
            DynamicGI.UpdateEnvironment();
        }

        private string ResolveLevelPath(int level)
        {
            var name = level.ToString(CultureInfo.InvariantCulture) + ".asset";
            return ResolveProjectPath(Path.Combine(levelDataFolder, name));
        }

        private static string ResolveProjectPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            if (Path.IsPathRooted(path))
            {
                return path;
            }

            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.Combine(projectRoot, path.Replace('/', Path.DirectorySeparatorChar));
        }
    }

    public enum BusGoRecoveredPropType
    {
        SortCar,
        SortPassenger,
        Vip
    }

    public enum BusGoRecoveredPropUseChannel
    {
        None = 0,
        Coin = 1,
        Ad = 2,
        Stock = 3,
        Purchase = 4
    }

    public enum BusGoRecoveredRewardProp
    {
        Coins = 0,
        Rearrange = 1,
        Sort = 2,
        Vip = 3,
        Max = 4
    }

    internal enum BusGoRecoveredGuideType
    {
        Garage,
        Blind,
        Convey
    }

    internal sealed class BusGoRecoveredPropInventory
    {
        private readonly Dictionary<BusGoRecoveredPropType, int> stock = new Dictionary<BusGoRecoveredPropType, int>
        {
            { BusGoRecoveredPropType.SortCar, 3 },
            { BusGoRecoveredPropType.SortPassenger, 3 },
            { BusGoRecoveredPropType.Vip, 3 }
        };

        public int GetCount(BusGoRecoveredPropType propType)
        {
            int count;
            return stock.TryGetValue(propType, out count) ? count : 0;
        }

        public bool TryConsume(BusGoRecoveredPropType propType, out BusGoRecoveredPropUseChannel channel)
        {
            var count = GetCount(propType);
            if (count <= 0)
            {
                channel = BusGoRecoveredPropUseChannel.None;
                return false;
            }

            stock[propType] = count - 1;
            channel = BusGoRecoveredPropUseChannel.Stock;
            return true;
        }

        public void Restore(BusGoRecoveredPropType propType)
        {
            stock[propType] = GetCount(propType) + 1;
        }

        public void Add(BusGoRecoveredPropType propType, int amount)
        {
            if (amount <= 0)
            {
                return;
            }
            stock[propType] = GetCount(propType) + amount;
        }

        public void SetCount(BusGoRecoveredPropType propType, int amount)
        {
            stock[propType] = Mathf.Max(0, amount);
        }
    }

    public enum BusGoRecoveredPurchaseProductType
    {
        RemoveAd = 0,
        RemoveAdOld = 1,
        AdPack = 2,
        StarterPack = 3,
        SimplePack1 = 4,
        SimplePack2 = 5,
        SimplePack3 = 6,
        SimplePack4 = 7,
        SimplePack5 = 8,
        Vip1 = 9,
        Vip2 = 10,
        Vip3 = 11,
        Coin1 = 12,
        Coin2 = 13,
        Coin3 = 14,
        Coin4 = 15,
        Coin5 = 16,
        Coin6 = 17,
        CheerPack = 18,
        RevivePack = 19,
        BoosterPackScroll = 20,
        BoosterPackPop = 21,
        TfoPack1 = 22,
        TfoPack2 = 23,
        TfoPack3 = 24,
        TfoPackSale = 25,
        TfoPackOrigin = 26,
        SuperPack = 27,
        BonusPack = 28,
        ThemePack = 29,
        HalloweenPack = 30,
        ThanksgivingPack1 = 31,
        ThanksgivingPack2 = 32,
        ThanksgivingPack3 = 33,
        ThanksgivingPackAll = 34,
        ChristmasPack1 = 35,
        ChristmasPack2 = 36,
        ChristmasPack3 = 37,
        ChristmasPackSale = 38
    }

    public sealed class BusGoRecoveredPurchaseProduct
    {
        public string ProductId;
        public int Coin;
        public int Helicopter;
        public int SortCar;
        public int SortPassenger;
        public string Price;
        public BusGoRecoveredPurchaseProductType Type;

        public string RewardSummary
        {
            get
            {
                return string.Format(CultureInfo.InvariantCulture, "coin={0}, helicopter={1}, sortCar={2}, sortPassenger={3}", Coin, Helicopter, SortCar, SortPassenger);
            }
        }
    }

    internal sealed class BusGoRecoveredPurchaseCatalog
    {
        public static readonly BusGoRecoveredPurchaseCatalog Empty = new BusGoRecoveredPurchaseCatalog(new List<BusGoRecoveredPurchaseProduct>());
        private readonly Dictionary<BusGoRecoveredPurchaseProductType, BusGoRecoveredPurchaseProduct> byType = new Dictionary<BusGoRecoveredPurchaseProductType, BusGoRecoveredPurchaseProduct>();
        private readonly Dictionary<string, BusGoRecoveredPurchaseProduct> byId = new Dictionary<string, BusGoRecoveredPurchaseProduct>(StringComparer.Ordinal);

        private BusGoRecoveredPurchaseCatalog(List<BusGoRecoveredPurchaseProduct> products)
        {
            if (products == null)
            {
                return;
            }
            for (var i = 0; i < products.Count; i++)
            {
                var product = products[i];
                if (product == null)
                {
                    continue;
                }
                byType[product.Type] = product;
                if (!string.IsNullOrEmpty(product.ProductId))
                {
                    byId[product.ProductId] = product;
                }
            }
        }

        public int Count { get { return byType.Count; } }

        public IEnumerable<BusGoRecoveredPurchaseProduct> Products { get { return byType.Values; } }

        public bool TryGetProduct(BusGoRecoveredPurchaseProductType type, out BusGoRecoveredPurchaseProduct product)
        {
            return byType.TryGetValue(type, out product);
        }

        public bool TryGetProduct(string productId, out BusGoRecoveredPurchaseProduct product)
        {
            product = null;
            return !string.IsNullOrEmpty(productId) && byId.TryGetValue(productId, out product);
        }

        public static BusGoRecoveredPurchaseCatalog Parse(string yaml)
        {
            if (string.IsNullOrEmpty(yaml))
            {
                return Empty;
            }

            var products = new List<BusGoRecoveredPurchaseProduct>();
            BusGoRecoveredPurchaseProduct current = null;
            using (var reader = new StringReader(yaml))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var trimmed = line.Trim();
                    if (trimmed.StartsWith("- productId:", StringComparison.Ordinal))
                    {
                        current = new BusGoRecoveredPurchaseProduct();
                        current.ProductId = ReadStringValue(trimmed, "- productId:");
                        products.Add(current);
                        continue;
                    }
                    if (current == null)
                    {
                        continue;
                    }

                    if (trimmed.StartsWith("coin:", StringComparison.Ordinal))
                    {
                        current.Coin = ReadIntValue(trimmed, "coin:");
                    }
                    else if (trimmed.StartsWith("helicopter:", StringComparison.Ordinal))
                    {
                        current.Helicopter = ReadIntValue(trimmed, "helicopter:");
                    }
                    else if (trimmed.StartsWith("sortCar:", StringComparison.Ordinal))
                    {
                        current.SortCar = ReadIntValue(trimmed, "sortCar:");
                    }
                    else if (trimmed.StartsWith("sortPassenger:", StringComparison.Ordinal))
                    {
                        current.SortPassenger = ReadIntValue(trimmed, "sortPassenger:");
                    }
                    else if (trimmed.StartsWith("price:", StringComparison.Ordinal))
                    {
                        current.Price = ReadStringValue(trimmed, "price:");
                    }
                    else if (trimmed.StartsWith("type:", StringComparison.Ordinal))
                    {
                        current.Type = (BusGoRecoveredPurchaseProductType)Mathf.Clamp(ReadIntValue(trimmed, "type:"), 0, 38);
                    }
                }
            }

            return new BusGoRecoveredPurchaseCatalog(products);
        }

        public static bool TryResolveProductTypeFromHierarchy(string hierarchyName, out BusGoRecoveredPurchaseProductType type)
        {
            type = BusGoRecoveredPurchaseProductType.StarterPack;
            if (string.IsNullOrEmpty(hierarchyName))
            {
                return false;
            }

            var name = hierarchyName.Replace(" ", string.Empty).Replace("_", string.Empty).Replace("-", string.Empty).ToLowerInvariant();
            if (name.Contains("removead") || name.Contains("noad"))
            {
                type = BusGoRecoveredPurchaseProductType.RemoveAd;
                return true;
            }
            if (name.Contains("adpack"))
            {
                type = BusGoRecoveredPurchaseProductType.AdPack;
                return true;
            }
            if (name.Contains("cheer"))
            {
                type = BusGoRecoveredPurchaseProductType.CheerPack;
                return true;
            }
            if (name.Contains("starter"))
            {
                type = BusGoRecoveredPurchaseProductType.StarterPack;
                return true;
            }
            if (name.Contains("standard"))
            {
                type = BusGoRecoveredPurchaseProductType.SimplePack1;
                return true;
            }
            if (name.Contains("racing"))
            {
                type = BusGoRecoveredPurchaseProductType.SimplePack2;
                return true;
            }
            if (name.Contains("superior"))
            {
                type = BusGoRecoveredPurchaseProductType.SimplePack3;
                return true;
            }
            if (name.Contains("master"))
            {
                type = BusGoRecoveredPurchaseProductType.SimplePack4;
                return true;
            }
            if (name.Contains("mega"))
            {
                type = BusGoRecoveredPurchaseProductType.SimplePack5;
                return true;
            }
            if (name.Contains("subscription1") || name.Contains("subscription3day") || name.Contains("subscription3go") || name.Contains("vip1") || name.Contains("scrollvip1"))
            {
                type = BusGoRecoveredPurchaseProductType.Vip1;
                return true;
            }
            if (name.Contains("subscription2") || name.Contains("subscription7") || name.Contains("subscription7go") || name.Contains("vip2") || name.Contains("scrollvip2"))
            {
                type = BusGoRecoveredPurchaseProductType.Vip2;
                return true;
            }
            if (name.Contains("subscription3") || name.Contains("subscription15") || name.Contains("subscription15go") || name.Contains("vip3") || name.Contains("scrollvip3"))
            {
                type = BusGoRecoveredPurchaseProductType.Vip3;
                return true;
            }
            if (name.Contains("revive"))
            {
                type = BusGoRecoveredPurchaseProductType.RevivePack;
                return true;
            }
            if (name.Contains("booster"))
            {
                type = BusGoRecoveredPurchaseProductType.BoosterPackScroll;
                return true;
            }
            if (name.Contains("superpack"))
            {
                type = BusGoRecoveredPurchaseProductType.SuperPack;
                return true;
            }
            if (name.Contains("bonus"))
            {
                type = BusGoRecoveredPurchaseProductType.BonusPack;
                return true;
            }
            if (name.Contains("tfo") || name.Contains("threeforone"))
            {
                type = BusGoRecoveredPurchaseProductType.TfoPackSale;
                return true;
            }
            if (name.Contains("coinitem") || name.Contains("/coin"))
            {
                type = ResolveCoinProductType(name);
                return true;
            }

            return false;
        }

        private static BusGoRecoveredPurchaseProductType ResolveCoinProductType(string name)
        {
            if (name.Contains("coinitem6") || name.Contains("coin6"))
            {
                return BusGoRecoveredPurchaseProductType.Coin6;
            }
            if (name.Contains("coinitem5") || name.Contains("coin5"))
            {
                return BusGoRecoveredPurchaseProductType.Coin5;
            }
            if (name.Contains("coinitem4") || name.Contains("coin4"))
            {
                return BusGoRecoveredPurchaseProductType.Coin4;
            }
            if (name.Contains("coinitem3") || name.Contains("coin3"))
            {
                return BusGoRecoveredPurchaseProductType.Coin3;
            }
            if (name.Contains("coinitem2") || name.Contains("coin2"))
            {
                return BusGoRecoveredPurchaseProductType.Coin2;
            }
            return BusGoRecoveredPurchaseProductType.Coin1;
        }

        private static int ReadIntValue(string line, string key)
        {
            int value;
            return int.TryParse(ReadStringValue(line, key), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : 0;
        }

        private static string ReadStringValue(string line, string key)
        {
            if (string.IsNullOrEmpty(line) || string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }
            return line.Substring(Mathf.Min(line.Length, key.Length)).Trim().Trim('"');
        }
    }

    internal interface IBusGoRecoveredPurchaseSdk
    {
        void Purchase(BusGoRecoveredPurchaseProduct product, Action<bool, string> completed);
        void RestorePurchases(Action<bool, string> completed);
    }

    internal sealed class BusGoRecoveredNullPurchaseSdk : IBusGoRecoveredPurchaseSdk
    {
        public void Purchase(BusGoRecoveredPurchaseProduct product, Action<bool, string> completed)
        {
            if (completed != null)
            {
                var label = product == null ? "unknown" : product.ProductId + " (" + product.RewardSummary + ")";
                completed(true, "Null purchase SDK completed mock purchase: " + label + ".");
            }
        }

        public void RestorePurchases(Action<bool, string> completed)
        {
            if (completed != null)
            {
                completed(true, "Null purchase SDK completed mock restore.");
            }
        }
    }

    internal sealed class BusGoRecoveredPurchaseService
    {
        private readonly IBusGoRecoveredPurchaseSdk sdk;

        public BusGoRecoveredPurchaseService(IBusGoRecoveredPurchaseSdk purchaseSdk)
        {
            sdk = purchaseSdk;
        }

        public void Purchase(BusGoRecoveredPurchaseProduct product, Action<bool, string> completed)
        {
            if (sdk == null)
            {
                if (completed != null)
                {
                    completed(false, "Purchase SDK reference is empty; no transaction was started.");
                }
                return;
            }
            sdk.Purchase(product, completed);
        }

        public void RestorePurchases(Action<bool, string> completed)
        {
            if (sdk == null)
            {
                if (completed != null)
                {
                    completed(false, "Purchase SDK reference is empty; restore was skipped.");
                }
                return;
            }
            sdk.RestorePurchases(completed);
        }
    }

    internal sealed class BusGoRecoveredLevelSceneController
    {
        private readonly BusGoOriginalFlowController app;
        private readonly BusGoRecoveredParkingManager parkingManager;
        private readonly BusGoRecoveredVehicleManager vehicleManager;
        private readonly BusGoRecoveredRoleManager roleManager;
        private readonly BusGoRecoveredHelicopterManager helicopterManager;
        private BusGoRecoveredUiController ui;
        private GameObject sceneAnchor;
        private BusGoRecoveredSceneAnimData animData;
        private bool levelEnded;
        private bool levelCompleted;
        private bool vipSelectionActive;
        private Coroutine pendingFailRoutine;
        private Coroutine seatEmojiRoutine;

        public BusGoRecoveredLevelSceneController(BusGoOriginalFlowController owner)
        {
            app = owner;
            parkingManager = new BusGoRecoveredParkingManager(owner);
            vehicleManager = new BusGoRecoveredVehicleManager(owner);
            roleManager = new BusGoRecoveredRoleManager(owner);
            helicopterManager = new BusGoRecoveredHelicopterManager(owner);
        }

        public bool IsLevelEnded { get { return levelEnded; } }
        public bool IsLevelCompleted { get { return levelCompleted; } }
        public int PassengerQueueCount { get { return roleManager.QueueCount; } }
        public int ActiveVehicleCount { get { return vehicleManager.ActiveVehicleCount; } }
        public int ParkedVehicleCount { get { return vehicleManager.ParkedVehicleCount; } }
        public int ClearedVehicleCount { get { return vehicleManager.ClearedVehicleCount; } }
        public int PendingVehicleCount { get { return vehicleManager.PendingVehicleCount; } }
        public int BlockedPendingVehicleCount { get { return vehicleManager.BlockedPendingVehicleCount; } }
        public int ActiveConveyorVehicleCount { get { return vehicleManager.ActiveConveyorVehicleCount; } }
        public int ActiveGarageVehicleCount { get { return vehicleManager.ActiveGarageVehicleCount; } }

        public int[] GetPassengerQueueColorSnapshot()
        {
            return roleManager.GetQueueColorSnapshot();
        }

        public List<BusGoRecoveredVehicleEntity> GetParkedVehiclesForPassengerRefresh()
        {
            return vehicleManager.GetParkedVehicles();
        }

        public bool DebugValidateSortCarRefreshPreservesVehicleData()
        {
            return vehicleManager.DebugValidateSortCarRefreshPreservesVehicleData();
        }

        public List<int> DebugBuildSortPassengerExpectedFront(int count)
        {
            return roleManager.DebugBuildPassengerRefreshTargets(count);
        }

        public bool DebugApplySortPassengerImmediate()
        {
            return roleManager.DebugApplyPassengerRefreshImmediate();
        }

        public bool DebugBindNextConveyorVehicle()
        {
            return vehicleManager.DebugBindNextConveyorVehicle();
        }

        public bool DebugValidateConveyorDirection()
        {
            return vehicleManager.DebugValidateConveyorDirection();
        }

        public bool DebugValidateConveyorBlockedExit()
        {
            return vehicleManager.DebugValidateConveyorBlockedExit();
        }

        public bool DebugValidateConveyorVerticalRayExit()
        {
            return vehicleManager.DebugValidateConveyorVerticalRayExit();
        }

        public void CusStart(
            BusGoRecoveredUiController gameUi,
            GameObject anchor,
            GameObject rolePrefab,
            GameObject seatPrefab,
            GameObject carPrefab,
            GameObject miniBusPrefab,
            GameObject busPrefab,
            GameObject carProxyPrefab,
            GameObject miniBusProxyPrefab,
            GameObject busProxyPrefab,
            GameObject garagePrefab,
            GameObject conveyorPrefab,
            GameObject conveyorBeltItemPrefab,
            GameObject conveyorBeltPalletPrefab,
            GameObject helicopterPrefab,
            BusGoRecoveredSceneAnimData sceneAnimData,
            BusGoRecoveredColorPalette colorPalette,
            BusGoRecoveredPassengerGeneratorConfig passengerConfig)
        {
            ui = gameUi;
            sceneAnchor = anchor;
            animData = sceneAnimData;
            parkingManager.CusStart(this, sceneAnchor, animData);
            roleManager.CusStart(this, sceneAnchor, rolePrefab, animData, colorPalette, passengerConfig);
            vehicleManager.CusStart(this, sceneAnchor, carPrefab, miniBusPrefab, busPrefab, seatPrefab, carProxyPrefab, miniBusProxyPrefab, busProxyPrefab, garagePrefab, conveyorPrefab, conveyorBeltItemPrefab, conveyorBeltPalletPrefab, animData, colorPalette);
            helicopterManager.CusStart(this, sceneAnchor, helicopterPrefab, animData);
        }

        public void Initialize(BusGoLevelData level, int generation)
        {
            CancelPendingFailure();
            levelEnded = false;
            levelCompleted = false;
            vipSelectionActive = false;
            parkingManager.Initialize(false);
            vehicleManager.StartNewLevel(level, generation);
            roleManager.Initialize(level, vehicleManager.GetVehicleDataById());
            PlayStartAnim();
            TryPollBoarding();
            StartSeatEmojiLoop();
            TryShowRecoveredGuide(level);
        }

        public void PlayStartAnim()
        {
            vehicleManager.PlayStartAnim();
            roleManager.PlayStartAnim();
        }

        public void SelectVehicle(BusGoRecoveredVehicleEntity vehicle)
        {
            if (levelEnded || vehicle == null)
            {
                return;
            }

            if (vipSelectionActive)
            {
                TryMoveSelectedVehicleToVip(vehicle);
                return;
            }

            vehicleManager.ProcessVehicleRay(vehicle);
        }

        public int TryGetParkingPath(BusGoRecoveredVehicleEntity vehicle, out BusGoRecoveredParkingSlot slot, out List<Vector3> path)
        {
            slot = parkingManager.GetFirstFreeSlot();
            if (slot == null)
            {
                path = null;
                return -1;
            }

            path = parkingManager.GetEnterPath(slot.Index);
            return slot.Index;
        }

        public List<Vector3> GetParkingExitPath(int slotIndex)
        {
            return parkingManager.GetExitPath(slotIndex);
        }

        public Transform GetParkingCenterTrans(int slotIndex)
        {
            return parkingManager.GetCenterTrans(slotIndex);
        }

        public bool RequestBoarding(BusGoRecoveredRoleEntity role)
        {
            var vehicle = vehicleManager.FindParkedVehicleForColor(role.Color);
            if (vehicle == null)
            {
                return false;
            }

            vehicle.RequestBoarding(role);
            return true;
        }

        public bool CanBoardColor(int color)
        {
            return vehicleManager.FindParkedVehicleForColor(color) != null;
        }

        public bool RequestBoardingToVehicle(BusGoRecoveredVehicleEntity vehicle, BusGoRecoveredRoleEntity role)
        {
            if (vehicle == null || role == null || vehicle.Data == null || !vehicle.IsParked || vehicle.IsCleared || !vehicle.HasFreeSeat)
            {
                return false;
            }

            if (vehicle.Data.color != role.Color)
            {
                return false;
            }

            return vehicle.RequestBoarding(role);
        }

        public void TryPollBoarding()
        {
            roleManager.Polling();
        }

        public void OnVehicleArrived(BusGoRecoveredVehicleEntity vehicle)
        {
            vehicleManager.VehicleHasArrived(vehicle);
            if (vehicle != null && vehicle.ParkingSlotIndex < 0)
            {
                roleManager.RequestVipBoarding(vehicle);
                return;
            }
            roleManager.Polling();
        }

        public void OnVehicleFull(BusGoRecoveredVehicleEntity vehicle)
        {
            app.PlayVehicleFullSound();
            vehicleManager.LeaveParking(vehicle);
        }

        public void OnVehicleExit(BusGoRecoveredVehicleEntity vehicle)
        {
            var wasVip = vehicle != null && vehicle.ParkingSlotIndex < 0;
            parkingManager.Release(vehicle);
            vehicleManager.OnVehicleExit(vehicle);
            if (wasVip)
            {
                OnVehicleLeavedVipParking();
            }
            roleManager.Polling();
            CheckCompletion();
        }

        public void OnVehicleLeavedVipParking()
        {
            vipSelectionActive = false;
            parkingManager.HideVipParking();
            vehicleManager.ReqResumeAllConveyorBelt();
        }

        public void CheckCompletion()
        {
            if (levelEnded)
            {
                return;
            }

            if (roleManager.QueueCount == 0 && vehicleManager.AllVehiclesClearedOrBoarded())
            {
                CancelPendingFailure();
                GameCompleted(true);
                return;
            }

            if (HasResolutionInFlight())
            {
                CancelPendingFailure();
                return;
            }

            if (ShouldFailFromParkingState())
            {
                ScheduleFailure(false);
            }
            else
            {
                CancelPendingFailure();
            }
        }

        private bool HasResolutionInFlight()
        {
            return roleManager.HasActiveBoarding || vehicleManager.HasActiveVehicleResolution;
        }

        private bool ShouldFailFromParkingState()
        {
            return parkingManager.FreeSlotCount == 0
                && roleManager.QueueCount > 0
                && vehicleManager.FindParkedVehicleForColor(roleManager.PeekColor()) == null;
        }

        private void ScheduleFailure(bool sortPassengerFail)
        {
            if (pendingFailRoutine != null)
            {
                return;
            }

            pendingFailRoutine = app.Run(DelayedFailure(sortPassengerFail));
            if (pendingFailRoutine == null)
            {
                GameOver(sortPassengerFail);
            }
        }

        private IEnumerator DelayedFailure(bool sortPassengerFail)
        {
            yield return new WaitForSeconds(0.5f);
            pendingFailRoutine = null;
            if (!levelEnded && !HasResolutionInFlight() && ShouldFailFromParkingState())
            {
                GameOver(sortPassengerFail);
            }
        }

        public void GameCompleted(bool fromRuntime)
        {
            CancelPendingFailure();
            StopSeatEmojiLoop();
            levelEnded = true;
            levelCompleted = true;
            vipSelectionActive = false;
            ui.GameEnd();
            app.OnLevelCompleted();
        }

        public void GameOver(bool sortPassengerFail)
        {
            CancelPendingFailure();
            StopSeatEmojiLoop();
            levelEnded = true;
            levelCompleted = false;
            vipSelectionActive = false;
            app.OnLevelFailed(sortPassengerFail);
        }

        private void CancelPendingFailure()
        {
            if (pendingFailRoutine != null)
            {
                app.StopRunning(pendingFailRoutine);
                pendingFailRoutine = null;
            }
        }

        private void StartSeatEmojiLoop()
        {
            StopSeatEmojiLoop();
            if (app == null)
            {
                return;
            }

            seatEmojiRoutine = app.Run(SeatEmojiRoutine());
        }

        private void TryShowRecoveredGuide(BusGoLevelData level)
        {
            if (ui == null || level == null)
            {
                return;
            }

            if (level.conveyors.Count > 0)
            {
                ui.TryShowGuide(BusGoRecoveredGuideType.Convey);
                return;
            }
            if (level.garages.Count > 0)
            {
                ui.TryShowGuide(BusGoRecoveredGuideType.Garage);
                return;
            }
            if (HasBlindVehicle(level))
            {
                ui.TryShowGuide(BusGoRecoveredGuideType.Blind);
            }
        }

        private static bool HasBlindVehicle(BusGoLevelData level)
        {
            if (level == null)
            {
                return false;
            }

            if (HasBlindVehicle(level.vehicles))
            {
                return true;
            }
            for (var i = 0; i < level.garages.Count; i++)
            {
                if (HasBlindVehicle(level.garages[i].vehicles))
                {
                    return true;
                }
            }
            for (var i = 0; i < level.conveyors.Count; i++)
            {
                if (HasBlindVehicle(level.conveyors[i].vehicles))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasBlindVehicle(List<BusGoVehicleData> vehicles)
        {
            if (vehicles == null)
            {
                return false;
            }

            for (var i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i] != null && vehicles[i].usage == 1)
                {
                    return true;
                }
            }
            return false;
        }

        private void StopSeatEmojiLoop()
        {
            if (seatEmojiRoutine != null)
            {
                app.StopRunning(seatEmojiRoutine);
                seatEmojiRoutine = null;
            }
        }

        private IEnumerator SeatEmojiRoutine()
        {
            while (!levelEnded)
            {
                var min = Mathf.Max(0.1f, animData.EmojiRefreshIntervalMinMs * 0.001f);
                var max = Mathf.Max(min, animData.EmojiRefreshIntervalMaxMs * 0.001f);
                yield return new WaitForSeconds(UnityEngine.Random.Range(min, max));
                if (levelEnded)
                {
                    break;
                }

                var vehicle = vehicleManager.PickSeatEmojiVehicle();
                if (vehicle != null)
                {
                    yield return vehicle.ShowSeatEmoji(UnityEngine.Random.Range(0.85f, 1.25f));
                }
            }

            seatEmojiRoutine = null;
        }

        public void UnlockParking(int index)
        {
            parkingManager.UnlockParking(index);
            if (levelEnded && !levelCompleted)
            {
                levelEnded = false;
            }
            CheckCompletion();
        }

        public bool UnlockNextParkingSlot()
        {
            var slot = parkingManager.GetFirstLockedNormalSlot();
            if (slot == null)
            {
                return false;
            }

            UnlockParking(slot.Index);
            return true;
        }

        public bool RequestUseProp(BusGoRecoveredPropType propType, BusGoRecoveredPropUseChannel channel)
        {
            switch (propType)
            {
                case BusGoRecoveredPropType.SortCar:
                    CheckCancelVipMode();
                    return vehicleManager.RefreshRoadVehicleColors();
                case BusGoRecoveredPropType.SortPassenger:
                    CheckCancelVipMode();
                    return roleManager.RefreshVisiblePassengerColors();
                case BusGoRecoveredPropType.Vip:
                    return RequestUseVip();
                default:
                    return false;
            }
        }

        private void CheckCancelVipMode()
        {
            if (!vipSelectionActive)
            {
                return;
            }

            vipSelectionActive = false;
            parkingManager.HideVipParking();
            vehicleManager.ReqResumeAllConveyorBelt();
        }

        public void ArrangePassenger()
        {
            if (!roleManager.ArrangePassengerForParkedVehicle(vehicleManager.GetParkedVehicles()))
            {
                GameOver(true);
            }
        }

        public bool RequestUseVip()
        {
            if (vipSelectionActive)
            {
                return false;
            }

            if (roleManager.QueueCount == 0)
            {
                return false;
            }

            if (vehicleManager.FindVipCandidate() == null)
            {
                return false;
            }

            UnlockParking(-1);
            var slot = parkingManager.GetVipSlot();
            if (slot == null || !slot.Unlocked || slot.Vehicle != null)
            {
                return false;
            }

            vipSelectionActive = true;
            vehicleManager.ReqPauseAllConveyorBelt();
            app.SetStatus("Choose a vehicle to enter the VIP space.");
            return true;
        }

        private bool TryMoveSelectedVehicleToVip(BusGoRecoveredVehicleEntity target)
        {
            if (!vehicleManager.CanSelectForVip(target))
            {
                if (target != null)
                {
                    target.PlayBlockedFeedback();
                }
                return false;
            }

            var slot = parkingManager.GetVipSlot();
            if (slot == null || !slot.Unlocked || slot.Vehicle != null)
            {
                vipSelectionActive = false;
                vehicleManager.ReqResumeAllConveyorBelt();
                parkingManager.HideVipParking();
                return false;
            }

            roleManager.PrepareVipBoarding(target);

            vipSelectionActive = false;
            helicopterManager.RequestLiftVehicleToParking(target, slot.CenterTransform, delegate
            {
                vehicleManager.ForceLiftVehicleToSlot(target, slot);
            });
            return true;
        }

        public void AutoStep()
        {
            for (var guard = 0; guard < 256 && !levelEnded; guard++)
            {
                var next = vehicleManager.FindAutoPlayableVehicle(roleManager.PeekColor());
                if (next == null)
                {
                    break;
                }

                SelectVehicle(next);
            }
        }
    }

    internal sealed class BusGoRecoveredParkingManager
    {
        private readonly BusGoOriginalFlowController app;
        private readonly List<BusGoRecoveredParkingSlot> slots = new List<BusGoRecoveredParkingSlot>();
        private GameObject sceneAnchor;
        private Transform landmarkRoot;
        private Transform anchorRoot;
        private BusGoRecoveredSceneAnimData animData;
        private Coroutine vipVisibilityRoutine;

        public BusGoRecoveredParkingManager(BusGoOriginalFlowController owner)
        {
            app = owner;
        }

        public int FreeSlotCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < slots.Count; i++)
                {
                    if (slots[i].Unlocked && slots[i].Vehicle == null)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public void CusStart(BusGoRecoveredLevelSceneController controller, GameObject anchor, BusGoRecoveredSceneAnimData animData)
        {
            sceneAnchor = anchor;
            this.animData = animData;
            landmarkRoot = Find("Parking/Landmarks");
            anchorRoot = Find("Parking/Anchor");
        }

        public void Initialize(bool includeVip)
        {
            for (var i = 0; i < slots.Count; i++)
            {
                slots[i].Vehicle = null;
            }
            slots.Clear();

            for (var i = 0; i <= 6; i++)
            {
                AddSlot(i, i <= 3);
            }

            AddSlot(-1, false);
            SetVipVisibleImmediate(includeVip);
        }

        public BusGoRecoveredParkingSlot GetFirstFreeSlot()
        {
            for (var i = 0; i < slots.Count; i++)
            {
                if (slots[i].Index >= 0 && slots[i].Unlocked && slots[i].Vehicle == null)
                {
                    return slots[i];
                }
            }
            return null;
        }

        public BusGoRecoveredParkingSlot GetFirstLockedNormalSlot()
        {
            for (var i = 0; i < slots.Count; i++)
            {
                if (slots[i].Index >= 0 && !slots[i].Unlocked)
                {
                    return slots[i];
                }
            }
            return null;
        }

        public BusGoRecoveredParkingSlot GetVipSlot()
        {
            return FindSlot(-1);
        }

        public void Occupy(BusGoRecoveredParkingSlot slot, BusGoRecoveredVehicleEntity vehicle)
        {
            slot.Vehicle = vehicle;
        }

        public void Release(BusGoRecoveredVehicleEntity vehicle)
        {
            for (var i = 0; i < slots.Count; i++)
            {
                if (slots[i].Vehicle == vehicle)
                {
                    slots[i].Vehicle = null;
                }
            }
        }

        public Transform GetCenterTrans(int index)
        {
            var slot = FindSlot(index);
            return slot == null ? null : slot.CenterTransform;
        }

        public List<Vector3> GetEnterPath(int index)
        {
            var slot = FindSlot(index);
            return slot == null ? new List<Vector3>() : slot.EnterPath();
        }

        public List<Vector3> GetExitPath(int index)
        {
            var slot = FindSlot(index);
            return slot == null ? new List<Vector3>() : slot.ExitPath();
        }

        public void UnlockParking(int index)
        {
            var slot = index < 0 ? FindSlot(-1) : FindSlot(index);
            if (slot == null)
            {
                slot = AddSlot(index < 0 ? -1 : index, true);
            }

            slot.Unlocked = true;
            ApplySlotVisualState(slot);
            if (index < 0)
            {
                SetVipVisible(true);
            }
        }

        public void HideVipParking()
        {
            var slot = FindSlot(-1);
            if (slot != null)
            {
                slot.Unlocked = false;
                slot.Vehicle = null;
            }
            SetVipVisible(false);
        }

        private BusGoRecoveredParkingSlot AddSlot(int index, bool unlocked)
        {
            var anchor = anchorRoot == null ? null : anchorRoot.Find(index.ToString(CultureInfo.InvariantCulture));
            var landmark = landmarkRoot == null ? null : landmarkRoot.Find(index.ToString(CultureInfo.InvariantCulture));
            if (anchor == null)
            {
                var fallback = new GameObject("ParkingAnchor_" + index.ToString(CultureInfo.InvariantCulture));
                fallback.transform.SetParent(sceneAnchor == null ? null : sceneAnchor.transform, false);
                fallback.transform.localPosition = new Vector3(-5.5f + slots.Count * 1.8f, 0f, 8.9f);
                anchor = fallback.transform;
            }

            var slot = new BusGoRecoveredParkingSlot(index, anchor, landmark, unlocked);
            slots.Add(slot);
            ApplySlotVisualState(slot);
            return slot;
        }

        private BusGoRecoveredParkingSlot FindSlot(int index)
        {
            for (var i = 0; i < slots.Count; i++)
            {
                if (slots[i].Index == index)
                {
                    return slots[i];
                }
            }
            return null;
        }

        private void SetVipVisibleImmediate(bool visible)
        {
            var vipLandmark = landmarkRoot == null ? null : landmarkRoot.Find("-1");
            if (vipLandmark != null)
            {
                vipLandmark.gameObject.SetActive(visible);
                vipLandmark.localScale = Vector3.one;
            }

            var vipAnchor = anchorRoot == null ? null : anchorRoot.Find("-1");
            if (vipAnchor != null)
            {
                vipAnchor.gameObject.SetActive(visible);
            }
        }

        private void SetVipVisible(bool visible)
        {
            if (vipVisibilityRoutine != null && app != null)
            {
                app.StopRunning(vipVisibilityRoutine);
                vipVisibilityRoutine = null;
            }

            if (app != null && Application.isPlaying)
            {
                vipVisibilityRoutine = app.Run(VipVisibilityRoutine(visible));
                return;
            }

            SetVipVisibleImmediate(visible);
        }

        private IEnumerator VipVisibilityRoutine(bool visible)
        {
            var vipLandmark = landmarkRoot == null ? null : landmarkRoot.Find("-1");
            var vipAnchor = anchorRoot == null ? null : anchorRoot.Find("-1");
            if (vipLandmark == null)
            {
                SetVipVisibleImmediate(visible);
                vipVisibilityRoutine = null;
                yield break;
            }

            if (visible)
            {
                vipLandmark.gameObject.SetActive(true);
                if (vipAnchor != null)
                {
                    vipAnchor.gameObject.SetActive(true);
                }
            }

            app.PlayVipParkingEffect(vipLandmark.position, vipLandmark.rotation);
            var duration = Mathf.Max(0.01f, animData.ParkingVipHideTime);
            var curve = animData.ParkingVipHideCurve ?? AnimationCurve.Linear(0f, 0f, 1f, 1f);
            var elapsed = 0f;
            while (elapsed < duration && vipLandmark != null)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var amount = Mathf.Clamp01(curve.Evaluate(t));
                var scale = visible ? amount : 1f - amount;
                vipLandmark.localScale = Vector3.one * Mathf.Max(0.001f, scale);
                yield return null;
            }

            if (vipLandmark != null)
            {
                vipLandmark.localScale = Vector3.one;
                vipLandmark.gameObject.SetActive(visible);
            }
            if (vipAnchor != null)
            {
                vipAnchor.gameObject.SetActive(visible);
            }
            vipVisibilityRoutine = null;
        }

        private void ApplySlotVisualState(BusGoRecoveredParkingSlot slot)
        {
            if (slot == null || slot.LandmarkTransform == null)
            {
                return;
            }

            if (slot.Index < 0)
            {
                slot.LandmarkTransform.gameObject.SetActive(slot.Unlocked);
                return;
            }

            var normal = slot.LandmarkTransform.Find("Normal");
            var ad = slot.LandmarkTransform.Find("Ad");
            var subscribe = slot.LandmarkTransform.Find("Subscribe");
            if (normal != null)
            {
                normal.gameObject.SetActive(slot.Unlocked);
            }
            if (ad != null)
            {
                ad.gameObject.SetActive(!slot.Unlocked);
            }
            if (subscribe != null)
            {
                subscribe.gameObject.SetActive(false);
            }
            EnsureUnlockProxy(slot, ad == null ? slot.LandmarkTransform : ad, !slot.Unlocked);
        }

        private void EnsureUnlockProxy(BusGoRecoveredParkingSlot slot, Transform clickRoot, bool enabled)
        {
            if (slot == null || slot.Index < 0 || clickRoot == null)
            {
                return;
            }

            var proxy = clickRoot.GetComponent<BusGoOriginalParkingUnlockProxy>();
            if (proxy == null)
            {
                proxy = clickRoot.gameObject.AddComponent<BusGoOriginalParkingUnlockProxy>();
            }
            proxy.Initialize(app, slot.Index);

            var collider = clickRoot.GetComponent<BoxCollider>();
            if (collider == null)
            {
                collider = clickRoot.gameObject.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 0.4f, 0f);
                collider.size = new Vector3(1.8f, 1.2f, 2.8f);
            }
            collider.enabled = enabled;
        }

        private Transform Find(string path)
        {
            return sceneAnchor == null ? null : sceneAnchor.transform.Find(path);
        }
    }

    internal sealed class BusGoRecoveredParkingSlot
    {
        public readonly int Index;
        public readonly Transform AnchorTransform;
        public readonly Transform LandmarkTransform;
        public readonly Transform CenterTransform;
        public readonly Transform FontTransform;
        public readonly Transform BackTransform;
        public bool Unlocked;
        public BusGoRecoveredVehicleEntity Vehicle;

        public BusGoRecoveredParkingSlot(int index, Transform anchor, Transform landmark, bool unlocked)
        {
            Index = index;
            AnchorTransform = anchor;
            LandmarkTransform = landmark;
            CenterTransform = Find(anchor, "Center") ?? anchor;
            FontTransform = Find(anchor, "Font");
            BackTransform = Find(anchor, "Back");
            Unlocked = unlocked;
        }

        public List<Vector3> EnterPath()
        {
            var path = new List<Vector3>();
            if (FontTransform != null)
            {
                path.Add(FontTransform.position);
            }
            if (CenterTransform != null)
            {
                path.Add(CenterTransform.position);
            }
            return path;
        }

        public List<Vector3> ExitPath()
        {
            var path = new List<Vector3>();
            if (FontTransform != null)
            {
                path.Add(FontTransform.position);
            }
            else if (CenterTransform != null)
            {
                path.Add(CenterTransform.position);
            }
            return path;
        }

        private static Transform Find(Transform root, string name)
        {
            return root == null ? null : root.Find(name);
        }
    }

    internal sealed class BusGoRecoveredGarageEntity
    {
        private static readonly AnimationCurve RecoveredOpenCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 2.2f, 2.2f),
            new Keyframe(0.5f, 1.1f),
            new Keyframe(0.8f, 0.94f),
            new Keyframe(1f, 1f));
        private static readonly AnimationCurve RecoveredCloseCurve = new AnimationCurve(
            new Keyframe(0f, 0f, 2f, 2f),
            new Keyframe(0.75f, 1.05f),
            new Keyframe(1f, 1f));

        private readonly Transform root;
        private readonly Transform bornTrans;
        private readonly Transform exitTrans;
        private readonly Transform gateTrans;
        private readonly TMP_Text countText;
        private readonly Quaternion closedGateRotation;
        private int remainingCount;
        private bool releaseInFlight;

        public BusGoRecoveredGarageEntity(Transform garageRoot, int initialCount)
        {
            root = garageRoot;
            bornTrans = Find("Born");
            exitTrans = Find("Exit");
            gateTrans = Find("cheku_gan");
            countText = root == null ? null : root.GetComponentInChildren<TMP_Text>(true);
            closedGateRotation = gateTrans == null ? Quaternion.identity : gateTrans.localRotation;
            remainingCount = Mathf.Max(0, initialCount);
            UpdateCount();
        }

        public Vector3 BornPosition
        {
            get { return bornTrans == null ? (root == null ? Vector3.zero : root.position) : bornTrans.position; }
        }

        public Quaternion BornRotation
        {
            get { return bornTrans == null ? (root == null ? Quaternion.identity : root.rotation) : bornTrans.rotation; }
        }

        public Vector3 BornForward
        {
            get { return FlatForward(bornTrans == null ? root : bornTrans); }
        }

        public Vector3 ExitPosition
        {
            get { return exitTrans == null ? BornPosition : exitTrans.position; }
        }

        public Vector3 ExitForward
        {
            get { return FlatForward(exitTrans == null ? (bornTrans == null ? root : bornTrans) : exitTrans); }
        }

        public bool IsReleaseInFlight { get { return releaseInFlight; } }

        public void BeginRelease()
        {
            releaseInFlight = true;
        }

        public void EndRelease()
        {
            releaseInFlight = false;
        }

        public void NotifyVehicleReleased()
        {
            remainingCount = Mathf.Max(0, remainingCount - 1);
            UpdateCount();
        }

        public List<Vector3> BuildExitPath(float vehicleLength, float boardScale)
        {
            var path = new List<Vector3>();
            var exit = ExitPosition;
            var forward = ExitForward;
            path.Add(exit);
            path.Add(exit + forward * (Mathf.Max(0.1f, vehicleLength) * 0.5f * Mathf.Max(0.1f, boardScale)));
            return path;
        }

        public IEnumerator PlayGate(bool open)
        {
            if (gateTrans == null)
            {
                yield break;
            }

            var duration = open ? 0.4f : 0.2f;
            var curve = open ? RecoveredOpenCurve : RecoveredCloseCurve;
            var elapsed = 0f;
            while (elapsed < duration && gateTrans != null)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var amount = Mathf.Clamp01(curve.Evaluate(t));
                var openAmount = open ? amount : 1f - amount;
                gateTrans.localRotation = closedGateRotation * Quaternion.Euler(0f, 0f, 90f * openAmount);
                yield return null;
            }

            if (gateTrans != null)
            {
                gateTrans.localRotation = closedGateRotation * Quaternion.Euler(0f, 0f, open ? 90f : 0f);
            }
        }

        private void UpdateCount()
        {
            if (countText == null)
            {
                return;
            }

            countText.text = remainingCount.ToString(CultureInfo.InvariantCulture);
            countText.SetAllDirty();
        }

        private Transform Find(string name)
        {
            return root == null ? null : BusGoRecoveredPrefabUtility.FindChildByName(root, name);
        }

        private static Vector3 FlatForward(Transform transform)
        {
            var direction = transform == null ? Vector3.forward : transform.forward;
            direction.y = 0f;
            return direction.sqrMagnitude <= 0.0001f ? Vector3.forward : direction.normalized;
        }

        private static void AddDistinct(List<Vector3> path, Vector3 point)
        {
            if (path == null)
            {
                return;
            }
            if (path.Count == 0 || Vector3.Distance(path[path.Count - 1], point) > 0.05f)
            {
                path.Add(point);
            }
        }
    }

    internal sealed class BusGoRecoveredVehicleManager
    {
        private enum BusGoRecoveredBoardBorder
        {
            Unknown,
            Left,
            Right,
            Bottom,
            Top
        }

        private struct BusGoRecoveredRayHit
        {
            public bool HasHit;
            public bool IsBorder;
            public bool IsVehicle;
            public bool IsConveyorBelt;
            public BusGoRecoveredBoardBorder Border;
            public Vector3 Point;
            public float Distance;
            public Collider Collider;
        }

        private struct BusGoRecoveredBoardBounds
        {
            public bool IsValid;
            public float MinX;
            public float MaxX;
            public float MinZ;
            public float MaxZ;

            public float Width { get { return Mathf.Max(0.1f, MaxX - MinX); } }
            public float Depth { get { return Mathf.Max(0.1f, MaxZ - MinZ); } }

            public void Encapsulate(float minX, float maxX, float minZ, float maxZ)
            {
                if (!IsValid)
                {
                    IsValid = true;
                    MinX = minX;
                    MaxX = maxX;
                    MinZ = minZ;
                    MaxZ = maxZ;
                    return;
                }

                MinX = Mathf.Min(MinX, minX);
                MaxX = Mathf.Max(MaxX, maxX);
                MinZ = Mathf.Min(MinZ, minZ);
                MaxZ = Mathf.Max(MaxZ, maxZ);
            }

            public void Expand(float amount)
            {
                if (!IsValid)
                {
                    return;
                }

                MinX -= amount;
                MaxX += amount;
                MinZ -= amount;
                MaxZ += amount;
            }
        }

        private readonly BusGoOriginalFlowController app;
        private readonly Dictionary<int, BusGoRecoveredVehicleEntity> vehiclesById = new Dictionary<int, BusGoRecoveredVehicleEntity>();
        private readonly Dictionary<int, BusGoVehicleData> vehicleDataById = new Dictionary<int, BusGoVehicleData>();
        private readonly List<BusGoRecoveredVehicleEntity> activeVehicles = new List<BusGoRecoveredVehicleEntity>();
        private readonly List<BusGoRecoveredPendingVehicle> pendingVehicles = new List<BusGoRecoveredPendingVehicle>();
        private readonly List<BusGoRecoveredGarageEntity> garageEntities = new List<BusGoRecoveredGarageEntity>();
        private readonly List<BusGoRecoveredConveyorEntity> conveyorEntities = new List<BusGoRecoveredConveyorEntity>();
        private readonly Dictionary<int, BusGoRecoveredConveyorEntity> conveyorById = new Dictionary<int, BusGoRecoveredConveyorEntity>();
        private readonly List<Coroutine> runningCoroutines = new List<Coroutine>();
        private BusGoRecoveredLevelSceneController controller;
        private GameObject sceneAnchor;
        private Transform rootTrans;
        private Transform movingTrans;
        private Transform mechanicsRoot;
        private Transform topBorderTrans;
        private Transform bottomBorderTrans;
        private Transform leftBorderTrans;
        private Transform rightBorderTrans;
        private Transform uiRoadEdgeAnchorTrans;
        private Transform roadMidAnchorTrans;
        private GameObject carPrefab;
        private GameObject miniBusPrefab;
        private GameObject busPrefab;
        private GameObject seatPrefab;
        private GameObject carProxyPrefab;
        private GameObject miniBusProxyPrefab;
        private GameObject busProxyPrefab;
        private GameObject garagePrefab;
        private GameObject conveyorPrefab;
        private GameObject conveyorBeltItemPrefab;
        private GameObject conveyorBeltPalletPrefab;
        private BusGoRecoveredSceneAnimData animData;
        private BusGoRecoveredColorPalette palette;
        private BusGoLevelData currentLevel;
        private readonly List<int> activeColors = new List<int>();
        private int generation;
        private Coroutine colorRefreshRoutine;
        private int conveyorPauseCount;
        private int refreshColorCursor;
        private float recoveredBoardScale = 1f;
        private Vector3 recoveredBoardOffset;

        public BusGoRecoveredVehicleManager(BusGoOriginalFlowController owner)
        {
            app = owner;
        }

        public int ActiveVehicleCount { get { return activeVehicles.Count; } }
        public int ActiveConveyorVehicleCount { get { return CountActiveSourceVehicles(2); } }
        public int ActiveGarageVehicleCount { get { return CountActiveSourceVehicles(1); } }
        public int PendingVehicleCount { get { return pendingVehicles.Count + ConveyorPendingVehicleCount; } }
        public int ParkedVehicleCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < activeVehicles.Count; i++)
                {
                    if (activeVehicles[i] != null && activeVehicles[i].IsParked)
                    {
                        count++;
                    }
                }
                return count + ConveyorBlockedPendingVehicleCount;
            }
        }
        public int ClearedVehicleCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < activeVehicles.Count; i++)
                {
                    if (activeVehicles[i] != null && activeVehicles[i].IsCleared)
                    {
                        count++;
                    }
                }
                return count;
            }
        }
        public int BlockedPendingVehicleCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < pendingVehicles.Count; i++)
                {
                    if (!CanReleaseGaragePendingVehicle(pendingVehicles[i]))
                    {
                        count++;
                    }
                }
                return count;
            }
        }
        public bool HasActiveVehicleResolution
        {
            get
            {
                for (var i = 0; i < activeVehicles.Count; i++)
                {
                    var vehicle = activeVehicles[i];
                    if (vehicle != null && vehicle.IsResolutionInFlight)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        private bool IsConveyorPaused { get { return conveyorPauseCount > 0; } }

        private int ConveyorPendingVehicleCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < conveyorEntities.Count; i++)
                {
                    count += conveyorEntities[i] == null ? 0 : conveyorEntities[i].PendingVehicleCount;
                }
                return count;
            }
        }

        private int ConveyorBlockedPendingVehicleCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < conveyorEntities.Count; i++)
                {
                    count += conveyorEntities[i] == null ? 0 : conveyorEntities[i].BlockedPendingVehicleCount;
                }
                return count;
            }
        }

        private int CountActiveSourceVehicles(int sourceType)
        {
            var count = 0;
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var vehicle = activeVehicles[i];
                if (vehicle != null
                    && vehicle.Data != null
                    && vehicle.Data.sourceType == sourceType
                    && vehicle.gameObject.activeInHierarchy
                    && !vehicle.IsCleared
                    && !vehicle.IsParked)
                {
                    count++;
                }
            }
            return count;
        }

        public void CusStart(
            BusGoRecoveredLevelSceneController levelController,
            GameObject anchor,
            GameObject car,
            GameObject miniBus,
            GameObject bus,
            GameObject seat,
            GameObject carProxy,
            GameObject miniBusProxy,
            GameObject busProxy,
            GameObject garage,
            GameObject conveyor,
            GameObject conveyorBeltItem,
            GameObject conveyorBeltPallet,
            BusGoRecoveredSceneAnimData sceneAnimData,
            BusGoRecoveredColorPalette colorPalette)
        {
            controller = levelController;
            sceneAnchor = anchor;
            carPrefab = car;
            miniBusPrefab = miniBus;
            busPrefab = bus;
            seatPrefab = seat;
            carProxyPrefab = carProxy;
            miniBusProxyPrefab = miniBusProxy;
            busProxyPrefab = busProxy;
            garagePrefab = garage;
            conveyorPrefab = conveyor;
            conveyorBeltItemPrefab = conveyorBeltItem;
            conveyorBeltPalletPrefab = conveyorBeltPallet;
            animData = sceneAnimData;
            palette = colorPalette;
            rootTrans = Find("Vehicle/Root") ?? (sceneAnchor == null ? null : sceneAnchor.transform);
            movingTrans = Find("Vehicle/Moving") ?? rootTrans;
            mechanicsRoot = Find("Vehicle/Root") ?? rootTrans;
            topBorderTrans = Find("Vehicle/Border/Top");
            bottomBorderTrans = Find("Vehicle/Border/Bottom");
            leftBorderTrans = Find("Vehicle/Border/Left");
            rightBorderTrans = Find("Vehicle/Border/Right");
            uiRoadEdgeAnchorTrans = Find("UI/UIRoadEdgeAnchor");
            roadMidAnchorTrans = Find("Adapt/MiddleOfRoad") ?? Find("Adapt/Top");
            recoveredBoardScale = 1f;
            recoveredBoardOffset = Vector3.zero;
        }

        public void StartNewLevel(BusGoLevelData level, int runtimeGeneration)
        {
            currentLevel = level;
            generation = runtimeGeneration;
            conveyorPauseCount = 0;
            refreshColorCursor = 0;
            BuildActiveColors(level, activeColors);
            Clear();
            ApplyLevelRootTransform(level);
            for (var i = 0; i < level.vehicles.Count; i++)
            {
                RegisterVehicleData(level.vehicles[i]);
                SpawnVehicle(level.vehicles[i], null, Vector3.one, 0f, "Vehicle");
            }

            BuildGarageAndConveyor(level);
            TryReleasePendingVehicles();
            TryFillAllConveyors();
        }

        public void PlayStartAnim()
        {
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                if (activeVehicles[i] != null)
                {
                    BusGoRecoveredPrefabUtility.PlayAnimations(activeVehicles[i].gameObject);
                }
            }
        }

        public Dictionary<int, BusGoVehicleData> GetVehicleDataById()
        {
            return vehicleDataById;
        }

        public List<BusGoRecoveredVehicleEntity> GetParkedVehicles()
        {
            var result = new List<BusGoRecoveredVehicleEntity>();
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                if (activeVehicles[i] != null && activeVehicles[i].IsParked && !activeVehicles[i].IsCleared)
                {
                    result.Add(activeVehicles[i]);
                }
            }
            result.Sort((left, right) => SortParkingIndex(left.ParkingSlotIndex).CompareTo(SortParkingIndex(right.ParkingSlotIndex)));
            return result;
        }

        public BusGoRecoveredVehicleEntity PickSeatEmojiVehicle()
        {
            if (activeVehicles.Count == 0)
            {
                return null;
            }

            var start = UnityEngine.Random.Range(0, activeVehicles.Count);
            for (var guard = 0; guard < activeVehicles.Count; guard++)
            {
                var vehicle = activeVehicles[(start + guard) % activeVehicles.Count];
                if (vehicle != null && vehicle.CanShowSeatEmoji)
                {
                    return vehicle;
                }
            }

            return null;
        }

        private static int SortParkingIndex(int parkingSlotIndex)
        {
            return parkingSlotIndex < 0 ? int.MaxValue : parkingSlotIndex;
        }

        public void ProcessVehicleRay(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || vehicle.IsCleared || vehicle.IsParked || vehicle.IsMoving || !vehicle.IsSelectableOnBoard)
            {
                return;
            }

            if (vehicle.IsRecoveredBlind)
            {
                Track(app.Run(RevealBlindVehicleRoutine(vehicle, vehicle.Data.color, generation)));
                return;
            }

            if (IsConveyorPaused)
            {
                app.PlayCrashSound();
                PlayVehicleBlockedFeedback(vehicle);
                return;
            }

            BusGoRecoveredParkingSlot slot;
            List<Vector3> path;
            var pathIndex = controller.TryGetParkingPath(vehicle, out slot, out path);
            if (pathIndex < 0 || slot == null)
            {
                controller.GameOver(false);
                return;
            }

            List<Vector3> recoveredPath;
            if (!TryBuildVehicleEnterPath(vehicle, path, out recoveredPath))
            {
                app.PlayCrashSound();
                PlayVehicleBlockedFeedback(vehicle);
                return;
            }

            NotifyConveyorVehicleWillLeave(vehicle);
            ForceMoveVehicleToSlot(vehicle, slot, recoveredPath);
        }

        public void ForceMoveVehicleToSlot(BusGoRecoveredVehicleEntity vehicle, BusGoRecoveredParkingSlot slot)
        {
            ForceMoveVehicleToSlot(vehicle, slot, slot.EnterPath());
        }

        public void ForceMoveVehicleToSlot(BusGoRecoveredVehicleEntity vehicle, BusGoRecoveredParkingSlot slot, List<Vector3> path)
        {
            if (vehicle == null || slot == null)
            {
                return;
            }

            app.PlayVehicleMoveSound();
            slot.Vehicle = vehicle;
            vehicle.BeginMove();
            Track(app.Run(MoveVehicleToParking(vehicle, slot, path, generation)));
        }

        public void ForceLiftVehicleToSlot(BusGoRecoveredVehicleEntity vehicle, BusGoRecoveredParkingSlot slot)
        {
            if (vehicle == null || slot == null || slot.CenterTransform == null)
            {
                return;
            }

            NotifyConveyorVehicleWillLeave(vehicle);
            slot.Vehicle = vehicle;
            MoveVehicleToMovingRoot(vehicle);
            vehicle.BeginMove();
            vehicle.transform.position = slot.CenterTransform.position;
            vehicle.transform.rotation = Quaternion.LookRotation(slot.CenterTransform.forward, Vector3.up);
            vehicle.transform.localScale = Vector3.one * animData.VehicleParkingScale;
            vehicle.MarkParked(slot);
            controller.OnVehicleArrived(vehicle);
        }

        public void VehicleHasArrived(BusGoRecoveredVehicleEntity vehicle)
        {
            app.PlayCarEnterSound();
            TryReleasePendingVehicles();
            TryFillAllConveyors();
        }

        public void ReqPauseAllConveyorBelt()
        {
            conveyorPauseCount++;
            for (var i = 0; i < conveyorEntities.Count; i++)
            {
                if (conveyorEntities[i] != null)
                {
                    conveyorEntities[i].ReqPause();
                }
            }
        }

        public void ReqResumeAllConveyorBelt()
        {
            if (conveyorPauseCount <= 0)
            {
                return;
            }

            conveyorPauseCount--;
            if (conveyorPauseCount > 0)
            {
                return;
            }

            for (var i = 0; i < conveyorEntities.Count; i++)
            {
                if (conveyorEntities[i] != null)
                {
                    conveyorEntities[i].ReqResume();
                }
            }
            TryReleasePendingVehicles();
            TryFillAllConveyors();
        }

        public BusGoRecoveredVehicleEntity FindParkedVehicleForColor(int color)
        {
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var vehicle = activeVehicles[i];
                if (vehicle != null && vehicle.IsParked && !vehicle.IsCleared && vehicle.Data.color == color && vehicle.HasFreeSeat)
                {
                    return vehicle;
                }
            }
            return null;
        }

        public bool RefreshRoadVehicleColors()
        {
            var candidates = GetRefreshableRoadVehicles();
            if (candidates.Count == 0)
            {
                return false;
            }

            if (colorRefreshRoutine != null)
            {
                app.StopRunning(colorRefreshRoutine);
                colorRefreshRoutine = null;
            }

            colorRefreshRoutine = app.Run(RefreshRoadVehicleColorsRoutine(candidates, generation));
            Track(colorRefreshRoutine);
            return true;
        }

        private IEnumerator RefreshRoadVehicleColorsRoutine(List<BusGoRecoveredVehicleEntity> candidates, int ownerGeneration)
        {
            var times = Mathf.Max(1, animData.VehicleRefreshTimes);
            var wait = new WaitForSeconds(Mathf.Max(0.01f, animData.VehicleRefreshInterval));
            for (var round = 0; round < times - 1; round++)
            {
                if (IsStale(ownerGeneration))
                {
                    yield break;
                }

                for (var i = 0; i < candidates.Count; i++)
                {
                    var vehicle = candidates[i];
                    if (vehicle != null && !vehicle.IsCleared && vehicle.Data != null)
                    {
                        var previewColor = PickRuntimeColor(vehicle.Data.color);
                        vehicle.PlayRecoveredRefreshColorAnim(previewColor, GetRefreshMaterial(vehicle, previewColor), true);
                    }
                }
                yield return wait;
            }

            for (var i = 0; i < candidates.Count; i++)
            {
                var vehicle = candidates[i];
                if (vehicle != null && !vehicle.IsCleared && vehicle.Data != null)
                {
                    var targetColor = vehicle.Data.color;
                    vehicle.PlayRecoveredRefreshColorAnim(targetColor, GetRefreshMaterial(vehicle, targetColor), true);
                }
            }

            colorRefreshRoutine = null;
            controller.TryPollBoarding();
        }

        private BusGoRecoveredMaterialConfig GetRefreshMaterial(BusGoRecoveredVehicleEntity vehicle, int color)
        {
            return vehicle != null && vehicle.IsRecoveredBlind ? palette.GetBlindVehicleColor() : palette.GetVehicleColor(color);
        }

        private IEnumerator RevealBlindVehicleRoutine(BusGoRecoveredVehicleEntity vehicle, int targetColor, int ownerGeneration)
        {
            if (vehicle == null || !vehicle.IsRecoveredBlind || vehicle.Data == null)
            {
                yield break;
            }

            vehicle.BeginRecoveredBlindRefresh();
            var times = Mathf.Max(1, animData.BlindVehicleRefreshTimes);
            var interval = Mathf.Max(0.01f, animData.BlindVehicleRefreshInterval);
            var animStart = Mathf.Clamp(animData.BlindVehicleRefreshAnimStart, 1, times);
            for (var i = 1; i <= times; i++)
            {
                if (IsStale(ownerGeneration) || vehicle == null || vehicle.IsCleared)
                {
                    yield break;
                }

                if (i >= animStart)
                {
                    vehicle.PlayRecoveredBlindRefreshPulse();
                }
                yield return new WaitForSeconds(interval);
            }

            yield return new WaitForSeconds(Mathf.Max(0.01f, animData.BlindVehicleRefreshEndTime));
            if (IsStale(ownerGeneration) || vehicle == null || vehicle.IsCleared || vehicle.Data == null)
            {
                yield break;
            }

            vehicle.CompleteRecoveredBlindReveal(targetColor, palette.GetVehicleColor(targetColor));
        }

        private int PickRuntimeColor(int avoidColor)
        {
            if (activeColors.Count == 0)
            {
                return Mathf.Max(1, avoidColor);
            }

            for (var guard = 0; guard < activeColors.Count; guard++)
            {
                var color = activeColors[refreshColorCursor % activeColors.Count];
                refreshColorCursor++;
                if (activeColors.Count <= 1 || color != avoidColor)
                {
                    return color;
                }
            }

            return activeColors[0];
        }

        private static void BuildActiveColors(BusGoLevelData level, List<int> output)
        {
            output.Clear();
            if (level != null)
            {
                level.CollectActiveColors(output);
            }

            if (output.Count == 0 && level != null && level.colorNum > 0)
            {
                for (var i = 1; i <= level.colorNum; i++)
                {
                    output.Add(i);
                }
            }
        }

        private List<BusGoRecoveredVehicleEntity> GetRefreshableRoadVehicles()
        {
            var result = new List<BusGoRecoveredVehicleEntity>();
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var vehicle = activeVehicles[i];
                if (vehicle != null && vehicle.Data != null && vehicle.IsSelectableOnBoard && !vehicle.IsParked && !vehicle.IsCleared)
                {
                    result.Add(vehicle);
                }
            }
            result.Sort((left, right) => left.Data.id.CompareTo(right.Data.id));
            return result;
        }

        public bool DebugValidateSortCarRefreshPreservesVehicleData()
        {
            var candidates = GetRefreshableRoadVehicles();
            if (candidates.Count == 0)
            {
                return false;
            }

            var colors = new int[candidates.Count];
            var usages = new int[candidates.Count];
            for (var i = 0; i < candidates.Count; i++)
            {
                colors[i] = candidates[i].Data.color;
                usages[i] = candidates[i].Data.usage;
            }

            var routine = RefreshRoadVehicleColorsRoutine(candidates, generation);
            var guard = 0;
            while (routine.MoveNext() && guard++ < 256)
            {
            }

            for (var i = 0; i < candidates.Count; i++)
            {
                if (candidates[i] == null || candidates[i].Data == null || candidates[i].Data.color != colors[i] || candidates[i].Data.usage != usages[i])
                {
                    return false;
                }
            }

            return guard < 256;
        }

        public bool DebugBindNextConveyorVehicle()
        {
            var bound = false;
            for (var i = 0; i < conveyorEntities.Count; i++)
            {
                if (conveyorEntities[i] != null && conveyorEntities[i].DebugBindNextVehicleForValidation())
                {
                    bound = true;
                }
            }
            return bound;
        }

        public bool DebugValidateConveyorDirection()
        {
            for (var i = 0; i < conveyorEntities.Count; i++)
            {
                if (conveyorEntities[i] != null && !conveyorEntities[i].DebugValidateWorldDirection())
                {
                    return false;
                }
            }
            return conveyorEntities.Count > 0;
        }

        public bool DebugValidateConveyorBlockedExit()
        {
            for (var i = 0; i < conveyorEntities.Count; i++)
            {
                if (conveyorEntities[i] != null && conveyorEntities[i].DebugValidateBlockedExitKeepsPallet())
                {
                    return true;
                }
            }
            return false;
        }

        public bool DebugValidateConveyorVerticalRayExit()
        {
            for (var guard = 0; guard < 16; guard++)
            {
                var checkedAny = false;
                for (var i = 0; i < activeVehicles.Count; i++)
                {
                    var vehicle = activeVehicles[i];
                    if (!IsConveyorVerticalConstraintBlockedVehicle(vehicle) || IsVehicleRayBlockedWithinOriginalRange(vehicle))
                    {
                        continue;
                    }

                    checkedAny = true;
                    if (!CanBuildRecoveredVehicleExitPath(vehicle))
                    {
                        return false;
                    }
                }

                if (checkedAny)
                {
                    return true;
                }

                var bound = false;
                for (var i = 0; i < conveyorEntities.Count; i++)
                {
                    if (conveyorEntities[i] != null && conveyorEntities[i].DebugBindNextVehicleForValidation())
                    {
                        bound = true;
                    }
                }
                if (!bound)
                {
                    break;
                }
            }
            return false;
        }

        private bool IsConveyorVerticalConstraintBlockedVehicle(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || vehicle.Data == null || vehicle.Data.sourceType != 2 || !vehicle.IsSelectableOnBoard || vehicle.IsParked || vehicle.IsCleared || vehicle.IsMoving)
            {
                return false;
            }

            var direction = VehicleRayForward(vehicle);
            if (Mathf.Abs(direction.z) <= Mathf.Abs(direction.x))
            {
                return false;
            }

            return IsBlocked(vehicle);
        }

        private bool IsVehicleRayBlockedWithinOriginalRange(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null)
            {
                return false;
            }

            var direction = VehicleRayForward(vehicle);
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return false;
            }

            var origins = new[]
            {
                vehicle.LeftRayOrigin(),
                vehicle.RightRayOrigin()
            };
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var other = activeVehicles[i];
                if (other == null || other == vehicle || other.IsCleared || other.IsParked || !other.IsRecoveredBoardObstacle)
                {
                    continue;
                }

                for (var originIndex = 0; originIndex < origins.Length; originIndex++)
                {
                    float distance;
                    if (RayIntersectsVehicleFootprint(other, origins[originIndex], direction, out distance) && distance > 0.01f && distance < 35f)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public void LeaveParking(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || vehicle.IsCleared || vehicle.IsMoving)
            {
                return;
            }

            vehicle.BeginClearedExit();
            Track(app.Run(LeaveParkingRoutine(vehicle, generation)));
        }

        public void OnVehicleExit(BusGoRecoveredVehicleEntity vehicle)
        {
            TryReleasePendingVehicles();
            TryFillAllConveyors();
        }

        private void NotifyConveyorVehicleWillLeave(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || vehicle.Data == null || vehicle.Data.sourceType != 2)
            {
                return;
            }

            BusGoRecoveredConveyorEntity conveyor;
            if (conveyorById.TryGetValue(vehicle.Data.sourceId, out conveyor) && conveyor != null)
            {
                conveyor.VehicleWillLeaves(vehicle);
            }
        }

        public bool AllVehiclesClearedOrBoarded()
        {
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var vehicle = activeVehicles[i];
                if (vehicle != null && !vehicle.IsCleared)
                {
                    return false;
                }
            }

            return pendingVehicles.Count == 0 && ConveyorPendingVehicleCount == 0;
        }

        public BusGoRecoveredVehicleEntity FindVipCandidate()
        {
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var vehicle = activeVehicles[i];
                if (CanSelectForVip(vehicle))
                {
                    return vehicle;
                }
            }
            return null;
        }

        public bool CanSelectForVip(BusGoRecoveredVehicleEntity vehicle)
        {
            return vehicle != null && vehicle.IsSelectableOnBoard && !vehicle.IsCleared && !vehicle.IsParked && !vehicle.IsMoving;
        }

        public BusGoRecoveredVehicleEntity FindAutoPlayableVehicle(int preferredColor)
        {
            if (preferredColor > 0)
            {
                for (var i = 0; i < activeVehicles.Count; i++)
                {
                    var vehicle = activeVehicles[i];
                    if (vehicle != null && vehicle.Data.color == preferredColor && vehicle.IsSelectableOnBoard && !vehicle.IsParked && !vehicle.IsCleared && !vehicle.IsMoving && CanBuildRecoveredVehicleExitPath(vehicle))
                    {
                        return vehicle;
                    }
                }
            }

            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var vehicle = activeVehicles[i];
                if (vehicle != null && vehicle.IsSelectableOnBoard && !vehicle.IsParked && !vehicle.IsCleared && !vehicle.IsMoving && CanBuildRecoveredVehicleExitPath(vehicle))
                {
                    return vehicle;
                }
            }

            return null;
        }

        private bool CanBuildRecoveredVehicleExitPath(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || controller == null)
            {
                return false;
            }

            BusGoRecoveredParkingSlot slot;
            List<Vector3> path;
            var pathIndex = controller.TryGetParkingPath(vehicle, out slot, out path);
            if (pathIndex < 0 || slot == null)
            {
                return false;
            }

            List<Vector3> recoveredPath;
            return TryBuildVehicleEnterPath(vehicle, path, out recoveredPath) && recoveredPath != null && recoveredPath.Count > 1;
        }

        private IEnumerator MoveVehicleToParking(BusGoRecoveredVehicleEntity vehicle, BusGoRecoveredParkingSlot slot, List<Vector3> path, int ownerGeneration)
        {
            if (IsStale(ownerGeneration) || vehicle == null || slot == null || slot.CenterTransform == null)
            {
                yield break;
            }

            MoveVehicleToMovingRoot(vehicle);
            var points = IsCompleteRuntimePath(vehicle, path) ? new List<Vector3>(path) : BuildVehicleEnterPath(vehicle, slot, path);
            if (points.Count == 1 && slot.CenterTransform != null)
            {
                points.Add(slot.CenterTransform.position);
            }

            vehicle.BeginMove();
            var parkingSpeed = ResolveParkingMoveSpeed(points);
            yield return MoveAlongPath(vehicle.transform, points, parkingSpeed, 0.35f, Quaternion.LookRotation(slot.CenterTransform.forward, Vector3.up), Vector3.one * animData.VehicleParkingScale, delegate(int segmentIndex, int pointCount)
            {
                if (pointCount - segmentIndex == 2)
                {
                    vehicle.ShowSeatsDuringParkingMove();
                }
            });
            if (IsStale(ownerGeneration) || vehicle == null || slot == null || vehicle.IsCleared)
            {
                yield break;
            }
            vehicle.MarkParked(slot);
            controller.OnVehicleArrived(vehicle);
        }

        private IEnumerator LeaveParkingRoutine(BusGoRecoveredVehicleEntity vehicle, int ownerGeneration)
        {
            if (IsStale(ownerGeneration) || vehicle == null)
            {
                yield break;
            }

            MoveVehicleToMovingRoot(vehicle);
            vehicle.BeginClearedExit();
            app.PlayVehicleAwaySound();
            var path = new List<Vector3>();
            path.Add(vehicle.transform.position);
            var exitPath = controller.GetParkingExitPath(vehicle.ParkingSlotIndex);
            if (exitPath != null)
            {
                for (var i = 0; i < exitPath.Count; i++)
                {
                    AddDistinctPathPoint(path, exitPath[i]);
                }
            }
            if (path.Count == 1)
            {
                path.Add(vehicle.transform.position + vehicle.transform.forward * 4f);
            }

            yield return MoveAlongPath(vehicle.transform, path, animData.VehicleLeaveParkingSpeed, 0.35f, GetPathEndRotation(path, vehicle.transform.rotation), vehicle.transform.localScale);
            if (IsStale(ownerGeneration) || vehicle == null)
            {
                yield break;
            }

            var roadExitPath = BuildRecoveredRoadExitPath(vehicle);
            if (roadExitPath.Count >= 2)
            {
                yield return MoveAlongPath(vehicle.transform, roadExitPath, animData.VehicleLeaveParkingSpeed, 0.35f, GetPathEndRotation(roadExitPath, vehicle.transform.rotation), vehicle.transform.localScale);
                if (IsStale(ownerGeneration) || vehicle == null)
                {
                    yield break;
                }
            }

            vehicle.MarkCleared();
            controller.OnVehicleExit(vehicle);
        }

        private List<Vector3> BuildRecoveredRoadExitPath(BusGoRecoveredVehicleEntity vehicle)
        {
            var path = new List<Vector3>();
            if (vehicle == null)
            {
                return path;
            }

            path.Add(vehicle.transform.position);
            AddDistinctPathPoint(path, GetRecoveredGlobalRoadExitPoint(vehicle.transform.position));
            return path;
        }

        private Vector3 GetRecoveredGlobalRoadExitPoint(Vector3 fallback)
        {
            // Original VehicleManager.GetExitPath returns the precomputed GOPCLBKPPNP road-exit point.
            var roadMid = roadMidAnchorTrans == null ? fallback : roadMidAnchorTrans.position;
            if (leftBorderTrans == null || rightBorderTrans == null)
            {
                return new Vector3(roadMid.x + Mathf.Max(4f, recoveredBoardScale * 8f), fallback.y, roadMid.z);
            }

            var boardWidth = Mathf.Max(1f, Mathf.Abs(rightBorderTrans.position.x - leftBorderTrans.position.x));
            return new Vector3(roadMid.x + boardWidth, fallback.y, roadMid.z);
        }

        private static Quaternion GetPathEndRotation(List<Vector3> path, Quaternion fallback)
        {
            if (path == null || path.Count < 2)
            {
                return fallback;
            }

            var direction = path[path.Count - 1] - path[path.Count - 2];
            return direction.sqrMagnitude > 0.001f ? Quaternion.LookRotation(direction.normalized, Vector3.up) : fallback;
        }

        private IEnumerator MoveAlongPath(Transform target, List<Vector3> points, float speed, float fallbackDuration, Quaternion finalRotation, Vector3 finalScale, Action<int, int> segmentStarted = null)
        {
            if (target == null || points == null || points.Count < 2)
            {
                yield break;
            }

            var startScale = target.localScale;
            var totalDistance = 0f;
            for (var i = 1; i < points.Count; i++)
            {
                totalDistance += Vector3.Distance(points[i - 1], points[i]);
            }

            var travelled = 0f;
            var moveSpeed = speed <= 0.01f ? Mathf.Max(0.01f, TotalPathDistance(points) / Mathf.Max(0.01f, fallbackDuration)) : speed;
            var rotateResponsiveness = Mathf.Max(1f, animData.VehicleRotateSpeed);
            for (var i = 1; i < points.Count; i++)
            {
                var end = points[i];
                if (segmentStarted != null)
                {
                    segmentStarted(i, points.Count);
                }

                while (target != null && Vector3.Distance(target.position, end) > 0.01f)
                {
                    var current = target.position;
                    var toEnd = end - current;
                    var distanceThisFrame = moveSpeed * Time.deltaTime;
                    var step = Vector3.ClampMagnitude(toEnd, distanceThisFrame);
                    if (step.sqrMagnitude <= 0.000001f)
                    {
                        step = toEnd;
                    }

                    target.position = current + step;
                    travelled += step.magnitude;
                    var segmentRotation = step.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(step.normalized, Vector3.up) : finalRotation;
                    var desiredRotation = i == points.Count - 1 && toEnd.magnitude <= Mathf.Max(0.05f, distanceThisFrame * 1.5f) ? finalRotation : segmentRotation;
                    var rotationBlend = 1f - Mathf.Exp(-rotateResponsiveness * Time.deltaTime);
                    target.rotation = Quaternion.Slerp(target.rotation, desiredRotation, rotationBlend);
                    var progress = totalDistance <= 0.001f ? 1f : Mathf.Clamp01(travelled / totalDistance);
                    target.localScale = Vector3.Lerp(startScale, finalScale, progress);
                    yield return null;
                }

                if (target == null)
                {
                    yield break;
                }
                target.position = end;
            }

            if (target == null)
            {
                yield break;
            }
            target.position = points[points.Count - 1];
            target.rotation = finalRotation;
            target.localScale = finalScale;
        }

        private static float TotalPathDistance(List<Vector3> points)
        {
            if (points == null || points.Count < 2)
            {
                return 0f;
            }

            var distance = 0f;
            for (var i = 1; i < points.Count; i++)
            {
                distance += Vector3.Distance(points[i - 1], points[i]);
            }
            return distance;
        }

        private float ResolveParkingMoveSpeed(List<Vector3> points)
        {
            var distance = TotalPathDistance(points);
            if (distance <= 0.001f)
            {
                return animData.VehicleToParkingSpeed;
            }
            return Mathf.Max(0.01f, Mathf.Sqrt(distance) * animData.VehicleToParkingSpeed * animData.VehicleLeaveParkingSpeedCorrection);
        }

        private static bool IsCompleteRuntimePath(BusGoRecoveredVehicleEntity vehicle, List<Vector3> path)
        {
            return vehicle != null
                && path != null
                && path.Count > 1
                && Vector3.Distance(vehicle.transform.position, path[0]) <= 0.05f;
        }

        private bool TryBuildVehicleEnterPath(BusGoRecoveredVehicleEntity vehicle, List<Vector3> parkingPath, out List<Vector3> points)
        {
            points = null;
            if (vehicle == null)
            {
                return false;
            }

            Vector3 exitPoint;
            BusGoRecoveredBoardBorder exitBorder;
            if (!TryGetRayExitPoint(vehicle, out exitPoint, out exitBorder))
            {
                return false;
            }

            points = new List<Vector3>();
            points.Add(vehicle.transform.position);
            AddDistinctPathPoint(points, exitPoint);
            AppendBoardExitRoute(points, exitBorder, exitPoint, FirstPathPoint(parkingPath, exitPoint), vehicle);
            AppendPathPoints(points, parkingPath);
            return points.Count > 1;
        }

        private List<Vector3> BuildVehicleEnterPath(BusGoRecoveredVehicleEntity vehicle, BusGoRecoveredParkingSlot slot, List<Vector3> parkingPath)
        {
            var points = new List<Vector3>();
            if (vehicle == null)
            {
                return points;
            }

            points.Add(vehicle.transform.position);
            Vector3 boardExit;
            BusGoRecoveredBoardBorder exitBorder;
            if (TryGetRayExitPoint(vehicle, out boardExit, out exitBorder))
            {
                AddDistinctPathPoint(points, boardExit);
                var targetPoint = parkingPath != null && parkingPath.Count > 0
                    ? FirstPathPoint(parkingPath, boardExit)
                    : slot != null && slot.CenterTransform != null ? slot.CenterTransform.position : boardExit;
                AppendBoardExitRoute(points, exitBorder, boardExit, targetPoint, vehicle);
            }

            if (parkingPath != null)
            {
                AppendPathPoints(points, parkingPath);
            }
            else if (slot != null && slot.CenterTransform != null && Vector3.Distance(points[points.Count - 1], slot.CenterTransform.position) > 0.05f)
            {
                points.Add(slot.CenterTransform.position);
            }

            return points;
        }

        private void AppendBoardExitRoute(List<Vector3> points, BusGoRecoveredBoardBorder border, Vector3 exitPoint, Vector3 targetPoint, BusGoRecoveredVehicleEntity vehicle)
        {
            if (points == null || vehicle == null || border == BusGoRecoveredBoardBorder.Unknown || border == BusGoRecoveredBoardBorder.Top)
            {
                return;
            }
            if (topBorderTrans == null || bottomBorderTrans == null || leftBorderTrans == null || rightBorderTrans == null)
            {
                return;
            }

            var leftX = leftBorderTrans.position.x;
            var rightX = rightBorderTrans.position.x;
            var roadMidZ = roadMidAnchorTrans == null ? targetPoint.z : roadMidAnchorTrans.position.z;
            var roadBottomZ = bottomBorderTrans.position.z;
            var y = exitPoint.y;

            if (border == BusGoRecoveredBoardBorder.Left)
            {
                AddDistinctPathPoint(points, new Vector3(leftX, y, roadMidZ));
                return;
            }
            if (border == BusGoRecoveredBoardBorder.Right)
            {
                AddDistinctPathPoint(points, new Vector3(rightX, y, roadMidZ));
                return;
            }
            if (border == BusGoRecoveredBoardBorder.Bottom)
            {
                var direction = VehicleRayForward(vehicle);
                var sideX = direction.x < 0f ? leftX : rightX;
                AddDistinctPathPoint(points, new Vector3(sideX, y, roadBottomZ));
                AddDistinctPathPoint(points, new Vector3(sideX, y, roadMidZ));
            }
        }

        private static Vector3 FirstPathPoint(List<Vector3> path, Vector3 fallback)
        {
            return path != null && path.Count > 0 ? path[0] : fallback;
        }

        private static void AppendPathPoints(List<Vector3> points, List<Vector3> path)
        {
            if (points == null || path == null)
            {
                return;
            }
            for (var i = 0; i < path.Count; i++)
            {
                AddDistinctPathPoint(points, path[i]);
            }
        }

        private static void AddDistinctPathPoint(List<Vector3> points, Vector3 point)
        {
            if (points == null)
            {
                return;
            }
            if (points.Count == 0 || Vector3.Distance(points[points.Count - 1], point) > 0.05f)
            {
                points.Add(point);
            }
        }

        private bool TryGetRayExitPoint(BusGoRecoveredVehicleEntity vehicle, out Vector3 point)
        {
            BusGoRecoveredBoardBorder border;
            return TryGetRayExitPoint(vehicle, out point, out border);
        }

        private bool TryGetRayExitPoint(BusGoRecoveredVehicleEntity vehicle, out Vector3 point, out BusGoRecoveredBoardBorder border)
        {
            point = vehicle == null ? Vector3.zero : vehicle.transform.position;
            border = BusGoRecoveredBoardBorder.Unknown;
            if (vehicle == null || topBorderTrans == null || bottomBorderTrans == null || leftBorderTrans == null || rightBorderTrans == null)
            {
                return false;
            }

            var direction = VehicleRayForward(vehicle);
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return false;
            }

            bool blockedByConveyorBelt;
            if (TryGetPhysicsRayExitPoint(vehicle, direction, out point, out border, out blockedByConveyorBelt))
            {
                return true;
            }
            if (blockedByConveyorBelt)
            {
                return false;
            }

            var minX = Mathf.Min(leftBorderTrans.position.x, rightBorderTrans.position.x);
            var maxX = Mathf.Max(leftBorderTrans.position.x, rightBorderTrans.position.x);
            var minZ = Mathf.Min(bottomBorderTrans.position.z, topBorderTrans.position.z);
            var maxZ = Mathf.Max(bottomBorderTrans.position.z, topBorderTrans.position.z);
            var leftOrigin = vehicle.LeftRayOrigin();
            var rightOrigin = vehicle.RightRayOrigin();

            float leftT;
            float rightT;
            BusGoRecoveredBoardBorder leftBorder;
            BusGoRecoveredBoardBorder rightBorder;
            var hasLeft = TryBoardExitIntersection(leftOrigin, direction, minX, maxX, minZ, maxZ, out leftT, out leftBorder);
            var hasRight = TryBoardExitIntersection(rightOrigin, direction, minX, maxX, minZ, maxZ, out rightT, out rightBorder);

            if (!hasLeft || !hasRight)
            {
                return false;
            }

            if (IsRayBlockedByVehicle(vehicle, leftOrigin, direction, leftT) ||
                IsRayBlockedByVehicle(vehicle, rightOrigin, direction, rightT))
            {
                return false;
            }

            if (leftBorder == rightBorder && Mathf.Abs(leftT - rightT) < 0.1f)
            {
                point = ((leftOrigin + direction * leftT) + (rightOrigin + direction * rightT)) * 0.5f;
                border = leftBorder;
            }
            else if (leftT <= rightT)
            {
                point = leftOrigin + direction * leftT;
                border = leftBorder;
            }
            else
            {
                point = rightOrigin + direction * rightT;
                border = rightBorder;
            }
            point.y = vehicle.transform.position.y;
            return true;
        }

        private bool TryGetPhysicsRayExitPoint(BusGoRecoveredVehicleEntity vehicle, Vector3 direction, out Vector3 point, out BusGoRecoveredBoardBorder border, out bool blockedByConveyorBelt)
        {
            point = vehicle == null ? Vector3.zero : vehicle.transform.position;
            border = BusGoRecoveredBoardBorder.Unknown;
            blockedByConveyorBelt = false;
            if (vehicle == null)
            {
                return false;
            }

            BusGoRecoveredRayHit leftHit;
            BusGoRecoveredRayHit rightHit;
            var hasLeft = TryRaycastOriginalProxy(vehicle, vehicle.LeftRayOrigin(), direction, out leftHit);
            var hasRight = TryRaycastOriginalProxy(vehicle, vehicle.RightRayOrigin(), direction, out rightHit);

            if (IsConveyorSourceVehicle(vehicle) && (leftHit.IsConveyorBelt || rightHit.IsConveyorBelt))
            {
                blockedByConveyorBelt = true;
                return false;
            }

            if (!hasLeft || !hasRight)
            {
                return false;
            }

            if (leftHit.IsVehicle || rightHit.IsVehicle)
            {
                return false;
            }

            if (!leftHit.IsBorder || !rightHit.IsBorder)
            {
                return false;
            }

            if (IsRayBlockedByVehicle(vehicle, vehicle.LeftRayOrigin(), direction, leftHit.Distance) ||
                IsRayBlockedByVehicle(vehicle, vehicle.RightRayOrigin(), direction, rightHit.Distance))
            {
                return false;
            }

            if (leftHit.Border == rightHit.Border && Mathf.Abs(leftHit.Distance - rightHit.Distance) < 0.1f)
            {
                point = (leftHit.Point + rightHit.Point) * 0.5f;
                border = leftHit.Border;
            }
            else if (leftHit.Distance <= rightHit.Distance)
            {
                point = leftHit.Point;
                border = leftHit.Border;
            }
            else
            {
                point = rightHit.Point;
                border = rightHit.Border;
            }
            point.y = vehicle.transform.position.y;
            return border != BusGoRecoveredBoardBorder.Unknown;
        }

        private bool TryRaycastOriginalProxy(BusGoRecoveredVehicleEntity source, Vector3 origin, Vector3 direction, out BusGoRecoveredRayHit result)
        {
            result = new BusGoRecoveredRayHit();
            var hits = Physics.RaycastAll(origin, direction, 35f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (hits == null || hits.Length == 0)
            {
                return false;
            }

            Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));
            for (var i = 0; i < hits.Length; i++)
            {
                var collider = hits[i].collider;
                if (collider == null || IsColliderOwnedByVehicle(source, collider))
                {
                    continue;
                }

                var parsedBorder = ParseBorder(collider);
                var isVehicle = HasTagInHierarchy(collider, "Vehicle");
                var isConveyorBelt = HasTagInHierarchy(collider, "ConveyorBelt");
                var isBorder = parsedBorder != BusGoRecoveredBoardBorder.Unknown || HasTagInHierarchy(collider, "Border");
                if (!isVehicle && !isConveyorBelt && !isBorder)
                {
                    continue;
                }
                if (isBorder && !isVehicle && !isConveyorBelt && IsEntryBorderHitFromOutside(origin, direction, parsedBorder))
                {
                    continue;
                }

                result.HasHit = true;
                result.IsBorder = isBorder && !isVehicle && !isConveyorBelt;
                result.IsVehicle = isVehicle;
                result.IsConveyorBelt = isConveyorBelt;
                result.Border = parsedBorder;
                result.Point = hits[i].point;
                result.Distance = hits[i].distance;
                result.Collider = collider;
                return true;
            }

            return false;
        }

        private static bool IsColliderOwnedByVehicle(BusGoRecoveredVehicleEntity source, Collider collider)
        {
            return source != null && collider != null && collider.transform != null && collider.transform.IsChildOf(source.transform);
        }

        private static bool IsConveyorSourceVehicle(BusGoRecoveredVehicleEntity vehicle)
        {
            return vehicle != null && vehicle.Data != null && vehicle.Data.sourceType == 2 && vehicle.Data.sourceId >= 0;
        }

        private static bool HasTagInHierarchy(Collider collider, string tag)
        {
            var current = collider == null ? null : collider.transform;
            while (current != null)
            {
                if (string.Equals(current.gameObject.tag, tag, StringComparison.Ordinal))
                {
                    return true;
                }
                current = current.parent;
            }
            return false;
        }

        private static BusGoRecoveredBoardBorder ParseBorder(Collider collider)
        {
            var current = collider == null ? null : collider.transform;
            while (current != null)
            {
                if (string.Equals(current.name, "Left", StringComparison.OrdinalIgnoreCase))
                {
                    return BusGoRecoveredBoardBorder.Left;
                }
                if (string.Equals(current.name, "Right", StringComparison.OrdinalIgnoreCase))
                {
                    return BusGoRecoveredBoardBorder.Right;
                }
                if (string.Equals(current.name, "Bottom", StringComparison.OrdinalIgnoreCase))
                {
                    return BusGoRecoveredBoardBorder.Bottom;
                }
                if (string.Equals(current.name, "Top", StringComparison.OrdinalIgnoreCase))
                {
                    return BusGoRecoveredBoardBorder.Top;
                }
                current = current.parent;
            }

            return BusGoRecoveredBoardBorder.Unknown;
        }

        private bool TryBoardExitIntersection(Vector3 start, Vector3 direction, float minX, float maxX, float minZ, float maxZ, out float distance, out BusGoRecoveredBoardBorder border)
        {
            distance = float.PositiveInfinity;
            border = BusGoRecoveredBoardBorder.Unknown;
            TryBoardExitIntersection(start, direction, minX, true, minZ, maxZ, BusGoRecoveredBoardBorder.Left, ref distance, ref border);
            TryBoardExitIntersection(start, direction, maxX, true, minZ, maxZ, BusGoRecoveredBoardBorder.Right, ref distance, ref border);
            TryBoardExitIntersection(start, direction, minZ, false, minX, maxX, BusGoRecoveredBoardBorder.Bottom, ref distance, ref border);
            TryBoardExitIntersection(start, direction, maxZ, false, minX, maxX, BusGoRecoveredBoardBorder.Top, ref distance, ref border);
            return !float.IsInfinity(distance) && distance > 0.01f;
        }

        private void TryBoardExitIntersection(Vector3 start, Vector3 direction, float borderValue, bool verticalBorder, float minOther, float maxOther, BusGoRecoveredBoardBorder candidate, ref float bestT, ref BusGoRecoveredBoardBorder bestBorder)
        {
            var component = verticalBorder ? direction.x : direction.z;
            if (Mathf.Abs(component) <= 0.0001f)
            {
                return;
            }
            var startValue = verticalBorder ? start.x : start.z;
            var t = (borderValue - startValue) / component;
            if (t <= 0.01f || t >= bestT)
            {
                return;
            }

            var other = verticalBorder ? start.z + direction.z * t : start.x + direction.x * t;
            if (other < minOther - 0.25f || other > maxOther + 0.25f)
            {
                return;
            }
            if (IsEntryBorderHitFromOutside(start, direction, candidate))
            {
                return;
            }

            bestT = t;
            bestBorder = candidate;
        }

        private bool IsEntryBorderHitFromOutside(Vector3 origin, Vector3 direction, BusGoRecoveredBoardBorder border)
        {
            if (border == BusGoRecoveredBoardBorder.Unknown || topBorderTrans == null || bottomBorderTrans == null || leftBorderTrans == null || rightBorderTrans == null)
            {
                return false;
            }

            var minX = Mathf.Min(leftBorderTrans.position.x, rightBorderTrans.position.x);
            var maxX = Mathf.Max(leftBorderTrans.position.x, rightBorderTrans.position.x);
            var minZ = Mathf.Min(bottomBorderTrans.position.z, topBorderTrans.position.z);
            var maxZ = Mathf.Max(bottomBorderTrans.position.z, topBorderTrans.position.z);
            const float edgeTolerance = 0.05f;
            if (border == BusGoRecoveredBoardBorder.Bottom)
            {
                return origin.z < minZ - edgeTolerance && direction.z > 0.0001f;
            }
            if (border == BusGoRecoveredBoardBorder.Top)
            {
                return origin.z > maxZ + edgeTolerance && direction.z < -0.0001f;
            }
            if (border == BusGoRecoveredBoardBorder.Left)
            {
                return origin.x < minX - edgeTolerance && direction.x > 0.0001f;
            }
            if (border == BusGoRecoveredBoardBorder.Right)
            {
                return origin.x > maxX + edgeTolerance && direction.x < -0.0001f;
            }
            return false;
        }

        private static bool TryBorderIntersection(Vector3 start, Vector3 direction, float minX, float maxX, float minZ, float maxZ, out float distance, out BusGoRecoveredBoardBorder border)
        {
            distance = float.PositiveInfinity;
            border = BusGoRecoveredBoardBorder.Unknown;
            TryBorderIntersection(start, direction, minX, true, minZ, maxZ, BusGoRecoveredBoardBorder.Left, ref distance, ref border);
            TryBorderIntersection(start, direction, maxX, true, minZ, maxZ, BusGoRecoveredBoardBorder.Right, ref distance, ref border);
            TryBorderIntersection(start, direction, minZ, false, minX, maxX, BusGoRecoveredBoardBorder.Bottom, ref distance, ref border);
            TryBorderIntersection(start, direction, maxZ, false, minX, maxX, BusGoRecoveredBoardBorder.Top, ref distance, ref border);
            return !float.IsInfinity(distance) && distance > 0.01f;
        }

        private static void TryBorderIntersection(Vector3 start, Vector3 direction, float borderValue, bool verticalBorder, float minOther, float maxOther, BusGoRecoveredBoardBorder candidate, ref float bestT, ref BusGoRecoveredBoardBorder bestBorder)
        {
            var component = verticalBorder ? direction.x : direction.z;
            if (Mathf.Abs(component) <= 0.0001f)
            {
                return;
            }
            var startValue = verticalBorder ? start.x : start.z;
            var t = (borderValue - startValue) / component;
            if (t <= 0.01f || t >= bestT)
            {
                return;
            }

            var other = verticalBorder ? start.z + direction.z * t : start.x + direction.x * t;
            if (other < minOther - 0.25f || other > maxOther + 0.25f)
            {
                return;
            }

            bestT = t;
            bestBorder = candidate;
        }

        private bool IsRayBlockedByVehicle(BusGoRecoveredVehicleEntity source, Vector3 origin, Vector3 direction, float maxDistance)
        {
            if (source == null || float.IsInfinity(maxDistance) || maxDistance <= 0.01f)
            {
                return false;
            }
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var other = activeVehicles[i];
                if (other == null || other == source || other.IsCleared || other.IsParked || !other.IsRecoveredBoardObstacle)
                {
                    continue;
                }

                float hitDistance;
                if (RayIntersectsVehicleFootprint(other, origin, direction, out hitDistance) && hitDistance < maxDistance - 0.05f)
                {
                    return true;
                }
            }
            return false;
        }

        private static Vector3 VehicleRayForward(BusGoRecoveredVehicleEntity vehicle)
        {
            return vehicle == null ? Vector3.zero : vehicle.RecoveredRayForward();
        }

        private static bool RayIntersectsVehicleFootprint(BusGoRecoveredVehicleEntity target, Vector3 origin, Vector3 direction, out float hitDistance)
        {
            hitDistance = 0f;
            if (target == null)
            {
                return false;
            }

            if (target.TryRaycastRecoveredProxyFootprint(origin, direction, out hitDistance))
            {
                return true;
            }

            var inverse = Quaternion.Inverse(target.transform.rotation);
            var localOrigin = inverse * (origin - target.transform.position);
            var localDirection = inverse * direction;
            var scale = target.transform.lossyScale;
            var halfWidth = Mathf.Max(0.1f, 0.88f * Mathf.Abs(scale.x)) + 0.04f;
            var halfLength = Mathf.Max(0.1f, target.RecoveredVehicleLength * 0.5f * Mathf.Abs(scale.z)) + 0.04f;
            return RayIntersectsRect(localOrigin.x, localOrigin.z, localDirection.x, localDirection.z, halfWidth, halfLength, out hitDistance);
        }

        private static bool RayIntersectsRect(float originX, float originZ, float directionX, float directionZ, float halfX, float halfZ, out float hitDistance)
        {
            hitDistance = 0f;
            var tMin = 0f;
            var tMax = float.PositiveInfinity;
            if (!IntersectSlab(originX, directionX, -halfX, halfX, ref tMin, ref tMax) ||
                !IntersectSlab(originZ, directionZ, -halfZ, halfZ, ref tMin, ref tMax))
            {
                return false;
            }
            hitDistance = tMin <= 0.01f ? tMax : tMin;
            return hitDistance > 0.01f;
        }

        private static bool IntersectSlab(float origin, float direction, float min, float max, ref float tMin, ref float tMax)
        {
            if (Mathf.Abs(direction) <= 0.0001f)
            {
                return origin >= min && origin <= max;
            }

            var inv = 1f / direction;
            var t1 = (min - origin) * inv;
            var t2 = (max - origin) * inv;
            if (t1 > t2)
            {
                var tmp = t1;
                t1 = t2;
                t2 = tmp;
            }
            tMin = Mathf.Max(tMin, t1);
            tMax = Mathf.Min(tMax, t2);
            return tMax >= tMin;
        }

        private static Vector3 FlatForward(Transform transform)
        {
            var direction = transform == null ? Vector3.forward : transform.forward;
            direction.y = 0f;
            return direction.sqrMagnitude <= 0.0001f ? Vector3.zero : direction.normalized;
        }

        private BusGoRecoveredVehicleEntity SpawnVehicle(BusGoVehicleData data, Vector3? overridePosition, Vector3 overrideScale, float overrideRotation, string prefix)
        {
            var prefab = GetPrefab(data.type);
            var parent = overridePosition.HasValue ? movingTrans : rootTrans;
            var instance = prefab == null ? GameObject.CreatePrimitive(PrimitiveType.Cube) : BusGoRecoveredPrefabUtility.Instantiate(prefab, parent);
            instance.name = prefix + "_" + data.id.ToString(CultureInfo.InvariantCulture) + "_" + data.VehicleName + "_C" + data.color.ToString(CultureInfo.InvariantCulture);
            instance.transform.SetParent(parent, false);
            if (overridePosition.HasValue)
            {
                instance.transform.position = overridePosition.Value;
                instance.transform.rotation = Quaternion.Euler(0f, overrideRotation, 0f);
                instance.transform.localScale = overrideScale;
            }
            else
            {
                instance.transform.localPosition = ToLevelLocalPosition(data.position);
                instance.transform.localRotation = Quaternion.Euler(0f, data.rotation, 0f);
                instance.transform.localScale = Vector3.one;
            }

            var entity = instance.GetComponent<BusGoRecoveredVehicleEntity>();
            if (entity == null)
            {
                entity = instance.AddComponent<BusGoRecoveredVehicleEntity>();
            }

            entity.Initialize(app, this, data, GetVehicleLength(data.type), seatPrefab, animData);
            entity.ApplyColor(data.usage == 1 ? palette.GetBlindVehicleColor() : palette.GetVehicleColor(data.color));
            AttachProxy(entity, data, instance.transform);
            vehiclesById[data.id] = entity;
            activeVehicles.Add(entity);
            RegisterVehicleData(data);
            return entity;
        }

        private BusGoRecoveredVehicleEntity SpawnVehicleUnder(BusGoVehicleData data, Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, string prefix)
        {
            var prefab = GetPrefab(data.type);
            var vehicleParent = parent == null ? movingTrans : parent;
            var instance = prefab == null ? GameObject.CreatePrimitive(PrimitiveType.Cube) : BusGoRecoveredPrefabUtility.Instantiate(prefab, vehicleParent);
            instance.name = prefix + "_" + data.id.ToString(CultureInfo.InvariantCulture) + "_" + data.VehicleName + "_C" + data.color.ToString(CultureInfo.InvariantCulture);
            instance.transform.SetParent(vehicleParent, false);
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = localRotation;
            instance.transform.localScale = localScale;

            var entity = instance.GetComponent<BusGoRecoveredVehicleEntity>();
            if (entity == null)
            {
                entity = instance.AddComponent<BusGoRecoveredVehicleEntity>();
            }

            entity.Initialize(app, this, data, GetVehicleLength(data.type), seatPrefab, animData);
            entity.ApplyColor(data.usage == 1 ? palette.GetBlindVehicleColor() : palette.GetVehicleColor(data.color));
            AttachProxy(entity, data, instance.transform);
            vehiclesById[data.id] = entity;
            activeVehicles.Add(entity);
            RegisterVehicleData(data);
            return entity;
        }

        private void AttachProxy(BusGoRecoveredVehicleEntity entity, BusGoVehicleData data, Transform vehicleTransform)
        {
            var proxyPrefab = GetProxyPrefab(data.type);
            if (proxyPrefab == null)
            {
                return;
            }

            var proxy = BusGoRecoveredPrefabUtility.Instantiate(proxyPrefab, vehicleTransform);
            proxy.name = vehicleTransform.name + "_CollisionProxy";
            proxy.transform.localPosition = Vector3.zero;
            proxy.transform.localRotation = Quaternion.identity;
            proxy.transform.localScale = Vector3.one;
            var bridge = proxy.GetComponent<BusGoOriginalVehicleProxy>();
            if (bridge == null)
            {
                bridge = proxy.AddComponent<BusGoOriginalVehicleProxy>();
            }
            bridge.Initialize(entity);
            entity.AttachProxy(proxy);
            var colliders = proxy.GetComponentsInChildren<Collider>(true);
            for (var i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = true;
                colliders[i].isTrigger = false;
            }
        }

        private void BuildGarageAndConveyor(BusGoLevelData level)
        {
            for (var i = 0; i < level.garages.Count; i++)
            {
                var garage = level.garages[i];
                var go = garagePrefab == null ? new GameObject("Garage_" + garage.id.ToString(CultureInfo.InvariantCulture)) : BusGoRecoveredPrefabUtility.Instantiate(garagePrefab, mechanicsRoot);
                go.name = "Garage_" + garage.id.ToString(CultureInfo.InvariantCulture);
                go.transform.SetParent(mechanicsRoot, false);
                go.transform.localPosition = ToLevelLocalPosition(garage.position);
                go.transform.localRotation = Quaternion.Euler(0f, garage.rotation, 0f);
                go.transform.localScale = Vector3.one;
                SetMechanicCounter(go.transform, garage.vehicles.Count);
                var garageEntity = new BusGoRecoveredGarageEntity(go.transform, garage.vehicles.Count);
                garageEntities.Add(garageEntity);
                for (var j = 0; j < garage.vehicles.Count; j++)
                {
                    var pending = new BusGoRecoveredPendingVehicle();
                    pending.Data = garage.vehicles[j];
                    pending.Garage = garageEntity;
                    pending.SpawnPosition = garageEntity.BornPosition;
                    pending.SpawnScale = animData.GarageBornScale;
                    pending.Rotation = garageEntity.BornRotation.eulerAngles.y;
                    CopyIndexedList(garage.blockerLists, j, pending.ReleaseBlockers);
                    CopyIndexedList(garage.clearLists, j, pending.SpawnConstraints);
                    pendingVehicles.Add(pending);
                    RegisterVehicleData(pending.Data);
                }
            }

            var blockGroupOffset = 0;
            for (var i = 0; i < level.conveyors.Count; i++)
            {
                var conveyor = level.conveyors[i];
                var go = conveyorPrefab == null ? new GameObject("Conveyor_" + conveyor.id.ToString(CultureInfo.InvariantCulture)) : BusGoRecoveredPrefabUtility.Instantiate(conveyorPrefab, mechanicsRoot);
                go.name = "Conveyor_" + conveyor.id.ToString(CultureInfo.InvariantCulture);
                go.transform.SetParent(mechanicsRoot, false);
                go.transform.localPosition = ToLevelLocalPosition(conveyor.localPosition);
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = Vector3.one;
                var entity = new BusGoRecoveredConveyorEntity(this, go.transform, conveyor, ResolveConveyorBeltItemPrefab(), ResolveConveyorBeltPalletPrefab());
                conveyorEntities.Add(entity);
                conveyorById[conveyor.id] = entity;
                for (var j = 0; j < conveyor.vehicles.Count; j++)
                {
                    var pending = new BusGoRecoveredPendingVehicle();
                    pending.Data = conveyor.vehicles[j];
                    pending.SpawnScale = Vector3.one;
                    pending.Rotation = pending.Data.rotation;
                    CopyConveyorBlockGroup(level, blockGroupOffset + j, pending.SpawnConstraints);
                    AddConstraintsToVehicle(pending.Data, pending.SpawnConstraints);
                    RegisterVehicleData(pending.Data);
                    var vehicle = SpawnVehicleUnder(pending.Data, entity.PoolParent, Vector3.zero, Quaternion.identity, Vector3.one, "ConveyorVehicle");
                    if (vehicle != null)
                    {
                        vehicle.PlaceInRecoveredMechanicPool(entity.PoolParent);
                    }
                    entity.EnqueueVehicle(pending, vehicle);
                }
                entity.OnDataFilled();
                Track(app.Run(RunConveyorEntity(entity, generation)));
                blockGroupOffset += conveyor.vehicles.Count;
            }
        }

        private void TryReleasePendingVehicles()
        {
            if (IsConveyorPaused)
            {
                return;
            }

            var released = 0;
            for (var i = 0; i < pendingVehicles.Count && released < garageEntities.Count; i++)
            {
                var pending = pendingVehicles[i];
                if (pending.Garage != null && pending.Garage.IsReleaseInFlight)
                {
                    continue;
                }
                if (pending.Garage != null && !IsFirstPendingForGarage(i, pending.Garage))
                {
                    continue;
                }
                if (!CanReleaseGaragePendingVehicle(pending))
                {
                    continue;
                }

                pendingVehicles.RemoveAt(i);
                i--;
                if (pending.Garage != null)
                {
                    pending.Garage.BeginRelease();
                }
                AddConstraintsToVehicle(pending.Data, pending.SpawnConstraints);
                var vehicle = SpawnVehicle(pending.Data, pending.SpawnPosition, pending.SpawnScale, pending.Rotation, "HiddenVehicle");
                Track(app.Run(ReleaseGarageVehicleRoutine(pending, vehicle, generation)));
                released++;
            }
        }

        private IEnumerator ReleaseGarageVehicleRoutine(BusGoRecoveredPendingVehicle pending, BusGoRecoveredVehicleEntity vehicle, int ownerGeneration)
        {
            if (pending == null || vehicle == null)
            {
                if (pending != null && pending.Garage != null)
                {
                    pending.Garage.EndRelease();
                }
                yield break;
            }

            vehicle.BeginMove();
            if (pending.Garage != null)
            {
                pending.Garage.NotifyVehicleReleased();
                yield return pending.Garage.PlayGate(true);
            }

            if (IsStale(ownerGeneration) || vehicle == null || vehicle.Data == null)
            {
                if (pending.Garage != null)
                {
                    pending.Garage.EndRelease();
                }
                yield break;
            }

            var path = pending.Garage == null
                ? new List<Vector3> { vehicle.transform.position, vehicle.transform.position + vehicle.transform.forward * Mathf.Max(1f, vehicle.RecoveredVehicleLength * 0.5f) }
                : pending.Garage.BuildExitPath(vehicle.RecoveredVehicleLength, recoveredBoardScale);
            if (path.Count >= 2)
            {
                yield return MoveAlongPath(vehicle.transform, path, animData.VehicleToParkingSpeed, 0.35f, GetPathEndRotation(path, vehicle.transform.rotation), Vector3.one);
            }

            if (IsStale(ownerGeneration) || vehicle == null)
            {
                if (pending.Garage != null)
                {
                    pending.Garage.EndRelease();
                }
                yield break;
            }

            if (pending.Garage != null)
            {
                yield return pending.Garage.PlayGate(false);
                pending.Garage.EndRelease();
            }
            if (rootTrans != null && vehicle != null)
            {
                vehicle.transform.SetParent(rootTrans, true);
            }
            if (vehicle != null)
            {
                vehicle.CompleteRecoveredMechanicSpawn();
            }
            TryReleasePendingVehicles();
            TryFillAllConveyors();
        }

        private void TryFillAllConveyors()
        {
            if (IsConveyorPaused)
            {
                return;
            }

            for (var i = 0; i < conveyorEntities.Count; i++)
            {
                if (conveyorEntities[i] != null)
                {
                    conveyorEntities[i].TryFillWaitingPallets();
                }
            }
        }

        private IEnumerator RunConveyorEntity(BusGoRecoveredConveyorEntity conveyor, int ownerGeneration)
        {
            while (!IsStale(ownerGeneration) && conveyor != null)
            {
                conveyor.Tick(Time.deltaTime);
                yield return null;
            }
        }

        private bool CanReleasePendingVehicle(BusGoRecoveredPendingVehicle pending)
        {
            if (pending == null)
            {
                return false;
            }

            for (var i = 0; i < pending.ReleaseBlockers.Count; i++)
            {
                if (IsVehicleIdStillOnBoard(pending.ReleaseBlockers[i]))
                {
                    return false;
                }
            }
            return true;
        }

        private bool CanReleaseGaragePendingVehicle(BusGoRecoveredPendingVehicle pending)
        {
            if (!CanReleasePendingVehicle(pending))
            {
                return false;
            }

            if (pending.Garage == null || pending.Data == null)
            {
                return pending.Garage == null && pending.Data != null;
            }

            var requiredDistance = Mathf.Max(0.1f, GetVehicleLength(pending.Data.type));
            var availableDistance = Mathf.Min(
                DistanceToNearestBoardObstacle(pending.Garage.BornPosition, pending.Garage.BornForward),
                DistanceToNearestBoardObstacle(pending.Garage.ExitPosition, pending.Garage.ExitForward));
            return availableDistance / Mathf.Max(0.1f, recoveredBoardScale) > requiredDistance;
        }

        private bool IsFirstPendingForGarage(int index, BusGoRecoveredGarageEntity garage)
        {
            if (garage == null)
            {
                return true;
            }

            for (var i = 0; i < index; i++)
            {
                if (pendingVehicles[i] != null && pendingVehicles[i].Garage == garage)
                {
                    return false;
                }
            }
            return true;
        }

        private float DistanceToNearestBoardObstacle(Vector3 origin, Vector3 direction)
        {
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return 0f;
            }

            var bestDistance = 35f;
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var other = activeVehicles[i];
                if (other == null || other.IsCleared || other.IsParked || !other.IsRecoveredBoardObstacle)
                {
                    continue;
                }

                float distance;
                if (RayIntersectsVehicleFootprint(other, origin, direction, out distance) && distance > 0.01f && distance < bestDistance)
                {
                    bestDistance = distance;
                }
            }
            return bestDistance;
        }

        internal bool CanReleaseMechanicVehicle(BusGoRecoveredPendingVehicle pending)
        {
            return pending != null;
        }

        private void PlayVehicleBlockedFeedback(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null)
            {
                return;
            }

            BusGoRecoveredVehicleEntity hitTarget;
            float hitDistance;
            if (TryFindBlockingVehicleHit(vehicle, out hitTarget, out hitDistance))
            {
                vehicle.PlayBlockedFeedback(hitDistance, hitTarget);
            }
            else
            {
                vehicle.PlayBlockedFeedback();
            }
        }

        private bool TryFindBlockingVehicleHit(BusGoRecoveredVehicleEntity source, out BusGoRecoveredVehicleEntity target, out float hitDistance)
        {
            target = null;
            hitDistance = 0f;
            if (source == null)
            {
                return false;
            }

            var direction = VehicleRayForward(source);
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return false;
            }

            var origins = new[]
            {
                source.LeftRayOrigin(),
                source.RightRayOrigin()
            };
            var bestDistance = float.PositiveInfinity;
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                var other = activeVehicles[i];
                if (other == null || other == source || other.IsCleared || other.IsParked || !other.IsRecoveredBoardObstacle)
                {
                    continue;
                }

                for (var originIndex = 0; originIndex < origins.Length; originIndex++)
                {
                    float distance;
                    if (RayIntersectsVehicleFootprint(other, origins[originIndex], direction, out distance) && distance > 0.01f && distance < bestDistance)
                    {
                        bestDistance = distance;
                        target = other;
                    }
                }
            }

            if (target == null || float.IsInfinity(bestDistance))
            {
                return false;
            }

            hitDistance = bestDistance;
            return true;
        }

        private bool IsBlocked(BusGoRecoveredVehicleEntity vehicle)
        {
            for (var i = 0; i < vehicle.Data.constraints.Count; i++)
            {
                if (IsVehicleIdStillOnBoard(vehicle.Data.constraints[i]))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsVehicleIdStillOnBoard(int id)
        {
            BusGoRecoveredVehicleEntity entity;
            return vehiclesById.TryGetValue(id, out entity) && entity != null && entity.IsRecoveredBoardObstacle && !entity.IsCleared && !entity.IsParked;
        }

        private void RegisterVehicleData(BusGoVehicleData data)
        {
            if (data != null)
            {
                vehicleDataById[data.id] = data;
            }
        }

        private void ApplyLevelRootTransform(BusGoLevelData level)
        {
            if (rootTrans == null || level == null)
            {
                return;
            }

            var finalScale = Mathf.Max(0.01f, recoveredBoardScale * level.scale);
            var localPosition = recoveredBoardOffset + level.centerDelta * finalScale;
            var levelBounds = CalculateLevelBoardBounds(level);
            if (levelBounds.IsValid && uiRoadEdgeAnchorTrans != null)
            {
                var roadEdgeZ = uiRoadEdgeAnchorTrans.localPosition.z;
                var boardTopZ = localPosition.z + levelBounds.MaxZ * finalScale;
                var roadMargin = 0.65f;
                if (boardTopZ > roadEdgeZ - roadMargin)
                {
                    localPosition.z -= boardTopZ - (roadEdgeZ - roadMargin);
                }
            }
            rootTrans.localRotation = Quaternion.identity;
            rootTrans.localScale = Vector3.one * finalScale;
            rootTrans.localPosition = localPosition;
            ApplyLevelBorderTransforms(levelBounds, finalScale, localPosition);
        }

        private BusGoRecoveredBoardBounds CalculateLevelBoardBounds(BusGoLevelData level)
        {
            var bounds = new BusGoRecoveredBoardBounds();
            if (level != null)
            {
                for (var i = 0; i < level.vehicles.Count; i++)
                {
                    AddVehicleBounds(ref bounds, level.vehicles[i]);
                }
            }

            if (!bounds.IsValid)
            {
                bounds.Encapsulate(-11f, 11f, -11f, 11f);
            }

            bounds.Expand(0.35f);
            return bounds;
        }

        private void AddVehicleBounds(ref BusGoRecoveredBoardBounds bounds, BusGoVehicleData vehicle)
        {
            if (vehicle == null)
            {
                return;
            }

            var halfWidth = 0.88f;
            var halfLength = Mathf.Max(0.1f, GetVehicleLength(vehicle.type)) * 0.5f;
            var radians = vehicle.rotation * Mathf.Deg2Rad;
            var cos = Mathf.Abs(Mathf.Cos(radians));
            var sin = Mathf.Abs(Mathf.Sin(radians));
            var extentX = halfWidth * cos + halfLength * sin;
            var extentZ = halfWidth * sin + halfLength * cos;
            bounds.Encapsulate(
                vehicle.position.x - extentX,
                vehicle.position.x + extentX,
                vehicle.position.z - extentZ,
                vehicle.position.z + extentZ);
        }

        private void ApplyLevelBorderTransforms(BusGoRecoveredBoardBounds levelBounds, float scale, Vector3 rootLocalPosition)
        {
            if (!levelBounds.IsValid || topBorderTrans == null || bottomBorderTrans == null || leftBorderTrans == null || rightBorderTrans == null)
            {
                return;
            }

            var minX = rootLocalPosition.x + levelBounds.MinX * scale;
            var maxX = rootLocalPosition.x + levelBounds.MaxX * scale;
            var minZ = rootLocalPosition.z + levelBounds.MinZ * scale;
            var maxZ = rootLocalPosition.z + levelBounds.MaxZ * scale;
            var centerX = (minX + maxX) * 0.5f;
            var centerZ = (minZ + maxZ) * 0.5f;
            var width = Mathf.Max(0.1f, maxX - minX);
            var depth = Mathf.Max(0.1f, maxZ - minZ);

            SetHorizontalBorder(topBorderTrans, centerX, maxZ, width);
            SetHorizontalBorder(bottomBorderTrans, centerX, minZ, width);
            SetVerticalBorder(leftBorderTrans, minX, centerZ, depth);
            SetVerticalBorder(rightBorderTrans, maxX, centerZ, depth);
        }

        private static void SetHorizontalBorder(Transform border, float x, float z, float width)
        {
            if (border == null)
            {
                return;
            }

            var localPosition = border.localPosition;
            localPosition.x = x;
            localPosition.z = z;
            border.localPosition = localPosition;
            var localScale = border.localScale;
            localScale.x = width;
            localScale.z = Mathf.Max(0.05f, localScale.z);
            border.localScale = localScale;
        }

        private static void SetVerticalBorder(Transform border, float x, float z, float depth)
        {
            if (border == null)
            {
                return;
            }

            var localPosition = border.localPosition;
            localPosition.x = x;
            localPosition.z = z;
            border.localPosition = localPosition;
            var localScale = border.localScale;
            localScale.x = Mathf.Max(0.05f, localScale.x);
            localScale.z = depth;
            border.localScale = localScale;
        }

        private static Vector3 ToLevelLocalPosition(Vector3 source)
        {
            return source;
        }

        private void MoveVehicleToMovingRoot(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || movingTrans == null || vehicle.transform.parent == movingTrans)
            {
                return;
            }

            vehicle.transform.SetParent(movingTrans, true);
        }

        private float GetVehicleLength(int type)
        {
            var index = Mathf.Clamp(type - 1, 0, animData.VehicleLengthByType.Length - 1);
            return animData.VehicleLengthByType[index];
        }

        private GameObject GetPrefab(int type)
        {
            switch (type)
            {
                case 2:
                    return miniBusPrefab != null ? miniBusPrefab : carPrefab;
                case 3:
                    return busPrefab != null ? busPrefab : carPrefab;
                default:
                    return carPrefab;
            }
        }

        private GameObject GetProxyPrefab(int type)
        {
            switch (type)
            {
                case 2:
                    return miniBusProxyPrefab != null ? miniBusProxyPrefab : carProxyPrefab;
                case 3:
                    return busProxyPrefab != null ? busProxyPrefab : carProxyPrefab;
                default:
                    return carProxyPrefab;
            }
        }

        private GameObject ResolveConveyorBeltItemPrefab()
        {
#if UNITY_EDITOR
            if (conveyorBeltItemPrefab == null)
            {
                conveyorBeltItemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameObject/ConveyorBeltItem.prefab");
            }
#endif
            return conveyorBeltItemPrefab;
        }

        private GameObject ResolveConveyorBeltPalletPrefab()
        {
#if UNITY_EDITOR
            if (conveyorBeltPalletPrefab == null)
            {
                conveyorBeltPalletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameObject/ConveyorBeltPallet.prefab");
            }
#endif
            return conveyorBeltPalletPrefab;
        }

        private void Clear()
        {
            StopRunningCoroutines();
            for (var i = 0; i < activeVehicles.Count; i++)
            {
                if (activeVehicles[i] != null)
                {
                    BusGoRecoveredPrefabUtility.DestroyRuntimeObject(activeVehicles[i].gameObject);
                }
            }
            activeVehicles.Clear();
            vehiclesById.Clear();
            vehicleDataById.Clear();
            pendingVehicles.Clear();
            garageEntities.Clear();
            conveyorEntities.Clear();
            conveyorById.Clear();
            conveyorPauseCount = 0;

            ClearChildren(mechanicsRoot);
        }

        private bool IsStale(int ownerGeneration)
        {
            return ownerGeneration != generation || controller == null;
        }

        private void Track(Coroutine coroutine)
        {
            if (coroutine != null)
            {
                runningCoroutines.Add(coroutine);
            }
        }

        private void StopRunningCoroutines()
        {
            for (var i = 0; i < runningCoroutines.Count; i++)
            {
                app.StopRunning(runningCoroutines[i]);
            }
            runningCoroutines.Clear();
            colorRefreshRoutine = null;
        }

        private static void ClearChildren(Transform root)
        {
            if (root == null)
            {
                return;
            }
            for (var i = root.childCount - 1; i >= 0; i--)
            {
                var child = root.GetChild(i);
                if (child.name.StartsWith("Garage_", StringComparison.Ordinal) || child.name.StartsWith("Conveyor_", StringComparison.Ordinal))
                {
                    BusGoRecoveredPrefabUtility.DestroyRuntimeObject(child.gameObject);
                }
            }
        }

        private Transform Find(string path)
        {
            return sceneAnchor == null ? null : sceneAnchor.transform.Find(path);
        }

        private static void SetMechanicCounter(Transform root, int count)
        {
            var tmp = root.GetComponentInChildren<TMP_Text>(true);
            if (tmp != null)
            {
                tmp.text = count.ToString(CultureInfo.InvariantCulture);
                tmp.SetAllDirty();
            }
        }

        private static void CopyIndexedList(List<List<int>> source, int index, List<int> target)
        {
            if (source == null || target == null || index < 0 || index >= source.Count)
            {
                return;
            }
            for (var i = 0; i < source[index].Count; i++)
            {
                if (!target.Contains(source[index][i]))
                {
                    target.Add(source[index][i]);
                }
            }
        }

        private static void AddConstraintsToVehicle(BusGoVehicleData data, List<int> constraints)
        {
            if (data == null || constraints == null)
            {
                return;
            }

            for (var i = 0; i < constraints.Count; i++)
            {
                if (!data.constraints.Contains(constraints[i]))
                {
                    data.constraints.Add(constraints[i]);
                }
            }
        }

        private static void CopyConveyorBlockGroup(BusGoLevelData level, int index, List<int> target)
        {
            if (level == null || index < 0 || index >= level.conveyorBlockGroups.Count)
            {
                return;
            }
            var items = level.conveyorBlockGroups[index].blockItemIds;
            for (var i = 0; i < items.Count; i++)
            {
                if (!target.Contains(items[i]))
                {
                    target.Add(items[i]);
                }
            }
        }
    }

    internal sealed class BusGoRecoveredPendingVehicle
    {
        public BusGoVehicleData Data;
        public BusGoRecoveredVehicleEntity Entity;
        public BusGoRecoveredGarageEntity Garage;
        public Vector3 SpawnPosition;
        public Vector3 SpawnScale = Vector3.one;
        public float Rotation;
        public readonly List<int> ReleaseBlockers = new List<int>();
        public readonly List<int> SpawnConstraints = new List<int>();
    }

    internal sealed class BusGoRecoveredConveyorEntity
    {
        private const float BeltItemWidth = 1.1f;
        private const float PalletWidth = 1.9f;
        private const float PalletSpace = 0.15f;
        private const float BeltSpeed = 1.5f;
        private const float PalletSpeed = 1.5f;

        private sealed class PalletState
        {
            public Transform Anchor;
            public BusGoRecoveredPendingVehicle Pending;
            public BusGoRecoveredVehicleEntity Vehicle;
        }

        private readonly BusGoRecoveredVehicleManager manager;
        private readonly Transform root;
        private readonly Transform beltRoot;
        private readonly Transform palletRoot;
        private readonly Transform poolRoot;
        private readonly Transform leftAnchor;
        private readonly Transform rightAnchor;
        private readonly TMP_Text signText;
        private readonly Queue<BusGoRecoveredPendingVehicle> pendingQueue = new Queue<BusGoRecoveredPendingVehicle>();
        private readonly List<Transform> beltItems = new List<Transform>();
        private readonly List<PalletState> pallets = new List<PalletState>();
        private readonly int directionValue;
        private readonly float directionSign;
        private readonly float beltMinX;
        private readonly float beltMaxX;
        private readonly float palletMinX;
        private readonly float palletMaxX;
        private readonly float beltWrapSpan;
        private readonly float palletWrapSpan;
        private int pauseCount;

        public BusGoRecoveredConveyorEntity(BusGoRecoveredVehicleManager owner, Transform conveyorRoot, BusGoConveyorData data, GameObject beltItemPrefab, GameObject palletItemPrefab)
        {
            manager = owner;
            root = conveyorRoot;
            beltRoot = FindChild(root, "Belt") ?? root;
            palletRoot = FindChild(root, "Pallet") ?? root;
            poolRoot = FindChild(root, "Pool") ?? root;
            leftAnchor = FindChild(root, "LeftEnd") ?? root;
            rightAnchor = FindChild(root, "RightEnd") ?? root;
            signText = FindChild(root, "Sign") == null ? root.GetComponentInChildren<TMP_Text>(true) : FindChild(root, "Sign").GetComponentInChildren<TMP_Text>(true);
            directionValue = data == null ? 0 : data.direction;
            directionSign = directionValue == 1 ? -1f : 1f;
            beltMinX = Mathf.Min(ToLocalX(beltRoot, leftAnchor), ToLocalX(beltRoot, rightAnchor));
            beltMaxX = Mathf.Max(ToLocalX(beltRoot, leftAnchor), ToLocalX(beltRoot, rightAnchor));
            palletMinX = Mathf.Min(ToLocalX(palletRoot, leftAnchor), ToLocalX(palletRoot, rightAnchor));
            palletMaxX = Mathf.Max(ToLocalX(palletRoot, leftAnchor), ToLocalX(palletRoot, rightAnchor));
            var beltSpan = Mathf.Max(BeltItemWidth, beltMaxX - beltMinX);
            var palletStep = PalletWidth + PalletSpace;
            var palletSpan = Mathf.Max(palletStep, palletMaxX - palletMinX);
            var beltCount = Mathf.Clamp(Mathf.CeilToInt(beltSpan / BeltItemWidth) + 2, 1, 40);
            var palletCount = Mathf.Clamp(Mathf.CeilToInt(palletSpan / palletStep) + 1, 1, 18);
            beltWrapSpan = beltCount * BeltItemWidth;
            palletWrapSpan = palletCount * palletStep;
            CreateBeltItems(beltItemPrefab, beltCount);
            CreatePallets(palletItemPrefab, palletCount, palletStep);
            UpdateSign();
        }

        public Transform PoolParent { get { return poolRoot == null ? root : poolRoot; } }
        public int PendingVehicleCount { get { return pendingQueue.Count; } }
        public int BlockedPendingVehicleCount
        {
            get
            {
                var count = 0;
                foreach (var pending in pendingQueue)
                {
                    if (!manager.CanReleaseMechanicVehicle(pending))
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public void EnqueueVehicle(BusGoRecoveredPendingVehicle pending, BusGoRecoveredVehicleEntity vehicle)
        {
            if (pending == null)
            {
                return;
            }

            pending.Entity = vehicle;
            pendingQueue.Enqueue(pending);
            UpdateSign();
        }

        public void OnDataFilled()
        {
            UpdateSign();
        }

        public void ReqPause()
        {
            pauseCount++;
        }

        public void ReqResume()
        {
            pauseCount = Mathf.Max(0, pauseCount - 1);
        }

        public void Tick(float deltaTime)
        {
            if (pauseCount > 0 || deltaTime <= 0f)
            {
                return;
            }

            MoveBeltItems(deltaTime);
            MovePallets(deltaTime);
        }

        public void TryFillWaitingPallets()
        {
            UpdateSign();
        }

        public void VehicleWillLeaves(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null)
            {
                return;
            }

            for (var i = 0; i < pallets.Count; i++)
            {
                var pallet = pallets[i];
                if (pallet == null || pallet.Vehicle != vehicle)
                {
                    continue;
                }

                pallet.Vehicle = null;
                pallet.Pending = null;
                vehicle.MarkLeavingRecoveredMechanic();
                UpdateSign();
                return;
            }
        }

        public bool DebugBindNextVehicleForValidation()
        {
            if (pauseCount > 0)
            {
                return false;
            }

            for (var i = 0; i < pallets.Count; i++)
            {
                var pallet = pallets[i];
                if (pallet != null && pallet.Vehicle == null && TryBindNextReleasedVehicle(pallet))
                {
                    return true;
                }
            }
            return false;
        }

        public bool DebugValidateWorldDirection()
        {
            var worldDelta = root == null ? Vector3.right * directionSign : root.TransformVector(Vector3.right * directionSign);
            if (Mathf.Abs(worldDelta.x) <= 0.001f)
            {
                return false;
            }
            return directionValue == 1 ? worldDelta.x < 0f : worldDelta.x > 0f;
        }

        public bool DebugValidateBlockedExitKeepsPallet()
        {
            PalletState pallet = null;
            for (var i = 0; i < pallets.Count; i++)
            {
                if (pallets[i] != null && pallets[i].Vehicle != null && pallets[i].Anchor != null)
                {
                    pallet = pallets[i];
                    break;
                }
            }

            if (pallet == null)
            {
                for (var i = 0; i < pallets.Count; i++)
                {
                    if (pallets[i] != null && pallets[i].Anchor != null && TryBindNextReleasedVehicle(pallets[i]))
                    {
                        pallet = pallets[i];
                        break;
                    }
                }
            }

            if (pallet == null || pallet.Anchor == null || pallet.Vehicle == null)
            {
                return false;
            }

            var vehicle = pallet.Vehicle;
            var parent = pallet.Anchor;
            var startLocal = vehicle.transform.localPosition;
            vehicle.DebugBeginBlockedFeedbackForValidation();
            vehicle.DebugOffsetBlockedFeedbackForValidation(0.35f);

            var local = parent.localPosition;
            var distanceToWrap = directionSign > 0f
                ? palletMaxX + PalletWidth - local.x + 0.2f
                : local.x - (palletMinX - PalletWidth) + 0.2f;
            MovePallets(Mathf.Max(0.01f, distanceToWrap / PalletSpeed));

            var stayedBound = pallet.Vehicle == vehicle && vehicle.transform.parent == parent;
            vehicle.DebugRestoreBlockedFeedbackForValidation();
            var restored = Vector3.Distance(vehicle.transform.localPosition, startLocal) <= 0.01f;
            return stayedBound && restored;
        }

        private void MoveBeltItems(float deltaTime)
        {
            var delta = BeltSpeed * directionSign * deltaTime;
            for (var i = 0; i < beltItems.Count; i++)
            {
                var item = beltItems[i];
                if (item == null)
                {
                    continue;
                }

                var local = item.localPosition;
                local.x += delta;
                if (directionSign > 0f && local.x > beltMaxX + BeltItemWidth)
                {
                    local.x -= beltWrapSpan;
                }
                else if (directionSign < 0f && local.x < beltMinX - BeltItemWidth)
                {
                    local.x += beltWrapSpan;
                }
                item.localPosition = local;
            }
        }

        private void MovePallets(float deltaTime)
        {
            var delta = PalletSpeed * directionSign * deltaTime;
            for (var i = 0; i < pallets.Count; i++)
            {
                var pallet = pallets[i];
                if (pallet == null || pallet.Anchor == null)
                {
                    continue;
                }

                var local = pallet.Anchor.localPosition;
                local.x += delta;
                var wrapped = false;
                if (directionSign > 0f && local.x > palletMaxX + PalletWidth)
                {
                    local.x -= palletWrapSpan;
                    wrapped = true;
                }
                else if (directionSign < 0f && local.x < palletMinX - PalletWidth)
                {
                    local.x += palletWrapSpan;
                    wrapped = true;
                }
                pallet.Anchor.localPosition = local;
                if (wrapped)
                {
                    CyclePallet(pallet);
                }
            }
        }

        private void CyclePallet(PalletState pallet)
        {
            if (pallet == null)
            {
                return;
            }

            if (pallet.Vehicle != null && pallet.Vehicle.IsBlockedFeedbackActive)
            {
                UpdateSign();
                return;
            }

            if (pallet.Vehicle != null && pallet.Pending != null && !pallet.Vehicle.IsCleared && !pallet.Vehicle.IsParked)
            {
                pallet.Vehicle.PlaceInRecoveredMechanicPool(PoolParent);
                pendingQueue.Enqueue(pallet.Pending);
            }

            pallet.Vehicle = null;
            pallet.Pending = null;
            TryBindNextReleasedVehicle(pallet);
            UpdateSign();
        }

        private bool TryBindNextReleasedVehicle(PalletState pallet)
        {
            if (pallet == null || pallet.Anchor == null || pendingQueue.Count == 0)
            {
                return false;
            }

            var pending = pendingQueue.Peek();
            if (!manager.CanReleaseMechanicVehicle(pending))
            {
                return false;
            }

            pendingQueue.Dequeue();
            var vehicle = pending.Entity;
            if (vehicle == null)
            {
                UpdateSign();
                return false;
            }

            vehicle.AttachToRecoveredMechanicPallet(pallet.Anchor, Quaternion.Euler(0f, pending.Rotation, 0f), Vector3.one);
            pallet.Pending = pending;
            pallet.Vehicle = vehicle;
            UpdateSign();
            return true;
        }

        private void CreateBeltItems(GameObject beltItemPrefab, int count)
        {
            if (beltRoot == null || beltItemPrefab == null || count <= 0)
            {
                return;
            }

            for (var i = 0; i < count; i++)
            {
                var item = BusGoRecoveredPrefabUtility.Instantiate(beltItemPrefab, beltRoot);
                if (item == null)
                {
                    continue;
                }

                item.name = "RecoveredBeltItem_" + i.ToString(CultureInfo.InvariantCulture);
                item.transform.SetParent(beltRoot, false);
                item.transform.localPosition = new Vector3(InitialLoopX(beltMinX, beltMaxX, BeltItemWidth, i), 0f, 0f);
                item.transform.localRotation = Quaternion.identity;
                item.transform.localScale = Vector3.one;
                beltItems.Add(item.transform);
            }
        }

        private void CreatePallets(GameObject palletItemPrefab, int count, float palletStep)
        {
            if (palletRoot == null || count <= 0)
            {
                return;
            }

            for (var i = 0; i < count; i++)
            {
                GameObject item;
                if (palletItemPrefab != null)
                {
                    item = BusGoRecoveredPrefabUtility.Instantiate(palletItemPrefab, palletRoot);
                }
                else
                {
                    item = new GameObject("RecoveredPallet_" + i.ToString(CultureInfo.InvariantCulture));
                    item.transform.SetParent(palletRoot, false);
                }

                if (item == null)
                {
                    continue;
                }

                item.name = "RecoveredPallet_" + i.ToString(CultureInfo.InvariantCulture);
                item.transform.SetParent(palletRoot, false);
                item.transform.localPosition = new Vector3(InitialLoopX(palletMinX, palletMaxX, palletStep, i), 0f, 0f);
                item.transform.localRotation = Quaternion.identity;
                item.transform.localScale = Vector3.one;
                pallets.Add(new PalletState { Anchor = item.transform });
            }
        }

        private float InitialLoopX(float minX, float maxX, float step, int index)
        {
            return directionSign > 0f ? minX + step * index : maxX - step * index;
        }

        private void UpdateSign()
        {
            if (signText == null)
            {
                SetFallbackCounter(root, pendingQueue.Count);
                return;
            }

            signText.text = FormatSpriteCount(pendingQueue.Count);
            signText.SetAllDirty();
        }

        private static string FormatSpriteCount(int count)
        {
            var clamped = Mathf.Clamp(count, 0, 99);
            var tens = clamped / 10;
            var ones = clamped % 10;
            return FormatSpriteDigit(tens) + FormatSpriteDigit(ones);
        }

        private static string FormatSpriteDigit(int digit)
        {
            return digit <= 0 ? "<sprite=00>" : "<sprite=" + digit.ToString(CultureInfo.InvariantCulture) + ">";
        }

        private static float ToLocalX(Transform space, Transform target)
        {
            if (space == null || target == null)
            {
                return 0f;
            }
            return space.InverseTransformPoint(target.position).x;
        }

        private static Transform FindChild(Transform parent, string name)
        {
            return BusGoRecoveredPrefabUtility.FindChildByName(parent, name);
        }

        private static void SetFallbackCounter(Transform root, int count)
        {
            if (root == null)
            {
                return;
            }

            var tmp = root.GetComponentInChildren<TMP_Text>(true);
            if (tmp != null)
            {
                tmp.text = count.ToString(CultureInfo.InvariantCulture);
                tmp.SetAllDirty();
            }
        }
    }

    internal sealed class BusGoRecoveredVehicleBinding
    {
        public readonly List<Renderer> ColorRenderers = new List<Renderer>();
        public readonly List<Transform> SeatAnchors = new List<Transform>();
        public readonly List<Transform> RoleAnchors = new List<Transform>();
        public readonly List<GameObject> SeatVisuals = new List<GameObject>();
        public Transform RootTrans;
        public Transform SeatRoot;
        public Transform RoleRoot;
        public Transform RoofTrans;
        public Transform ArrowTrans;
        public Transform QuestionTrans;
        public Transform DoorTrans;
        public Transform ShadowTrans;
        public Transform ExhaustTrans;
        public Transform BoardingExhaustTrans;
        public Transform CollideTrans;
        public Transform BlindRefreshTrans;
        public Animation RootAnimation;
        public Animation RoofAnimation;
        public BoxCollider ProxyCollider;
        public Transform ProxyLeftRayTrans;
        public Transform ProxyRightRayTrans;
        private static readonly Vector3 RecoveredShadowWorldDirection = new Vector3(-0.065f, 0f, -0.084f).normalized;
        private Vector3 shadowBaseLocalPosition;
        private float shadowBasePlanarOffset;

        public static BusGoRecoveredVehicleBinding Capture(GameObject vehicleRoot, GameObject seatPrefab)
        {
            var binding = new BusGoRecoveredVehicleBinding();
            if (vehicleRoot == null)
            {
                return binding;
            }

            binding.RootTrans = vehicleRoot.transform.Find("Root") ?? vehicleRoot.transform;
            binding.SeatRoot = binding.RootTrans.Find("Seat");
            binding.RoleRoot = binding.RootTrans.Find("Role");
            binding.RoofTrans = binding.RootTrans.Find("Roof");
            binding.ArrowTrans = FindDescendant(binding.RoofTrans, "jiantou");
            binding.QuestionTrans = FindDescendant(binding.RoofTrans, "wenhao");
            binding.DoorTrans = binding.RootTrans.Find("Door");
            binding.ShadowTrans = binding.RootTrans.Find("Shadow");
            binding.ExhaustTrans = binding.RootTrans.Find("Exhaust");
            binding.CollideTrans = binding.RootTrans.Find("Collide");
            binding.BlindRefreshTrans = binding.RootTrans.Find("BlindRefresh");
            binding.RootAnimation = binding.RootTrans.GetComponent<Animation>();
            binding.RoofAnimation = binding.RoofTrans == null ? null : binding.RoofTrans.GetComponent<Animation>();
            binding.CaptureShadowDefaults();

            AddIndexedChildren(binding.SeatRoot, binding.SeatAnchors);
            AddIndexedChildren(binding.RoleRoot, binding.RoleAnchors);
            binding.EnsureSeatVisuals(seatPrefab);
            AddColorRenderers(binding.RootTrans, binding.ColorRenderers);
            return binding;
        }

        private void EnsureSeatVisuals(GameObject seatPrefab)
        {
            SeatVisuals.Clear();
            if (seatPrefab == null || SeatAnchors.Count == 0)
            {
                return;
            }

            for (var i = 0; i < SeatAnchors.Count; i++)
            {
                var anchor = SeatAnchors[i];
                if (anchor == null)
                {
                    continue;
                }

                var existing = FindDescendant(anchor, "RecoveredSeatVisual");
                if (existing != null)
                {
                    SeatVisuals.Add(existing.gameObject);
                    continue;
                }

                var seat = BusGoRecoveredPrefabUtility.Instantiate(seatPrefab, anchor);
                if (seat == null)
                {
                    continue;
                }

                seat.name = "RecoveredSeatVisual";
                seat.transform.localPosition = Vector3.zero;
                seat.transform.localRotation = Quaternion.identity;
                seat.transform.localScale = Vector3.one;
                SeatVisuals.Add(seat);
            }
        }

        public void EnsureVehicleEffects(GameObject exhaustPrefab, GameObject boardingExhaustPrefab, GameObject collidePrefab, GameObject blindRefreshPrefab)
        {
            EnsureEffectInstance(ExhaustTrans, exhaustPrefab, "RecoveredExhaustEffect");
            EnsureEffectInstance(CollideTrans, collidePrefab, "RecoveredCollideEffect");
            EnsureEffectInstance(BlindRefreshTrans, blindRefreshPrefab, "RecoveredBlindRefreshEffect");
            BoardingExhaustTrans = EnsureEffectInstance(DoorTrans != null ? DoorTrans : RootTrans, boardingExhaustPrefab, "RecoveredBoardingExhaustEffect");
            SetEffectPlaying(ExhaustTrans, false, false);
            SetEffectPlaying(CollideTrans, false, false);
            SetEffectPlaying(BlindRefreshTrans, false, false);
            SetEffectPlaying(BoardingExhaustTrans, false, false);
        }

        private static Transform EnsureEffectInstance(Transform anchor, GameObject effectPrefab, string instanceName)
        {
            if (anchor == null || effectPrefab == null)
            {
                return anchor;
            }

            var existing = FindDescendant(anchor, instanceName);
            if (existing != null)
            {
                return existing;
            }

            var effect = BusGoRecoveredPrefabUtility.Instantiate(effectPrefab, anchor);
            if (effect == null)
            {
                return anchor;
            }

            effect.name = instanceName;
            effect.transform.localPosition = Vector3.zero;
            effect.transform.localRotation = Quaternion.identity;
            effect.transform.localScale = Vector3.one;
            return effect.transform;
        }

        private void CaptureShadowDefaults()
        {
            if (ShadowTrans == null)
            {
                shadowBaseLocalPosition = Vector3.zero;
                shadowBasePlanarOffset = 0f;
                return;
            }

            shadowBaseLocalPosition = ShadowTrans.localPosition;
            shadowBasePlanarOffset = new Vector2(shadowBaseLocalPosition.x, shadowBaseLocalPosition.z).magnitude;
        }

        public void CaptureProxy(GameObject proxyRoot)
        {
            if (proxyRoot == null)
            {
                return;
            }

            ProxyCollider = proxyRoot.GetComponentInChildren<BoxCollider>(true);
            ProxyLeftRayTrans = FindDescendant(proxyRoot.transform, "LeftRay") ?? FindDescendant(proxyRoot.transform, "Left");
            ProxyRightRayTrans = FindDescendant(proxyRoot.transform, "RightRay") ?? FindDescendant(proxyRoot.transform, "Right");
        }

        public Transform GetRoleAnchor(int seatIndex)
        {
            if (RoleAnchors.Count > 0)
            {
                return RoleAnchors[Mathf.Clamp(seatIndex, 0, RoleAnchors.Count - 1)];
            }
            if (SeatAnchors.Count > 0)
            {
                return SeatAnchors[Mathf.Clamp(seatIndex, 0, SeatAnchors.Count - 1)];
            }
            return RootTrans;
        }

        public Transform GetSeatAnchor(int seatIndex)
        {
            if (SeatAnchors.Count > 0)
            {
                return SeatAnchors[Mathf.Clamp(seatIndex, 0, SeatAnchors.Count - 1)];
            }
            return GetRoleAnchor(seatIndex);
        }

        public void ResetRuntimeVisuals(int usage)
        {
            SetActive(SeatRoot, false);
            SetActive(RoofTrans, true);
            ApplyUsageVisuals(usage);
            SetEffectPlaying(ExhaustTrans, false, false);
            SetEffectPlaying(CollideTrans, false, false);
            SetEffectPlaying(BlindRefreshTrans, false, false);
            SetEffectPlaying(BoardingExhaustTrans, false, false);
            SetActive(ShadowTrans, true);
            StopAnimations();
        }

        public void ShowSeats(bool visible, int usage)
        {
            SetActive(SeatRoot, visible);
            SetActive(RoofTrans, !visible);
            if (!visible)
            {
                ApplyUsageVisuals(usage);
            }
        }

        public void SetMovingEffects(bool moving)
        {
            SetEffectPlaying(ExhaustTrans, moving, moving);
        }

        public void AlignShadowToRecoveredProjection()
        {
            if (ShadowTrans == null || ShadowTrans.parent == null || shadowBasePlanarOffset <= 0.0001f)
            {
                return;
            }

            // Vehicle shadows are fake meshes. Keep their offset in the baked sign/counter shadow direction.
            var worldOffset = RecoveredShadowWorldDirection * shadowBasePlanarOffset;
            var localOffset = ShadowTrans.parent.InverseTransformVector(worldOffset);
            ShadowTrans.localPosition = new Vector3(localOffset.x, shadowBaseLocalPosition.y, localOffset.z);
        }

        public Vector3 LeftRayOrigin(Transform owner, float vehicleLength)
        {
            if (ProxyLeftRayTrans != null)
            {
                return ProxyLeftRayTrans.position;
            }
            return FallbackRayOrigin(owner, vehicleLength, -1f);
        }

        public Vector3 RightRayOrigin(Transform owner, float vehicleLength)
        {
            if (ProxyRightRayTrans != null)
            {
                return ProxyRightRayTrans.position;
            }
            return FallbackRayOrigin(owner, vehicleLength, 1f);
        }

        public bool TryRaycastProxyFootprint(Vector3 origin, Vector3 direction, out float hitDistance)
        {
            hitDistance = 0f;
            if (ProxyCollider == null)
            {
                return false;
            }

            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return false;
            }

            direction.Normalize();
            var colliderTransform = ProxyCollider.transform;
            var inverse = Quaternion.Inverse(colliderTransform.rotation);
            var localOrigin = inverse * (origin - colliderTransform.TransformPoint(ProxyCollider.center));
            var localDirection = inverse * direction;
            var scale = colliderTransform.lossyScale;
            var halfWidth = Mathf.Max(0.1f, Mathf.Abs(ProxyCollider.size.x * scale.x) * 0.5f) + 0.04f;
            var halfLength = Mathf.Max(0.1f, Mathf.Abs(ProxyCollider.size.z * scale.z) * 0.5f) + 0.04f;
            return RayIntersectsRect(localOrigin.x, localOrigin.z, localDirection.x, localDirection.z, halfWidth, halfLength, out hitDistance);
        }

        public Vector3 RayForward(Transform owner)
        {
            var rayTrans = ProxyLeftRayTrans != null ? ProxyLeftRayTrans : ProxyRightRayTrans;
            return PlanarForward(rayTrans == null ? owner : rayTrans);
        }

        public bool TryGetProxyFootprint(out Vector3 center, out Vector3 forward, out Vector3 right, out float halfWidth, out float halfLength)
        {
            center = Vector3.zero;
            forward = Vector3.zero;
            right = Vector3.zero;
            halfWidth = 0f;
            halfLength = 0f;
            if (ProxyCollider == null)
            {
                return false;
            }

            var colliderTransform = ProxyCollider.transform;
            center = colliderTransform.TransformPoint(ProxyCollider.center);
            forward = PlanarForward(colliderTransform);
            right = colliderTransform.right;
            right.y = 0f;
            if (right.sqrMagnitude <= 0.0001f)
            {
                right = Vector3.Cross(Vector3.up, forward);
            }
            right.Normalize();
            var scale = colliderTransform.lossyScale;
            halfWidth = Mathf.Max(0.1f, Mathf.Abs(ProxyCollider.size.x * scale.x) * 0.5f) + 0.04f;
            halfLength = Mathf.Max(0.1f, Mathf.Abs(ProxyCollider.size.z * scale.z) * 0.5f) + 0.04f;
            return forward.sqrMagnitude > 0.0001f && right.sqrMagnitude > 0.0001f;
        }

        private static Vector3 PlanarForward(Transform transform)
        {
            var forward = transform == null ? Vector3.forward : transform.forward;
            forward.y = 0f;
            return forward.sqrMagnitude <= 0.0001f ? Vector3.zero : forward.normalized;
        }

        private void ApplyUsageVisuals(int usage)
        {
            SetActive(ArrowTrans, usage == 0);
            SetActive(QuestionTrans, usage == 1);
        }

        private static Vector3 FallbackRayOrigin(Transform owner, float vehicleLength, float side)
        {
            if (owner == null)
            {
                return Vector3.zero;
            }

            var forward = owner.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude <= 0.0001f ? Vector3.forward : forward.normalized;
            var right = owner.right;
            right.y = 0f;
            right = right.sqrMagnitude <= 0.0001f ? Vector3.right : right.normalized;
            var scale = owner.lossyScale;
            var halfLength = Mathf.Max(0.1f, vehicleLength * 0.5f * Mathf.Abs(scale.z));
            var halfWidth = 0.86f * Mathf.Abs(scale.x);
            return owner.position + forward * halfLength + right * (halfWidth * side);
        }

        private static bool RayIntersectsRect(float originX, float originZ, float directionX, float directionZ, float halfX, float halfZ, out float hitDistance)
        {
            hitDistance = 0f;
            var tMin = 0f;
            var tMax = float.PositiveInfinity;
            if (!IntersectSlab(originX, directionX, -halfX, halfX, ref tMin, ref tMax) ||
                !IntersectSlab(originZ, directionZ, -halfZ, halfZ, ref tMin, ref tMax))
            {
                return false;
            }

            hitDistance = tMin <= 0.01f ? tMax : tMin;
            return hitDistance > 0.01f;
        }

        private static bool IntersectSlab(float origin, float direction, float min, float max, ref float tMin, ref float tMax)
        {
            if (Mathf.Abs(direction) <= 0.0001f)
            {
                return origin >= min && origin <= max;
            }

            var inv = 1f / direction;
            var t1 = (min - origin) * inv;
            var t2 = (max - origin) * inv;
            if (t1 > t2)
            {
                var tmp = t1;
                t1 = t2;
                t2 = tmp;
            }

            tMin = Mathf.Max(tMin, t1);
            tMax = Mathf.Min(tMax, t2);
            return tMin <= tMax;
        }

        public void SetProxyColliderEnabled(bool enabled)
        {
            if (ProxyCollider != null)
            {
                ProxyCollider.enabled = enabled;
            }
        }

        public void PlayRootAnimation(string clipName)
        {
            PlayAnimation(RootAnimation, clipName);
        }

        public void PlayRoofAnimation(string clipName)
        {
            PlayAnimation(RoofAnimation, clipName);
        }

        public void PlayBlockedEffect()
        {
            PlayCollisionEffect();
            PlayRootAnimation("Back");
        }

        public void PlayCollisionEffect()
        {
            SetEffectPlaying(CollideTrans, true, true);
        }

        public void StopBlockedEffect()
        {
            SetEffectPlaying(CollideTrans, false, false);
        }

        public void PlayBlindRefreshEffect()
        {
            SetEffectPlaying(BlindRefreshTrans, true, true);
        }

        public void PlayBoardingEffect()
        {
            SetEffectPlaying(BoardingExhaustTrans, true, true);
        }

        public void ApplyColor(BusGoRecoveredMaterialConfig config)
        {
            BusGoRecoveredMaterialApplier.ApplyRenderers(ColorRenderers, config);
        }

        private void StopAnimations()
        {
            if (RootAnimation != null)
            {
                RootAnimation.Stop();
            }
            if (RoofAnimation != null)
            {
                RoofAnimation.Stop();
            }
        }

        private static void PlayAnimation(Animation animation, string clipName)
        {
            if (animation == null || string.IsNullOrEmpty(clipName) || animation.GetClip(clipName) == null)
            {
                return;
            }

            animation.enabled = true;
            animation.Play(clipName);
        }

        private static void SetEffectPlaying(Transform root, bool playing, bool restart)
        {
            if (root == null)
            {
                return;
            }

            root.gameObject.SetActive(playing);
            var children = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < children.Length; i++)
            {
                if (children[i] != null)
                {
                    children[i].gameObject.SetActive(playing);
                }
            }

            var particles = root.GetComponentsInChildren<ParticleSystem>(true);
            for (var i = 0; i < particles.Length; i++)
            {
                var particle = particles[i];
                if (particle == null)
                {
                    continue;
                }

                if (playing)
                {
                    if (restart)
                    {
                        particle.Clear(true);
                    }
                    particle.Play(true);
                }
                else
                {
                    particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }

            var animations = root.GetComponentsInChildren<Animation>(true);
            for (var i = 0; i < animations.Length; i++)
            {
                var animation = animations[i];
                if (animation == null)
                {
                    continue;
                }

                if (playing)
                {
                    animation.enabled = true;
                    animation.Play();
                }
                else
                {
                    animation.Stop();
                }
            }
        }

        private static void AddColorRenderers(Transform root, List<Renderer> output)
        {
            if (root == null)
            {
                return;
            }

            var renderers = root.GetComponentsInChildren<Renderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                var path = HierarchyPath(renderer.transform).ToLowerInvariant();
                if (path.Contains("shadow") || path.Contains("exhaust") || path.Contains("collide") || path.Contains("blindrefresh") || path.Contains("wenhao") || path.Contains("jiantou"))
                {
                    continue;
                }
                if (IsVehicleColorRenderer(renderer))
                {
                    output.Add(renderer);
                }
            }
        }

        private static bool IsVehicleColorRenderer(Renderer renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            if (IsVehicleColorRendererName(renderer.transform.name))
            {
                return true;
            }

            var materials = renderer.sharedMaterials;
            for (var i = 0; i < materials.Length; i++)
            {
                var material = materials[i];
                if (material != null && material.shader != null && string.Equals(material.shader.name, "BusGo/3D/Vehicle", StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsVehicleColorRendererName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            var lower = name.ToLowerInvariant();
            return lower == "car_body"
                || lower == "car_top"
                || lower == "car_glass"
                || lower == "midibus_body"
                || lower == "midibus_top"
                || lower == "minibus_body"
                || lower == "minibus_top"
                || lower == "bus_body"
                || lower == "bus_top";
        }

        private static void AddIndexedChildren(Transform root, List<Transform> output)
        {
            if (root == null)
            {
                return;
            }

            var pairs = new List<KeyValuePair<int, Transform>>();
            for (var i = 0; i < root.childCount; i++)
            {
                var child = root.GetChild(i);
                int index;
                if (int.TryParse(child.name, NumberStyles.Integer, CultureInfo.InvariantCulture, out index))
                {
                    pairs.Add(new KeyValuePair<int, Transform>(index, child));
                }
            }
            pairs.Sort((left, right) => left.Key.CompareTo(right.Key));
            for (var i = 0; i < pairs.Count; i++)
            {
                output.Add(pairs[i].Value);
            }
        }

        private static Transform FindDescendant(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name))
            {
                return null;
            }
            if (root.name == name)
            {
                return root;
            }
            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindDescendant(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private static void SetActive(Transform transform, bool active)
        {
            if (transform != null)
            {
                transform.gameObject.SetActive(active);
            }
        }

        private static string HierarchyPath(Transform transform)
        {
            var path = transform == null ? string.Empty : transform.name;
            var current = transform == null ? null : transform.parent;
            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return path;
        }
    }

    public sealed class BusGoRecoveredVehicleEntity : MonoBehaviour
    {
        private BusGoOriginalFlowController app;
        private BusGoRecoveredVehicleManager manager;
        private float vehicleLength = 3.3f;
        private int boardedSeats;
        private int seatedSeats;
        private bool leaveRequested;
        private readonly bool[] occupiedSeats = new bool[16];
        private readonly List<BusGoRecoveredRoleEntity> boardedRoles = new List<BusGoRecoveredRoleEntity>();
        private BusGoRecoveredParkingSlot parkingSlot;
        private BusGoRecoveredVehicleBinding binding;
        private Coroutine doorRoutine;
        private Coroutine blockedRoutine;
        private bool blockedFeedbackHasPose;
        private Transform blockedFeedbackParent;
        private Vector3 blockedFeedbackStartLocalPosition;
        private Vector3 blockedFeedbackStartWorldPosition;
        private BusGoRecoveredSceneAnimData animData;
        private bool released;
        private bool recoveredBoardObstacle = true;
        private bool recoveredSelectableOnBoard = true;

        public BusGoVehicleData Data { get; private set; }
        public bool IsParked { get; private set; }
        public bool IsCleared { get; private set; }
        public bool IsMoving { get; private set; }
        public int ParkingSlotIndex { get { return parkingSlot == null ? -99 : parkingSlot.Index; } }
        public int BoardedSeats { get { return boardedSeats; } }
        public int RemainingSeats { get { return Data == null ? 0 : Mathf.Max(0, Data.Capacity - boardedSeats); } }
        public bool HasFreeSeat { get { return Data != null && boardedSeats < Data.Capacity; } }
        public bool IsFull { get { return Data != null && boardedSeats >= Data.Capacity; } }
        public bool IsResolutionInFlight
        {
            get
            {
                return IsMoving
                    || (IsParked && !IsCleared && IsFull)
                    || leaveRequested
                    || blockedRoutine != null;
            }
        }
        public bool CanShowSeatEmoji
        {
            get
            {
                return !released
                    && this != null
                    && IsParked
                    && !IsCleared
                    && boardedRoles.Count > 0
                    && gameObject.activeInHierarchy;
            }
        }
        public int RecoveredColorRendererCount { get { return binding == null ? 0 : binding.ColorRenderers.Count; } }
        public int RecoveredSeatAnchorCount { get { return binding == null ? 0 : binding.SeatAnchors.Count; } }
        public int RecoveredSeatVisualCount { get { return binding == null ? 0 : binding.SeatVisuals.Count; } }
        public int RecoveredRoleAnchorCount { get { return binding == null ? 0 : binding.RoleAnchors.Count; } }
        public bool HasRecoveredDoor { get { return binding != null && binding.DoorTrans != null; } }
        public bool HasRecoveredRootAnimation { get { return binding != null && binding.RootAnimation != null; } }
        public bool HasRecoveredRoofAnimation { get { return binding != null && binding.RoofAnimation != null; } }
        public bool HasRecoveredProxyCollider { get { return binding != null && binding.ProxyCollider != null; } }
        public float RecoveredVehicleLength { get { return vehicleLength; } }
        public bool IsRecoveredBoardObstacle { get { return recoveredBoardObstacle && gameObject.activeInHierarchy && !IsCleared && !IsParked; } }
        public bool IsSelectableOnBoard { get { return recoveredSelectableOnBoard && IsRecoveredBoardObstacle && !IsMoving; } }
        public bool IsRecoveredBlind { get { return Data != null && Data.usage == 1; } }
        public bool IsBlockedFeedbackActive { get { return blockedRoutine != null || blockedFeedbackHasPose; } }

        internal void Initialize(BusGoOriginalFlowController owner, BusGoRecoveredVehicleManager vehicleManager, BusGoVehicleData vehicleData, float recoveredVehicleLength, GameObject seatPrefab, BusGoRecoveredSceneAnimData sceneAnimData)
        {
            app = owner;
            manager = vehicleManager;
            Data = vehicleData;
            animData = sceneAnimData;
            vehicleLength = Mathf.Max(1f, recoveredVehicleLength);
            boardedSeats = 0;
            seatedSeats = 0;
            leaveRequested = false;
            released = false;
            boardedRoles.Clear();
            Array.Clear(occupiedSeats, 0, occupiedSeats.Length);
            IsParked = false;
            IsCleared = false;
            IsMoving = false;
            recoveredBoardObstacle = true;
            recoveredSelectableOnBoard = true;
            binding = BusGoRecoveredVehicleBinding.Capture(gameObject, seatPrefab);
            if (app != null)
            {
                binding.EnsureVehicleEffects(app.ExhaustEffectPrefab, app.BoardingExhaustEffectPrefab, app.CollideEffectPrefab, app.BlindRefreshEffectPrefab);
            }
            binding.ResetRuntimeVisuals(VehicleUsage);
            binding.AlignShadowToRecoveredProjection();
            EnsureCollider();
        }

        internal void ApplyColor(BusGoRecoveredMaterialConfig config)
        {
            if (binding != null)
            {
                binding.ApplyColor(config);
            }
            else
            {
                BusGoRecoveredMaterialApplier.ApplyVehicle(gameObject, config);
            }
        }

        private void LateUpdate()
        {
            if (binding != null)
            {
                binding.AlignShadowToRecoveredProjection();
            }
        }

        internal void UpdateRecoveredColor(int color, BusGoRecoveredMaterialConfig config)
        {
            if (Data != null)
            {
                Data.color = color;
            }
            ApplyColor(config);
            if (binding != null)
            {
                binding.PlayRootAnimation("Prompt");
                binding.PlayRoofAnimation("RoofCar");
            }
        }

        internal void PlayRecoveredRefreshColorAnim(int color, BusGoRecoveredMaterialConfig config, bool playEffects)
        {
            ApplyColor(config);
            if (!playEffects || binding == null)
            {
                return;
            }

            binding.PlayRootAnimation("Prompt");
            binding.PlayRoofAnimation("RoofCar");
            binding.PlayBlindRefreshEffect();
        }

        internal void BeginRecoveredBlindRefresh()
        {
            recoveredSelectableOnBoard = false;
            if (binding == null)
            {
                return;
            }

            binding.PlayRootAnimation("Prompt");
            binding.PlayRoofAnimation("RoofCar");
            binding.PlayBlindRefreshEffect();
        }

        internal void PlayRecoveredBlindRefreshPulse()
        {
            if (binding == null)
            {
                return;
            }

            binding.PlayRootAnimation("Prompt");
            binding.PlayRoofAnimation("RoofCar");
            binding.PlayBlindRefreshEffect();
        }

        internal void CompleteRecoveredBlindReveal(int color, BusGoRecoveredMaterialConfig config)
        {
            if (Data != null)
            {
                Data.color = color;
                Data.usage = 0;
            }
            ApplyColor(config);
            recoveredSelectableOnBoard = true;
            if (binding != null)
            {
                binding.ResetRuntimeVisuals(0);
                binding.PlayRootAnimation("Prompt");
                binding.PlayRoofAnimation("RoofCar");
            }
        }

        internal void AttachProxy(GameObject proxy)
        {
            if (binding != null)
            {
                binding.CaptureProxy(proxy);
            }
        }

        internal void BeginMove()
        {
            IsMoving = true;
            recoveredSelectableOnBoard = false;
            if (binding == null)
            {
                return;
            }
            binding.SetProxyColliderEnabled(false);
            binding.ShowSeats(false, VehicleUsage);
            binding.SetMovingEffects(true);
            binding.PlayRoofAnimation("RoofCar");
        }

        public void SelectFromProxy()
        {
            if (app != null && app.IsRecoveredWorldInputBlocked())
            {
                return;
            }
            if (app != null)
            {
                app.SelectVehicle(this);
            }
        }

        internal void MarkParked(BusGoRecoveredParkingSlot slot)
        {
            IsMoving = false;
            IsParked = true;
            recoveredBoardObstacle = false;
            recoveredSelectableOnBoard = false;
            parkingSlot = slot;
            if (slot != null)
            {
                slot.Vehicle = this;
            }
            if (binding != null)
            {
                binding.SetMovingEffects(false);
                binding.SetProxyColliderEnabled(false);
                binding.ShowSeats(true, VehicleUsage);
                binding.PlayRoofAnimation("RoofCar");
            }
        }

        internal void ShowSeatsDuringParkingMove()
        {
            if (binding != null)
            {
                binding.ShowSeats(true, VehicleUsage);
            }
        }

        public bool RequestBoarding(BusGoRecoveredRoleEntity role)
        {
            if (!HasFreeSeat)
            {
                return false;
            }

            var seatIndex = ReserveSeat();
            var anchor = GetSeatAnchor(seatIndex);
            var doorWaypoint = binding == null ? null : binding.DoorTrans;
            UpdateDoorPos(true);
            if (binding != null)
            {
                binding.PlayBoardingEffect();
            }
            role.StartMove(anchor, doorWaypoint, delegate
            {
                UpdateDoorPos(false);
                RegisterBoardedRole(role);
                if (app != null)
                {
                    app.RecordRecoveredHomeTaskProgress(BusGoRecoveredDailyTaskType.Passenger, 1);
                }
                seatedSeats = Mathf.Min(seatedSeats + 1, Data == null ? boardedSeats : Data.Capacity);
                if (!leaveRequested && IsFull && seatedSeats >= (Data == null ? boardedSeats : Data.Capacity) && app != null)
                {
                    leaveRequested = true;
                    if (manager != null && !released && !IsCleared)
                    {
                        manager.LeaveParking(this);
                    }
                }
            });
            return true;
        }

        private void RegisterBoardedRole(BusGoRecoveredRoleEntity role)
        {
            if (role != null && !boardedRoles.Contains(role))
            {
                boardedRoles.Add(role);
            }
        }

        private int ReserveSeat()
        {
            var capacity = Data == null ? occupiedSeats.Length : Mathf.Clamp(Data.Capacity, 1, occupiedSeats.Length);
            for (var i = 0; i < capacity; i++)
            {
                if (!occupiedSeats[i])
                {
                    occupiedSeats[i] = true;
                    boardedSeats++;
                    return i;
                }
            }

            boardedSeats++;
            return Mathf.Clamp(boardedSeats - 1, 0, capacity - 1);
        }

        public IEnumerator ShowSeatEmoji(float duration)
        {
            var role = PickSeatEmojiRole();
            if (role != null)
            {
                yield return role.ShowSeatEmoji(duration);
            }
        }

        private BusGoRecoveredRoleEntity PickSeatEmojiRole()
        {
            if (boardedRoles.Count == 0)
            {
                return null;
            }

            var start = UnityEngine.Random.Range(0, boardedRoles.Count);
            for (var guard = 0; guard < boardedRoles.Count; guard++)
            {
                var role = boardedRoles[(start + guard) % boardedRoles.Count];
                if (role != null && role.IsAvailableForSeatEmoji)
                {
                    return role;
                }
            }

            return null;
        }

        public Transform GetSeatAnchor(int index)
        {
            if (binding != null)
            {
                return binding.GetRoleAnchor(index) ?? transform;
            }

            var roleRoot = transform.Find("Root/Role") ?? transform.Find("Role");
            var anchor = roleRoot == null ? null : roleRoot.Find(Mathf.Max(0, index).ToString(CultureInfo.InvariantCulture));
            return anchor == null ? transform : anchor;
        }

        public void BeginClearedExit()
        {
            IsMoving = true;
            IsCleared = true;
            IsParked = false;
            recoveredBoardObstacle = false;
            recoveredSelectableOnBoard = false;
            if (binding != null)
            {
                binding.SetMovingEffects(true);
            }
        }

        internal void PlaceInRecoveredMechanicPool(Transform pool)
        {
            if (pool != null)
            {
                transform.SetParent(pool, false);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                transform.localScale = Vector3.one;
            }
            IsMoving = false;
            IsParked = false;
            recoveredBoardObstacle = false;
            recoveredSelectableOnBoard = false;
            if (binding != null)
            {
                binding.SetMovingEffects(false);
                binding.SetProxyColliderEnabled(false);
                binding.ShowSeats(false, VehicleUsage);
            }
            gameObject.SetActive(false);
        }

        internal void CompleteRecoveredMechanicSpawn()
        {
            IsMoving = false;
            IsParked = false;
            IsCleared = false;
            recoveredBoardObstacle = true;
            recoveredSelectableOnBoard = true;
            if (binding != null)
            {
                binding.SetMovingEffects(false);
                binding.SetProxyColliderEnabled(true);
                binding.ShowSeats(false, VehicleUsage);
                binding.PlayRoofAnimation("RoofCar");
            }
        }

        internal void AttachToRecoveredMechanicPallet(Transform pallet, Quaternion localRotation, Vector3 localScale)
        {
            gameObject.SetActive(true);
            if (pallet != null)
            {
                transform.SetParent(pallet, false);
                transform.localPosition = Vector3.zero;
                transform.localRotation = localRotation;
                transform.localScale = localScale;
            }
            IsMoving = false;
            IsParked = false;
            recoveredBoardObstacle = true;
            recoveredSelectableOnBoard = true;
            if (binding != null)
            {
                binding.SetMovingEffects(false);
                binding.SetProxyColliderEnabled(true);
                binding.ShowSeats(false, VehicleUsage);
                binding.PlayRoofAnimation("RoofCar");
            }
        }

        internal void MarkLeavingRecoveredMechanic()
        {
            recoveredSelectableOnBoard = false;
        }

        internal Vector3 LeftRayOrigin()
        {
            return binding == null ? FallbackRayOrigin(-1f) : binding.LeftRayOrigin(transform, vehicleLength);
        }

        internal Vector3 RightRayOrigin()
        {
            return binding == null ? FallbackRayOrigin(1f) : binding.RightRayOrigin(transform, vehicleLength);
        }

        internal bool TryRaycastRecoveredProxyFootprint(Vector3 origin, Vector3 direction, out float hitDistance)
        {
            hitDistance = 0f;
            return binding != null && binding.TryRaycastProxyFootprint(origin, direction, out hitDistance);
        }

        internal Vector3 RecoveredRayForward()
        {
            return binding == null ? PlanarForward(transform) : binding.RayForward(transform);
        }

        internal bool TryGetRecoveredProxyFootprint(out Vector3 center, out Vector3 forward, out Vector3 right, out float halfWidth, out float halfLength)
        {
            if (binding != null && binding.TryGetProxyFootprint(out center, out forward, out right, out halfWidth, out halfLength))
            {
                return true;
            }

            center = transform.position;
            forward = PlanarForward(transform);
            right = transform.right;
            right.y = 0f;
            if (right.sqrMagnitude <= 0.0001f)
            {
                right = Vector3.Cross(Vector3.up, forward);
            }
            right.Normalize();
            var scale = transform.lossyScale;
            halfWidth = Mathf.Max(0.1f, 0.88f * Mathf.Abs(scale.x)) + 0.04f;
            halfLength = Mathf.Max(0.1f, vehicleLength * 0.5f * Mathf.Abs(scale.z)) + 0.04f;
            return forward.sqrMagnitude > 0.0001f && right.sqrMagnitude > 0.0001f;
        }

        private int VehicleUsage
        {
            get { return Data == null ? 0 : Data.usage; }
        }

        private static Vector3 PlanarForward(Transform transform)
        {
            var forward = transform == null ? Vector3.forward : transform.forward;
            forward.y = 0f;
            return forward.sqrMagnitude <= 0.0001f ? Vector3.zero : forward.normalized;
        }

        private Vector3 FallbackRayOrigin(float side)
        {
            var forward = transform.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude <= 0.0001f ? Vector3.forward : forward.normalized;
            var right = transform.right;
            right.y = 0f;
            right = right.sqrMagnitude <= 0.0001f ? Vector3.right : right.normalized;
            var scale = transform.lossyScale;
            var halfLength = Mathf.Max(0.1f, vehicleLength * 0.5f * Mathf.Abs(scale.z));
            var halfWidth = 0.86f * Mathf.Abs(scale.x);
            return transform.position + forward * halfLength + right * (halfWidth * side);
        }

        public void MarkCleared()
        {
            BeginClearedExit();
            IsMoving = false;
            gameObject.SetActive(false);
        }

        public void PlayBlockedFeedback()
        {
            PlayBlockedFeedback(Mathf.Max(0.45f, vehicleLength * 0.18f), null);
        }

        public void PlayBlockedFeedback(float hitDistance, BusGoRecoveredVehicleEntity hitTarget)
        {
            if (app != null && Application.isPlaying)
            {
                if (blockedRoutine != null)
                {
                    app.StopRunning(blockedRoutine);
                    blockedRoutine = null;
                    RestoreBlockedFeedbackPose();
                }
                blockedRoutine = app.Run(BlockedFeedbackRoutine(hitDistance, hitTarget));
                return;
            }

            if (binding != null)
            {
                binding.PlayBlockedEffect();
            }
            else
            {
                BusGoRecoveredPrefabUtility.PlayAnimationByName(gameObject, "Back");
            }
        }

        private IEnumerator BlockedFeedbackRoutine(float hitDistance, BusGoRecoveredVehicleEntity hitTarget)
        {
            if (released || IsCleared || IsParked)
            {
                yield break;
            }

            IsMoving = true;
            CaptureBlockedFeedbackPose();
            var useLocalFrame = blockedFeedbackParent != null;
            var start = useLocalFrame ? blockedFeedbackStartLocalPosition : blockedFeedbackStartWorldPosition;
            var forward = ResolveBlockedFeedbackForward(useLocalFrame);
            var distance = ResolveBlockedFeedbackDistance(hitDistance);
            var target = start + forward * distance;
            var outDuration = ResolveHitDuration(distance);
            var elapsed = 0f;
            while (elapsed < outDuration)
            {
                if (released || IsCleared || IsParked)
                {
                    ClearBlockedFeedbackPose();
                    blockedRoutine = null;
                    yield break;
                }

                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / outDuration);
                SetBlockedFeedbackPosition(Vector3.LerpUnclamped(start, target, EvaluateCurve01(animData.VehicleToHintCurve, t, t * t)), useLocalFrame);
                yield return null;
            }

            SetBlockedFeedbackPosition(target, useLocalFrame);
            if (binding != null)
            {
                binding.PlayCollisionEffect();
            }
            else
            {
                BusGoRecoveredPrefabUtility.PlayAnimationByName(gameObject, "Back");
            }

            if (hitTarget != null)
            {
                hitTarget.PlayHitReactionFrom(this);
            }

            var delay = Mathf.Max(0f, animData.VehicleToHintDelay);
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            var backDuration = Mathf.Max(0.05f, outDuration * Mathf.Max(0.1f, animData.VehicleTimeHintBack));
            elapsed = 0f;
            while (elapsed < backDuration)
            {
                if (released || IsCleared || IsParked)
                {
                    ClearBlockedFeedbackPose();
                    blockedRoutine = null;
                    yield break;
                }

                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / backDuration);
                SetBlockedFeedbackPosition(Vector3.LerpUnclamped(target, start, EvaluateCurve01(animData.VehicleBackCurve, t, 1f - (1f - t) * (1f - t))), useLocalFrame);
                yield return null;
            }

            SetBlockedFeedbackPosition(start, useLocalFrame);
            var effectHold = Mathf.Max(0f, animData.CollideEffDestroyDelay - backDuration - delay);
            if (effectHold > 0f)
            {
                yield return new WaitForSeconds(effectHold);
            }
            if (binding != null)
            {
                binding.StopBlockedEffect();
            }
            if (!released && !IsCleared && !IsParked)
            {
                IsMoving = false;
            }
            ClearBlockedFeedbackPose();
            blockedRoutine = null;
        }

        private void CaptureBlockedFeedbackPose()
        {
            blockedFeedbackParent = transform.parent;
            blockedFeedbackStartLocalPosition = transform.localPosition;
            blockedFeedbackStartWorldPosition = transform.position;
            blockedFeedbackHasPose = true;
        }

        private void RestoreBlockedFeedbackPose()
        {
            if (!blockedFeedbackHasPose)
            {
                return;
            }

            if (blockedFeedbackParent != null)
            {
                if (transform.parent != blockedFeedbackParent && !released && !IsCleared && !IsParked)
                {
                    transform.SetParent(blockedFeedbackParent, true);
                }

                if (transform.parent == blockedFeedbackParent)
                {
                    transform.localPosition = blockedFeedbackStartLocalPosition;
                }
                else
                {
                    transform.position = blockedFeedbackParent.TransformPoint(blockedFeedbackStartLocalPosition);
                }
            }
            else
            {
                transform.position = blockedFeedbackStartWorldPosition;
            }
            ClearBlockedFeedbackPose();
        }

        private void ClearBlockedFeedbackPose()
        {
            blockedFeedbackHasPose = false;
            blockedFeedbackParent = null;
        }

        internal void DebugBeginBlockedFeedbackForValidation()
        {
            CaptureBlockedFeedbackPose();
            IsMoving = true;
        }

        internal void DebugOffsetBlockedFeedbackForValidation(float distance)
        {
            if (!blockedFeedbackHasPose)
            {
                CaptureBlockedFeedbackPose();
            }

            var useLocalFrame = blockedFeedbackParent != null;
            var start = useLocalFrame ? blockedFeedbackStartLocalPosition : blockedFeedbackStartWorldPosition;
            SetBlockedFeedbackPosition(start + ResolveBlockedFeedbackForward(useLocalFrame) * Mathf.Max(0f, distance), useLocalFrame);
        }

        internal void DebugRestoreBlockedFeedbackForValidation()
        {
            RestoreBlockedFeedbackPose();
            IsMoving = false;
        }

        private Vector3 ResolveBlockedFeedbackForward(bool useLocalFrame)
        {
            var forward = RecoveredRayForward();
            if (!useLocalFrame || blockedFeedbackParent == null)
            {
                return forward;
            }

            forward = blockedFeedbackParent.InverseTransformDirection(forward);
            forward.y = 0f;
            return forward.sqrMagnitude <= 0.0001f ? Vector3.forward : forward.normalized;
        }

        private static float ResolveBlockedFeedbackDistance(float hitDistance)
        {
            if (float.IsNaN(hitDistance) || float.IsInfinity(hitDistance))
            {
                return 0.05f;
            }

            var distance = hitDistance - 0.02f;
            if (distance <= 0.01f)
            {
                return Mathf.Clamp(hitDistance, 0.05f, 0.25f);
            }
            return Mathf.Clamp(distance, 0.05f, 35f);
        }

        private void SetBlockedFeedbackPosition(Vector3 position, bool useLocalFrame)
        {
            if (useLocalFrame && blockedFeedbackParent != null)
            {
                if (transform.parent == blockedFeedbackParent)
                {
                    transform.localPosition = position;
                }
                else
                {
                    transform.position = blockedFeedbackParent.TransformPoint(position);
                }
            }
            else
            {
                transform.position = position;
            }
        }

        private float ResolveHitDuration(float distance)
        {
            var speed = Mathf.Max(0.01f, animData.VehicleHintSpeedV0);
            var acceleration = Mathf.Max(0.01f, animData.VehicleHintSpeedA);
            return Mathf.Clamp((Mathf.Sqrt(speed * speed + 2f * acceleration * Mathf.Max(0.01f, distance)) - speed) / acceleration, 0.04f, 0.35f);
        }

        private static float EvaluateCurve01(AnimationCurve curve, float time, float fallback)
        {
            if (curve == null || curve.length == 0)
            {
                return fallback;
            }

            return Mathf.Clamp01(curve.Evaluate(time));
        }

        private void PlayHitReactionFrom(BusGoRecoveredVehicleEntity source)
        {
            if (binding == null || source == null)
            {
                return;
            }

            var sourceForward = source.RecoveredRayForward();
            sourceForward.y = 0f;
            var targetForward = RecoveredRayForward();
            targetForward.y = 0f;
            if (sourceForward.sqrMagnitude <= 0.0001f || targetForward.sqrMagnitude <= 0.0001f)
            {
                binding.PlayRootAnimation("Back");
                return;
            }

            sourceForward.Normalize();
            targetForward.Normalize();
            var cross = sourceForward.z * targetForward.x - sourceForward.x * targetForward.z;
            if (cross > 0.5f)
            {
                binding.PlayRootAnimation("Right");
            }
            else if (cross < -0.5f)
            {
                binding.PlayRootAnimation("Left");
            }
            else
            {
                binding.PlayRootAnimation("Back");
            }
        }

        private void UpdateDoorPos(bool open)
        {
            if (binding == null || binding.DoorTrans == null || app == null)
            {
                return;
            }

            if (doorRoutine != null)
            {
                app.StopRunning(doorRoutine);
            }
            doorRoutine = app.Run(AnimateDoor(open));
        }

        private IEnumerator AnimateDoor(bool open)
        {
            if (binding == null || binding.DoorTrans == null)
            {
                yield break;
            }

            var door = binding.DoorTrans;
            var baseScale = Vector3.one;
            var targetScale = open ? new Vector3(1f, 1f, 0.25f) : Vector3.one;
            var startScale = door.localScale;
            var elapsed = 0f;
            const float duration = 0.12f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                door.localScale = Vector3.Lerp(startScale, targetScale, t);
                yield return null;
            }
            door.localScale = open ? targetScale : baseScale;
        }

        private void OnDestroy()
        {
            released = true;
            if (doorRoutine != null && app != null)
            {
                app.StopRunning(doorRoutine);
                doorRoutine = null;
            }
            if (blockedRoutine != null && app != null)
            {
                app.StopRunning(blockedRoutine);
                blockedRoutine = null;
            }
            boardedRoles.Clear();
        }

        private void EnsureCollider()
        {
            if (GetComponentInChildren<Collider>() != null)
            {
                return;
            }

            var collider = gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(2.2f, 1.4f, vehicleLength);
            collider.center = new Vector3(0f, 0.7f, 0f);
        }
    }

    public sealed class BusGoOriginalVehicleProxy : MonoBehaviour
    {
        private BusGoRecoveredVehicleEntity vehicle;

        public void Initialize(BusGoRecoveredVehicleEntity entity)
        {
            vehicle = entity;
        }

        private void OnMouseDown()
        {
            if (vehicle != null)
            {
                vehicle.SelectFromProxy();
            }
        }
    }

    internal sealed class BusGoRecoveredRoleManager
    {
        private const int VisibleQueueCount = 24;
        private readonly BusGoOriginalFlowController app;
        private readonly List<int> queueColors = new List<int>();
        private readonly List<BusGoRecoveredRoleEntity> visibleRoles = new List<BusGoRecoveredRoleEntity>();
        private BusGoRecoveredLevelSceneController controller;
        private GameObject sceneAnchor;
        private GameObject rolePrefab;
        private Transform bornTrans;
        private Transform boardingTrans;
        private Transform boardingTrans2;
        private Transform rootTrans;
        private Transform queueRoot;
        private Transform[] queueAnchors;
        private TMP_Text countTmp;
        private TextMesh countTextMesh;
        private BusGoRecoveredSceneAnimData animData;
        private BusGoRecoveredColorPalette palette;
        private BusGoRecoveredPassengerGeneratorConfig passengerConfig = BusGoRecoveredPassengerGeneratorConfig.Default;
        private Coroutine pollingRoutine;
        private Coroutine colorRefreshRoutine;
        private Coroutine vipBoardingRoutine;
        private Coroutine queueEmojiRoutine;
        private readonly List<int> activeColors = new List<int>();
        private int levelColorCount;
        private int refreshColorCursor;
        private BusGoLevelData currentLevel;
        private Dictionary<int, BusGoVehicleData> currentVehicleDataById;

        public BusGoRecoveredRoleManager(BusGoOriginalFlowController owner)
        {
            app = owner;
        }

        public int QueueCount { get { return queueColors.Count; } }
        public Quaternion QueueRoleRotation { get { return Quaternion.Euler(0f, 180f, 0f); } }
        public bool HasActiveBoarding { get { return pollingRoutine != null || vipBoardingRoutine != null; } }

        public void CusStart(BusGoRecoveredLevelSceneController levelController, GameObject anchor, GameObject prefab, BusGoRecoveredSceneAnimData sceneAnimData, BusGoRecoveredColorPalette colorPalette, BusGoRecoveredPassengerGeneratorConfig generatorConfig)
        {
            controller = levelController;
            sceneAnchor = anchor;
            rolePrefab = prefab;
            animData = sceneAnimData;
            palette = colorPalette;
            passengerConfig = generatorConfig ?? BusGoRecoveredPassengerGeneratorConfig.Default;
            bornTrans = Find("Role/Anchor/Born") ?? Find("Role/Born");
            boardingTrans = Find("Role/Anchor/Borading1") ?? Find("Role/Anchor/Boarding1") ?? Find("Role/Borading1") ?? Find("Role/Boarding1");
            boardingTrans2 = Find("Role/Anchor/Borading2") ?? Find("Role/Anchor/Boarding2") ?? Find("Role/Borading2") ?? Find("Role/Boarding2");
            rootTrans = Find("Role/Root") ?? Find("Role");
            queueRoot = Find("Role/Anchor/Queue") ?? Find("Role/Queue");
            queueAnchors = new Transform[VisibleQueueCount];
            for (var i = 0; i < queueAnchors.Length; i++)
            {
                queueAnchors[i] = queueRoot == null ? null : queueRoot.Find(i.ToString(CultureInfo.InvariantCulture));
            }

            var num = Find("Role/Num");
            if (num != null)
            {
                countTmp = num.GetComponentInChildren<TMP_Text>(true);
                countTextMesh = num.GetComponentInChildren<TextMesh>(true);
            }
        }

        public void Initialize(BusGoLevelData level, Dictionary<int, BusGoVehicleData> vehicleDataById)
        {
            StopPolling();
            StopVipBoarding();
            StopQueueEmojiLoop();
            ClearVisibleRoles();
            queueColors.Clear();
            currentLevel = level;
            currentVehicleDataById = vehicleDataById;
            levelColorCount = level == null ? 0 : level.colorNum;
            refreshColorCursor = 0;
            BuildActiveColors(level);
            queueColors.AddRange(BusGoRecoveredPassengerGenerator.BuildInitialQueue(level, vehicleDataById, passengerConfig));

            RefreshVisibleQueue();
            StartQueueEmojiLoop();
        }

        public void PlayStartAnim()
        {
            for (var i = 0; i < visibleRoles.Count; i++)
            {
                if (visibleRoles[i] != null)
                {
                    BusGoRecoveredPrefabUtility.PlayAnimations(visibleRoles[i].gameObject);
                }
            }
        }

        public int PeekColor()
        {
            return queueColors.Count == 0 ? 0 : queueColors[0];
        }

        public int[] GetQueueColorSnapshot()
        {
            return queueColors.ToArray();
        }

        public bool ArrangePassengerForParkedVehicle(List<BusGoRecoveredVehicleEntity> parked)
        {
            if (queueColors.Count <= 1)
            {
                return true;
            }

            var front = new List<int>();
            for (var i = 0; i < parked.Count; i++)
            {
                var vehicle = parked[i];
                if (vehicle == null || !vehicle.HasFreeSeat)
                {
                    continue;
                }

                var needed = vehicle.RemainingSeats;
                for (var j = 0; j < queueColors.Count && needed > 0; j++)
                {
                    if (queueColors[j] == vehicle.Data.color)
                    {
                        var color = queueColors[j];
                        queueColors.RemoveAt(j);
                        front.Add(color);
                        needed--;
                        j--;
                    }
                }
            }

            if (front.Count == 0)
            {
                return false;
            }

            queueColors.InsertRange(0, front);
            RefreshVisibleQueue();
            Polling();
            return true;
        }

        public bool RefreshVisiblePassengerColors()
        {
            if (queueColors.Count == 0 || visibleRoles.Count == 0)
            {
                return false;
            }

            var count = Mathf.Min(queueColors.Count, Mathf.Min(visibleRoles.Count, VisibleQueueCount));
            if (count <= 0)
            {
                return false;
            }

            var targetColors = BuildPassengerRefreshTargets(count);
            if (targetColors.Count == 0)
            {
                return false;
            }

            StopPolling();
            StopVipBoarding();
            if (colorRefreshRoutine != null)
            {
                app.StopRunning(colorRefreshRoutine);
                colorRefreshRoutine = null;
            }
            colorRefreshRoutine = app.Run(RefreshVisiblePassengerColorsRoutine(targetColors, count));
            return true;
        }

        public bool PrepareVipBoarding(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || vehicle.Data == null || vehicle.RemainingSeats <= 0 || queueColors.Count == 0 || visibleRoles.Count == 0)
            {
                return false;
            }

            StopPolling();
            StopVipBoarding();
            if (colorRefreshRoutine != null)
            {
                app.StopRunning(colorRefreshRoutine);
                colorRefreshRoutine = null;
            }

            var count = Mathf.Min(queueColors.Count, Mathf.Min(visibleRoles.Count, VisibleQueueCount));
            var vipSeats = Mathf.Min(vehicle.RemainingSeats, count);
            var targets = BusGoRecoveredPassengerGenerator.SelectVipWindow(queueColors, count, vehicle.Data.color, vipSeats, activeColors, passengerConfig);
            if (targets.Count == 0)
            {
                return false;
            }

            CommitPassengerRefreshTargets(targets);
            return true;
        }

        public void RequestVipBoarding(BusGoRecoveredVehicleEntity vehicle)
        {
            if (vehicle == null || vehicle.Data == null || vehicle.IsCleared || !vehicle.IsParked)
            {
                Polling();
                return;
            }

            StopPolling();
            StopVipBoarding();
            if (colorRefreshRoutine != null)
            {
                app.StopRunning(colorRefreshRoutine);
                colorRefreshRoutine = null;
            }

            vipBoardingRoutine = app.Run(VipBoardingRoutine(vehicle));
        }

        private IEnumerator VipBoardingRoutine(BusGoRecoveredVehicleEntity vehicle)
        {
            var wait = new WaitForSeconds(Mathf.Max(0.01f, animData.BoardingInterval));
            while (vehicle != null && vehicle.HasFreeSeat && queueColors.Count > 0)
            {
                var color = vehicle.Data == null ? 0 : vehicle.Data.color;
                if (color <= 0)
                {
                    break;
                }

                ApplyPassengerRefreshTarget(0, color);
                var role = DequeueRoleForBoarding(color);
                if (role == null)
                {
                    break;
                }

                if (!controller.RequestBoardingToVehicle(vehicle, role))
                {
                    ReturnRoleToQueueFront(role, color);
                    break;
                }

                queueColors.RemoveAt(0);
                AdvanceVisibleQueue();
                app.PlayGetInTheCarSound();
                yield return wait;
            }

            vipBoardingRoutine = null;
            UpdateCount();
            if (queueColors.Count > 0)
            {
                Polling();
            }
            controller.CheckCompletion();
        }

        private IEnumerator RefreshVisiblePassengerColorsRoutine(List<int> targetColors, int count)
        {
            var times = Mathf.Max(1, animData.RoleRefreshTimes);
            var wait = new WaitForSeconds(Mathf.Max(0.01f, animData.RoleRefreshInterval));
            for (var round = 0; round < times - 1; round++)
            {
                for (var i = 0; i < count; i++)
                {
                    if (i < visibleRoles.Count && visibleRoles[i] != null)
                    {
                        var randomColor = PickRuntimeRoleColor(visibleRoles[i].Color);
                        visibleRoles[i].PlayRecoveredRefreshColorAnim(randomColor, palette.GetRoleColor(randomColor));
                    }
                }
                yield return wait;
            }

            CommitPassengerRefreshTargets(targetColors);

            colorRefreshRoutine = null;
            Polling();
        }

        private void CommitPassengerRefreshTargets(List<int> targetColors)
        {
            if (targetColors == null)
            {
                return;
            }

            var count = Mathf.Min(targetColors.Count, queueColors.Count);
            if (count <= 0)
            {
                return;
            }

            var selected = new List<int>(count);
            for (var i = 0; i < count; i++)
            {
                selected.Add(targetColors[i]);
            }

            BusGoRecoveredPassengerGenerator.CommitFrontWindow(queueColors, selected);
            var visibleCount = Mathf.Min(selected.Count, visibleRoles.Count);
            for (var i = 0; i < visibleCount; i++)
            {
                ApplyPassengerRefreshTarget(i, selected[i]);
            }
        }

        private void ApplyPassengerRefreshTarget(int index, int targetColor)
        {
            if (targetColor <= 0 || index < 0 || index >= queueColors.Count)
            {
                return;
            }

            queueColors[index] = targetColor;
            if (index < visibleRoles.Count && visibleRoles[index] != null)
            {
                visibleRoles[index].UpdateRecoveredColor(targetColor, palette.GetRoleColor(targetColor));
            }
        }

        private int PickRuntimeRoleColor(int avoidColor)
        {
            if (activeColors.Count == 0)
            {
                return Mathf.Max(1, avoidColor);
            }

            for (var guard = 0; guard < activeColors.Count; guard++)
            {
                var color = activeColors[refreshColorCursor % activeColors.Count];
                refreshColorCursor++;
                if (activeColors.Count <= 1 || color != avoidColor)
                {
                    return color;
                }
            }

            return activeColors[0];
        }

        private List<int> BuildPassengerRefreshTargets(int count)
        {
            return BusGoRecoveredPassengerGenerator.SelectInitialOrderWindow(currentLevel, currentVehicleDataById, queueColors, count, activeColors, passengerConfig);
        }

        public List<int> DebugBuildPassengerRefreshTargets(int count)
        {
            return BuildPassengerRefreshTargets(Mathf.Min(Mathf.Max(0, count), queueColors.Count));
        }

        public bool DebugApplyPassengerRefreshImmediate()
        {
            if (queueColors.Count == 0 || visibleRoles.Count == 0)
            {
                return false;
            }

            var count = Mathf.Min(queueColors.Count, Mathf.Min(visibleRoles.Count, VisibleQueueCount));
            var targets = BuildPassengerRefreshTargets(count);
            if (targets.Count == 0)
            {
                return false;
            }

            CommitPassengerRefreshTargets(targets);
            Polling();
            return true;
        }

        private Dictionary<int, int> BuildParkedVehicleDemand()
        {
            var demand = new Dictionary<int, int>();
            var parked = controller.GetParkedVehiclesForPassengerRefresh();
            for (var i = 0; i < parked.Count; i++)
            {
                var vehicle = parked[i];
                if (vehicle == null || vehicle.Data == null || !vehicle.HasFreeSeat)
                {
                    continue;
                }

                int count;
                demand[vehicle.Data.color] = demand.TryGetValue(vehicle.Data.color, out count) ? count + vehicle.RemainingSeats : vehicle.RemainingSeats;
            }
            return demand;
        }

        private static int SelectDemandColor(Dictionary<int, int> demand, int fallback)
        {
            var bestColor = fallback;
            var bestScore = 0;
            foreach (var item in demand)
            {
                if (item.Value > bestScore)
                {
                    bestColor = item.Key;
                    bestScore = item.Value;
                }
            }

            if (bestScore <= 0)
            {
                return fallback;
            }

            demand[bestColor] = bestScore - 1;
            return bestColor;
        }

        private void BuildActiveColors(BusGoLevelData level)
        {
            activeColors.Clear();
            if (level != null)
            {
                level.CollectActiveColors(activeColors);
            }

            if (activeColors.Count == 0 && levelColorCount > 0)
            {
                for (var i = 1; i <= levelColorCount; i++)
                {
                    activeColors.Add(i);
                }
            }
        }

        public void Polling()
        {
            if (pollingRoutine != null || vipBoardingRoutine != null)
            {
                return;
            }

            pollingRoutine = app.Run(PollingRoutine());
        }

        private IEnumerator PollingRoutine()
        {
            while (queueColors.Count > 0)
            {
                var color = queueColors[0];
                if (!controller.CanBoardColor(color))
                {
                    break;
                }

                var probe = DequeueRoleForBoarding(color);
                if (probe == null)
                {
                    break;
                }

                if (!controller.RequestBoarding(probe))
                {
                    ReturnRoleToQueueFront(probe, color);
                    break;
                }

                queueColors.RemoveAt(0);
                AdvanceVisibleQueue();
                app.PlayGetInTheCarSound();
                yield return new WaitForSeconds(animData.BoardingInterval);
            }

            pollingRoutine = null;
            UpdateCount();
            controller.CheckCompletion();
        }

        private BusGoRecoveredRoleEntity DequeueRoleForBoarding(int color)
        {
            var role = visibleRoles.Count > 0 ? visibleRoles[0] : null;
            if (role != null)
            {
                visibleRoles.RemoveAt(0);
                role.UpdateRecoveredColor(color, palette.GetRoleColor(color));
                return role;
            }

            return InstantiateRole(color, bornTrans == null ? rootTrans : bornTrans, rootTrans);
        }

        private void ReturnRoleToQueueFront(BusGoRecoveredRoleEntity role, int color)
        {
            if (role == null)
            {
                return;
            }

            role.UpdateRecoveredColor(color, palette.GetRoleColor(color));
            if (!visibleRoles.Contains(role))
            {
                visibleRoles.Insert(0, role);
            }
            role.MoveOnQueue(GetQueueAnchor(0), animData.RoleQueueScale);
        }

        private void RefreshVisibleQueue()
        {
            ClearVisibleRoles();
            var count = Mathf.Min(queueColors.Count, VisibleQueueCount);
            for (var i = 0; i < count; i++)
            {
                var anchor = queueAnchors[i] != null ? queueAnchors[i] : rootTrans;
                var role = InstantiateRole(queueColors[i], anchor, rootTrans);
                if (role != null)
                {
                    role.transform.position = anchor == null ? Vector3.zero : anchor.position;
                    role.transform.rotation = QueueRoleRotation;
                    role.transform.localScale = animData.RoleQueueScale;
                    visibleRoles.Add(role);
                }
            }
            UpdateCount();
        }

        private void AdvanceVisibleQueue()
        {
            var visibleCount = Mathf.Min(queueColors.Count, VisibleQueueCount);
            for (var i = visibleRoles.Count - 1; i >= visibleCount; i--)
            {
                if (visibleRoles[i] != null)
                {
                    BusGoRecoveredPrefabUtility.DestroyRuntimeObject(visibleRoles[i].gameObject);
                }
                visibleRoles.RemoveAt(i);
            }

            for (var i = 0; i < visibleRoles.Count; i++)
            {
                var role = visibleRoles[i];
                var anchor = GetQueueAnchor(i);
                if (role != null)
                {
                    role.MoveOnQueue(anchor, animData.RoleQueueScale);
                }
            }

            for (var i = visibleRoles.Count; i < visibleCount; i++)
            {
                var spawn = bornTrans == null ? GetQueueAnchor(i) : bornTrans;
                var role = InstantiateRole(queueColors[i], spawn, rootTrans);
                if (role != null)
                {
                    visibleRoles.Add(role);
                    role.MoveOnQueue(GetQueueAnchor(i), animData.RoleQueueScale);
                }
            }

            UpdateCount();
        }

        private Transform GetQueueAnchor(int index)
        {
            if (queueAnchors != null && index >= 0 && index < queueAnchors.Length && queueAnchors[index] != null)
            {
                return queueAnchors[index];
            }
            return rootTrans;
        }

        private BusGoRecoveredRoleEntity InstantiateRole(int color, Transform at, Transform parent)
        {
            if (rolePrefab == null)
            {
                return null;
            }

            var go = BusGoRecoveredPrefabUtility.Instantiate(rolePrefab, parent == null ? null : parent);
            go.name = "Role_C" + color.ToString(CultureInfo.InvariantCulture);
            if (at != null)
            {
                go.transform.position = at.position;
                go.transform.rotation = QueueRoleRotation;
            }
            go.transform.localScale = animData.RoleQueueScale;
            var entity = go.GetComponent<BusGoRecoveredRoleEntity>();
            if (entity == null)
            {
                entity = go.AddComponent<BusGoRecoveredRoleEntity>();
            }
            entity.Initialize(app, this, color, animData);
            BusGoRecoveredMaterialApplier.ApplyRole(go, palette.GetRoleColor(color));
            return entity;
        }

        public List<Transform> GetBoardingWaypoints(Vector3 rolePosition)
        {
            var path = new List<Transform>();
            if (boardingTrans != null)
            {
                path.Add(boardingTrans);
            }
            if (boardingTrans2 != null)
            {
                path.Add(boardingTrans2);
            }
            return path;
        }

        private void AppendVehiclePassengers(BusGoVehicleData vehicle)
        {
            for (var i = 0; i < vehicle.Capacity; i++)
            {
                queueColors.Add(vehicle.color);
            }
        }

        private void ClearVisibleRoles()
        {
            StopQueueEmojiLoop();
            if (colorRefreshRoutine != null)
            {
                app.StopRunning(colorRefreshRoutine);
                colorRefreshRoutine = null;
            }
            for (var i = 0; i < visibleRoles.Count; i++)
            {
                if (visibleRoles[i] != null)
                {
                    BusGoRecoveredPrefabUtility.DestroyRuntimeObject(visibleRoles[i].gameObject);
                }
            }
            visibleRoles.Clear();
        }

        private void StopPolling()
        {
            if (pollingRoutine != null)
            {
                app.StopRunning(pollingRoutine);
                pollingRoutine = null;
            }
        }

        private void StopVipBoarding()
        {
            if (vipBoardingRoutine != null)
            {
                app.StopRunning(vipBoardingRoutine);
                vipBoardingRoutine = null;
            }
        }

        private void StartQueueEmojiLoop()
        {
            StopQueueEmojiLoop();
            if (app == null || queueColors.Count == 0)
            {
                return;
            }

            queueEmojiRoutine = app.Run(QueueEmojiRoutine());
        }

        private void StopQueueEmojiLoop()
        {
            if (queueEmojiRoutine != null)
            {
                app.StopRunning(queueEmojiRoutine);
                queueEmojiRoutine = null;
            }
        }

        private IEnumerator QueueEmojiRoutine()
        {
            while (queueColors.Count > 0)
            {
                var min = Mathf.Max(0.1f, animData.EmojiRefreshIntervalMinMs * 0.001f);
                var max = Mathf.Max(min, animData.EmojiRefreshIntervalMaxMs * 0.001f);
                yield return new WaitForSeconds(UnityEngine.Random.Range(min, max));

                var role = PickQueueEmojiRole();
                if (role != null)
                {
                    yield return role.ShowQueueEmoji(UnityEngine.Random.Range(0.85f, 1.25f));
                }
            }

            queueEmojiRoutine = null;
        }

        private BusGoRecoveredRoleEntity PickQueueEmojiRole()
        {
            if (visibleRoles.Count == 0)
            {
                return null;
            }

            var count = Mathf.Min(visibleRoles.Count, 14);
            var start = UnityEngine.Random.Range(0, count);
            for (var guard = 0; guard < count; guard++)
            {
                var index = (start + guard) % count;
                var role = visibleRoles[index];
                if (role != null && role.IsAvailableForQueueEmoji)
                {
                    return role;
                }
            }

            return null;
        }

        private void UpdateCount()
        {
            var value = queueColors.Count.ToString(CultureInfo.InvariantCulture);
            if (countTmp != null)
            {
                countTmp.text = value;
                countTmp.SetAllDirty();
            }
            if (countTextMesh != null)
            {
                countTextMesh.text = value;
            }
        }

        private Transform Find(string path)
        {
            return sceneAnchor == null ? null : sceneAnchor.transform.Find(path);
        }
    }

    public sealed class BusGoRecoveredRoleEntity : MonoBehaviour
    {
        private BusGoOriginalFlowController app;
        private BusGoRecoveredRoleManager manager;
        private BusGoRecoveredSceneAnimData animData;
        private Animator animator;
        private Action moveCompleted;
        private Coroutine queueMoveRoutine;
        private Coroutine seatMoveRoutine;
        private Coroutine idleRoutine;
        private Coroutine emojiRoutine;
        private Transform emojiTrans;
        private GameObject emojiInstance;
        private bool released;
        private int moveGeneration;
        private bool seated;

        private const float RecoveredEmojiScaleMultiplier = 1f;
        private static readonly string[] QueueIdleTriggers = { "Idle1", "Idle2" };
        private static readonly string[] SeatIdleTriggers = { "SitIdle0" };
        private static readonly string[] QueueEmojiNames = { "Anger", "Angry", "Cry", "Sad" };
        private static readonly string[] SeatEmojiNames = { "Happy", "Laugh", "Loving", "Proud" };

        public int Color { get; private set; }
        public bool IsAvailableForQueueEmoji
        {
            get
            {
                return !released
                    && this != null
                    && !seated
                    && queueMoveRoutine == null
                    && seatMoveRoutine == null
                    && gameObject.activeInHierarchy;
            }
        }
        public bool IsAvailableForSeatEmoji
        {
            get
            {
                return !released
                    && this != null
                    && seated
                    && queueMoveRoutine == null
                    && seatMoveRoutine == null
                    && gameObject.activeInHierarchy;
            }
        }

        internal void Initialize(BusGoOriginalFlowController owner, BusGoRecoveredRoleManager roleManager, int color, BusGoRecoveredSceneAnimData sceneAnimData)
        {
            app = owner;
            manager = roleManager;
            Color = color;
            animData = sceneAnimData;
            animator = GetComponentInChildren<Animator>(true);
            emojiTrans = FindDescendant(transform, "Emoji");
            SetActive(emojiTrans, false);
            released = false;
            moveGeneration = 0;
            seated = false;
            BusGoRecoveredPrefabUtility.PlayAnimations(gameObject);
            EnterQueueIdle();
        }

        public void StartMove(Transform target)
        {
            StartMove(target, null);
        }

        public void StartMove(Transform target, Action completed)
        {
            StartMove(target, null, completed);
        }

        public void StartMove(Transform target, Transform doorWaypoint, Action completed)
        {
            moveCompleted = completed;
            if (app != null)
            {
                StopIdleRoutine();
                StopEmoji();
                StopRoutine(ref queueMoveRoutine);
                StopRoutine(ref seatMoveRoutine);
                var generation = ++moveGeneration;
                seatMoveRoutine = app.Run(MoveToSeat(target, doorWaypoint, generation));
            }
        }

        public void MoveOnQueue(Transform target, Vector3 targetScale)
        {
            if (app != null)
            {
                StopIdleRoutine();
                StopEmoji();
                StopRoutine(ref queueMoveRoutine);
                var generation = ++moveGeneration;
                queueMoveRoutine = app.Run(MoveToQueue(target, targetScale, generation));
            }
        }

        public void UpdateRecoveredColor(int color, BusGoRecoveredMaterialConfig config)
        {
            Color = color;
            BusGoRecoveredMaterialApplier.ApplyRole(gameObject, config);
        }

        public void PlayRecoveredRefreshColorAnim(int color, BusGoRecoveredMaterialConfig config)
        {
            BusGoRecoveredMaterialApplier.ApplyRole(gameObject, config);
        }

        private IEnumerator MoveToQueue(Transform target, Vector3 targetScale, int generation)
        {
            if (!IsMoveAlive(generation) || target == null)
            {
                yield break;
            }

            StopIdleRoutine();
            seated = false;
            PlayRoleState("Run");
            var start = transform.position;
            var startRotation = transform.rotation;
            var targetRotation = manager == null ? target.rotation : manager.QueueRoleRotation;
            var startScale = transform.localScale;
            var distance = Vector3.Distance(start, target.position);
            var duration = animData.RoleMoveOnQueueSpeed <= 0.01f ? 0.16f : Mathf.Max(0.08f, distance / animData.RoleMoveOnQueueSpeed);
            var elapsed = 0f;
            while (elapsed < duration)
            {
                if (!IsMoveAlive(generation) || target == null)
                {
                    yield break;
                }
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                t = t * t * (3f - 2f * t);
                transform.position = Vector3.Lerp(start, target.position, t);
                transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
                transform.localScale = Vector3.Lerp(startScale, targetScale, t);
                yield return null;
            }

            if (!IsMoveAlive(generation) || target == null)
            {
                yield break;
            }
            transform.position = target.position;
            transform.rotation = targetRotation;
            transform.localScale = targetScale;
            EnterQueueIdle();
            if (moveGeneration == generation)
            {
                queueMoveRoutine = null;
            }
        }

        private IEnumerator MoveToSeat(Transform target, Transform doorWaypoint, int generation)
        {
            if (!IsMoveAlive(generation) || target == null)
            {
                yield break;
            }

            StopIdleRoutine();
            seated = false;
            PlayRoleState("Run");
            var startScale = transform.localScale;
            var waypoints = manager == null ? new List<Transform>() : manager.GetBoardingWaypoints(transform.position);
            for (var i = 0; i < waypoints.Count; i++)
            {
                if (waypoints[i] != null)
                {
                    yield return MoveRoleSegment(waypoints[i].position, waypoints[i].rotation, startScale, generation, false);
                }
            }

            if (doorWaypoint != null)
            {
                yield return MoveRoleSegment(doorWaypoint.position, doorWaypoint.rotation, startScale, generation, false);
                if (app != null && IsMoveAlive(generation))
                {
                    app.PlayRoleBoardingEffect(doorWaypoint.position, doorWaypoint.rotation);
                }
            }

            if (!IsMoveAlive(generation) || target == null)
            {
                yield break;
            }

            yield return MoveRoleSegment(target.position, target.rotation, animData.RoleSeatScale, generation);
            if (!IsMoveAlive(generation) || target == null)
            {
                yield break;
            }

            transform.SetParent(target, true);
            transform.position = target.position;
            transform.rotation = target.rotation;
            transform.localScale = animData.RoleSeatScale;
            EnterSeatIdle();
            if (moveGeneration == generation)
            {
                seatMoveRoutine = null;
            }
            var completed = moveCompleted;
            moveCompleted = null;
            if (completed != null)
            {
                completed();
            }
        }

        public IEnumerator ShowSeatEmoji(float duration)
        {
            if (!IsAvailableForSeatEmoji)
            {
                yield break;
            }

            yield return ShowEmoji(duration, true);
        }

        public IEnumerator ShowQueueEmoji(float duration)
        {
            if (!IsAvailableForQueueEmoji)
            {
                yield break;
            }

            yield return ShowEmoji(duration, false);
        }

        private IEnumerator ShowEmoji(float duration, bool seatEmoji)
        {
            if (released || this == null || emojiTrans == null)
            {
                yield break;
            }

            var prefab = PickEmojiPrefab(seatEmoji);
            if (prefab == null)
            {
                yield break;
            }

            StopEmoji();
            if (app != null && Application.isPlaying)
            {
                emojiRoutine = app.Run(EmojiRoutine(prefab, duration));
                yield return emojiRoutine;
            }
            else
            {
                SpawnEmoji(prefab);
            }
        }

        private IEnumerator EmojiRoutine(GameObject prefab, float duration)
        {
            SpawnEmoji(prefab);
            var lifetime = Mathf.Max(0.05f, duration, ResolveEmojiDuration(emojiInstance));
            yield return new WaitForSeconds(lifetime);
            DestroyEmojiInstance();
            emojiRoutine = null;
        }

        private void SpawnEmoji(GameObject prefab)
        {
            if (prefab == null || emojiTrans == null)
            {
                return;
            }

            emojiTrans.gameObject.SetActive(true);
            emojiInstance = BusGoRecoveredPrefabUtility.Instantiate(prefab, emojiTrans);
            if (emojiInstance == null)
            {
                return;
            }

            emojiInstance.name = "RecoveredEmoji_" + prefab.name;
            emojiInstance.transform.localPosition = Vector3.zero;
            emojiInstance.transform.localRotation = Quaternion.identity;
            emojiInstance.transform.localScale = Vector3.one * RecoveredEmojiScaleMultiplier;
            BusGoRecoveredPrefabUtility.PlayAnimations(emojiInstance);
            UpdateEmojiInstanceTransform();
        }

        private static float ResolveEmojiDuration(GameObject emoji)
        {
            if (emoji == null)
            {
                return 0f;
            }

            var skeletons = emoji.GetComponentsInChildren<SkeletonAnimation>(true);
            for (var i = 0; i < skeletons.Length; i++)
            {
                var skeleton = skeletons[i];
                if (skeleton == null || skeleton.Skeleton == null || skeleton.Skeleton.Data == null)
                {
                    continue;
                }

                var animationName = string.IsNullOrWhiteSpace(skeleton.AnimationName) ? "Expression" : skeleton.AnimationName;
                var animation = skeleton.Skeleton.Data.FindAnimation(animationName);
                if (animation != null && animation.Duration > 0f)
                {
                    return animation.Duration;
                }
            }

            return 0f;
        }

        private void StopEmoji()
        {
            if (emojiRoutine != null && app != null)
            {
                app.StopRunning(emojiRoutine);
            }
            emojiRoutine = null;
            DestroyEmojiInstance();
        }

        private void DestroyEmojiInstance()
        {
            if (emojiInstance != null)
            {
                BusGoRecoveredPrefabUtility.DestroyRuntimeObject(emojiInstance);
                emojiInstance = null;
            }
            SetActive(emojiTrans, false);
        }

        private GameObject PickEmojiPrefab(bool seatEmoji)
        {
            var prefabs = app == null ? null : app.EmojiPrefabs;
            if (prefabs == null || prefabs.Length == 0)
            {
                return null;
            }

            var preferred = seatEmoji ? SeatEmojiNames : QueueEmojiNames;
            for (var guard = 0; guard < preferred.Length; guard++)
            {
                var name = preferred[UnityEngine.Random.Range(0, preferred.Length)];
                var match = FindEmojiPrefab(prefabs, name);
                if (match != null)
                {
                    return match;
                }
            }

            for (var i = 0; i < prefabs.Length; i++)
            {
                if (prefabs[i] != null)
                {
                    return prefabs[i];
                }
            }

            return null;
        }

        private static GameObject FindEmojiPrefab(GameObject[] prefabs, string name)
        {
            if (prefabs == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            for (var i = 0; i < prefabs.Length; i++)
            {
                if (prefabs[i] != null && string.Equals(prefabs[i].name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return prefabs[i];
                }
            }

            return null;
        }

        private IEnumerator MoveRoleSegment(Vector3 targetPosition, Quaternion targetRotation, Vector3 targetScale, int generation, bool snapToTargetRotation = true)
        {
            if (!IsMoveAlive(generation))
            {
                yield break;
            }

            var start = transform.position;
            var startScale = transform.localScale;
            var distance = Vector3.Distance(start, targetPosition);
            var duration = animData.RoleMoveToCarSpeed <= 0.01f ? 0.22f : Mathf.Max(0.08f, distance / animData.RoleMoveToCarSpeed);
            var elapsed = 0f;
            var travelDirection = targetPosition - start;
            var finalRotation = travelDirection.sqrMagnitude > 0.001f ? Quaternion.LookRotation(travelDirection.normalized, Vector3.up) : targetRotation;
            var rotateResponsiveness = Mathf.Max(1f, animData.RoleRotateSpeed);
            while (elapsed < duration)
            {
                if (!IsMoveAlive(generation))
                {
                    yield break;
                }
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                t = t * t * (3f - 2f * t);
                transform.position = Vector3.Lerp(start, targetPosition, t);
                var desiredRotation = snapToTargetRotation && t > 0.92f ? targetRotation : finalRotation;
                var rotationBlend = 1f - Mathf.Exp(-rotateResponsiveness * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationBlend);
                transform.localScale = Vector3.Lerp(startScale, targetScale, t);
                yield return null;
            }

            if (!IsMoveAlive(generation))
            {
                yield break;
            }
            transform.position = targetPosition;
            transform.rotation = snapToTargetRotation ? targetRotation : finalRotation;
            transform.localScale = targetScale;
        }

        private bool IsMoveAlive(int generation)
        {
            return !released && this != null && moveGeneration == generation;
        }

        private void StopRoutine(ref Coroutine routine)
        {
            if (routine != null && app != null)
            {
                app.StopRunning(routine);
            }
            routine = null;
        }

        private void OnDestroy()
        {
            released = true;
            moveGeneration++;
            moveCompleted = null;
            StopEmoji();
            StopIdleRoutine();
            StopRoutine(ref queueMoveRoutine);
            StopRoutine(ref seatMoveRoutine);
        }

        private void LateUpdate()
        {
            UpdateEmojiInstanceTransform();
        }

        private void UpdateEmojiInstanceTransform()
        {
            if (emojiInstance == null)
            {
                return;
            }

            var camera = app == null ? Camera.main : app.SceneCamera;
            if (camera == null)
            {
                return;
            }

            var emojiTransform = emojiInstance.transform;
            emojiTransform.LookAt(emojiTransform.position + camera.transform.forward);
        }

        private void EnterQueueIdle()
        {
            seated = false;
            PlayRoleState("Idle0");
            StartIdleRoutine();
        }

        private void EnterSeatIdle()
        {
            seated = true;
            PlayRoleState("Sit");
            StartIdleRoutine();
        }

        private void StartIdleRoutine()
        {
            if (app == null || animator == null || released)
            {
                return;
            }

            StopIdleRoutine();
            idleRoutine = app.Run(IdleGestureRoutine());
        }

        private void StopIdleRoutine()
        {
            StopRoutine(ref idleRoutine);
        }

        private IEnumerator IdleGestureRoutine()
        {
            while (!released && this != null && animator != null)
            {
                yield return new WaitForSeconds(UnityEngine.Random.Range(5f, 30f));
                if (released || this == null || animator == null || !animator.gameObject.activeInHierarchy)
                {
                    continue;
                }

                var triggers = seated ? SeatIdleTriggers : QueueIdleTriggers;
                var trigger = PickAvailableAnimatorTrigger(triggers);
                if (!string.IsNullOrEmpty(trigger))
                {
                    animator.SetTrigger(trigger);
                }
            }
        }

        private string PickAvailableAnimatorTrigger(string[] triggers)
        {
            if (animator == null || triggers == null || triggers.Length == 0)
            {
                return null;
            }

            for (var guard = 0; guard < triggers.Length; guard++)
            {
                var trigger = triggers[UnityEngine.Random.Range(0, triggers.Length)];
                if (HasAnimatorTrigger(trigger))
                {
                    return trigger;
                }
            }

            return null;
        }

        private void PlayRoleState(string stateName)
        {
            if (animator == null || string.IsNullOrEmpty(stateName))
            {
                return;
            }

            animator.enabled = true;
            if (HasAnimatorTrigger(stateName))
            {
                animator.ResetTrigger("Born");
                animator.ResetTrigger("Idle0");
                animator.ResetTrigger("Idle1");
                animator.ResetTrigger("Idle2");
                animator.ResetTrigger("Idle3");
                animator.ResetTrigger("Run");
                animator.ResetTrigger("Sit");
                animator.ResetTrigger("SitIdle0");
                animator.ResetTrigger("SitIdle1");
                animator.SetTrigger(stateName);
                if (animator.gameObject.activeInHierarchy)
                {
                    animator.Update(0f);
                }
                return;
            }

            var fullPathHash = Animator.StringToHash("Base Layer." + stateName);
            if (animator.HasState(0, fullPathHash))
            {
                animator.Play(fullPathHash, 0, 0f);
                if (animator.gameObject.activeInHierarchy)
                {
                    animator.Update(0f);
                }
            }
        }

        private bool HasAnimatorTrigger(string triggerName)
        {
            if (animator == null || string.IsNullOrEmpty(triggerName))
            {
                return false;
            }

            var parameters = animator.parameters;
            for (var i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].type == AnimatorControllerParameterType.Trigger && string.Equals(parameters[i].name, triggerName, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static Transform FindDescendant(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name))
            {
                return null;
            }
            if (root.name == name)
            {
                return root;
            }
            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindDescendant(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private static void SetActive(Transform target, bool active)
        {
            if (target != null)
            {
                target.gameObject.SetActive(active);
            }
        }
    }

    internal sealed class BusGoRecoveredHelicopterManager
    {
        private readonly BusGoOriginalFlowController app;
        private GameObject sceneAnchor;
        private GameObject helicopterPrefab;
        private Transform enterTrans;
        private Transform exitTrans;
        private Transform movingTrans;
        private BusGoRecoveredSceneAnimData animData;

        public BusGoRecoveredHelicopterManager(BusGoOriginalFlowController owner)
        {
            app = owner;
        }

        public void CusStart(BusGoRecoveredLevelSceneController controller, GameObject anchor, GameObject prefab, BusGoRecoveredSceneAnimData sceneAnimData)
        {
            sceneAnchor = anchor;
            helicopterPrefab = prefab;
            animData = sceneAnimData;
            enterTrans = Find("Helicopter/Enter");
            exitTrans = Find("Helicopter/Exit");
            movingTrans = Find("Helicopter/Moving") ?? (sceneAnchor == null ? null : sceneAnchor.transform);
        }

        public void RequestLiftVehicleToParking(BusGoRecoveredVehicleEntity vehicle, Transform target, Action completed)
        {
            app.Run(LiftRoutine(vehicle, target, completed));
        }

        private IEnumerator LiftRoutine(BusGoRecoveredVehicleEntity vehicle, Transform target, Action completed)
        {
            GameObject helicopter = null;
            if (helicopterPrefab != null)
            {
                helicopter = BusGoRecoveredPrefabUtility.Instantiate(helicopterPrefab, movingTrans);
                helicopter.name = "Helicopter_OriginalFlow";
                helicopter.transform.position = enterTrans == null ? vehicle.transform.position + Vector3.up * animData.HelicopterMoveHeight : enterTrans.position;
                BusGoRecoveredPrefabUtility.PlayAnimations(helicopter);
            }

            if (helicopter != null && vehicle != null)
            {
                yield return MoveTransform(helicopter.transform, vehicle.transform.position + Vector3.up * animData.HelicopterMoveHeight, animData.HelicopterMoveSpeed);
            }

            if (vehicle != null && target != null)
            {
                vehicle.BeginMove();
                var liftOffset = Vector3.up * animData.HelicopterMoveHeight;
                yield return MoveTransform(vehicle.transform, vehicle.transform.position + liftOffset, animData.HelicopterMoveSpeed);
                if (helicopter != null)
                {
                    yield return MoveTransforms(vehicle.transform, target.position + liftOffset, helicopter.transform, target.position + liftOffset, animData.HelicopterMoveSpeed);
                }
                else
                {
                    yield return MoveTransform(vehicle.transform, target.position + liftOffset, animData.HelicopterMoveSpeed);
                }
                yield return MoveTransform(vehicle.transform, target.position, animData.HelicopterMoveSpeed);
            }

            if (completed != null)
            {
                completed();
            }

            if (helicopter != null)
            {
                var exit = exitTrans == null ? helicopter.transform.position + Vector3.forward * 6f : exitTrans.position;
                yield return MoveTransform(helicopter.transform, exit, animData.HelicopterMoveSpeed);
                BusGoRecoveredPrefabUtility.DestroyRuntimeObject(helicopter);
            }
        }

        private static IEnumerator MoveTransform(Transform transform, Vector3 target, float speed)
        {
            if (transform == null)
            {
                yield break;
            }
            var start = transform.position;
            var duration = speed <= 0.01f ? 0.35f : Mathf.Max(0.08f, Vector3.Distance(start, target) / speed);
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                transform.position = Vector3.Lerp(start, target, t);
                yield return null;
            }
            transform.position = target;
        }

        private static IEnumerator MoveTransforms(Transform first, Vector3 firstTarget, Transform second, Vector3 secondTarget, float speed)
        {
            if (first == null)
            {
                yield break;
            }
            if (second == null)
            {
                yield return MoveTransform(first, firstTarget, speed);
                yield break;
            }

            var firstStart = first.position;
            var secondStart = second.position;
            var distance = Mathf.Max(Vector3.Distance(firstStart, firstTarget), Vector3.Distance(secondStart, secondTarget));
            var duration = speed <= 0.01f ? 0.35f : Mathf.Max(0.08f, distance / speed);
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                t = t * t * (3f - 2f * t);
                if (first != null)
                {
                    first.position = Vector3.Lerp(firstStart, firstTarget, t);
                }
                if (second != null)
                {
                    second.position = Vector3.Lerp(secondStart, secondTarget, t);
                }
                yield return null;
            }
            if (first != null)
            {
                first.position = firstTarget;
            }
            if (second != null)
            {
                second.position = secondTarget;
            }
        }

        private Transform Find(string path)
        {
            return sceneAnchor == null ? null : sceneAnchor.transform.Find(path);
        }
    }

    internal sealed class BusGoRecoveredUiController
    {
        private readonly BusGoOriginalFlowController app;
        private readonly GameObject uiRootPrefab;
        private readonly GameObject uiHomeBgPrefab;
        private readonly GameObject uiLoginPrefab;
        private readonly GameObject uiGamePrefab;
        private readonly GameObject uiWellDonePrefab;
        private readonly GameObject uiFailPrefab;
        private readonly GameObject uiFailAddParkPrefab;
        private readonly GameObject uiFailSortPassengerPrefab;
        private readonly GameObject uiSettingPrefab;
        private readonly GameObject uiSettingInGamePrefab;
        private readonly GameObject uiLanguagePrefab;
        private readonly GameObject uiPrivacyPrefab;
        private readonly GameObject uiUserRightPrefab;
        private readonly GameObject uiFeedbackPrefab;
        private readonly GameObject uiExitPrefab;
        private readonly GameObject uiReplayPrefab;
        private readonly GameObject uiGamePropPrefab;
        private readonly GameObject uiStorePrefab;
        private readonly GameObject uiRemoveAdPrefab;
        private readonly GameObject uiAdPackPrefab;
        private readonly GameObject uiCheerPackPrefab;
        private readonly GameObject uiStarterPackPrefab;
        private readonly GameObject uiThreeForOnePackPrefab;
        private readonly GameObject uiThreeForOnePrefab;
        private readonly GameObject uiDailyBonusPrefab;
        private readonly GameObject uiDailyRewardPrefab;
        private readonly GameObject uiDailyTaskPrefab;
        private readonly GameObject uiPrizeWheelPrefab;
        private readonly GameObject uiRewardPrefab;
        private readonly GameObject uiRewardChestPrefab;
        private readonly GameObject flyPropPrefab;
        private readonly GameObject uiCollectionPrefab;
        private readonly GameObject uiGuideGaragePrefab;
        private readonly GameObject uiGuideBlindPrefab;
        private readonly GameObject uiGuideConveyPrefab;
        private readonly HashSet<BusGoRecoveredGuideType> shownGuideTypes = new HashSet<BusGoRecoveredGuideType>();
        private GameObject uiRoot;
        private Transform backgroundLayer;
        private Transform mainLayer;
        private Transform middleLayer;
        private GameObject homeBackgroundRoot;
        private GameObject loginRoot;
        private GameObject gameRoot;
        private GameObject popupRoot;
        private GameObject rewardPopupRoot;
        private Coroutine rewardPopupRoutine;
        private TMP_Text levelText;
        private TMP_Text coinText;

        public BusGoRecoveredUiController(
            BusGoOriginalFlowController owner,
            GameObject rootPrefab,
            GameObject homeBgPrefab,
            GameObject loginPrefab,
            GameObject gamePrefab,
            GameObject wellDonePrefab,
            GameObject failPrefab,
            GameObject failAddParkPrefab,
            GameObject failSortPassengerPrefab,
            GameObject settingPrefab,
            GameObject settingInGamePrefab,
            GameObject languagePrefab,
            GameObject privacyPrefab,
            GameObject userRightPrefab,
            GameObject feedbackPrefab,
            GameObject exitPrefab,
            GameObject replayPrefab,
            GameObject gamePropPrefab,
            GameObject storePrefab,
            GameObject removeAdPrefab,
            GameObject adPackPrefab,
            GameObject cheerPackPrefab,
            GameObject starterPackPrefab,
            GameObject threeForOnePackPrefab,
            GameObject threeForOnePrefab,
            GameObject dailyBonusPrefab,
            GameObject dailyRewardPrefab,
            GameObject dailyTaskPrefab,
            GameObject prizeWheelPrefab,
            GameObject rewardPrefab,
            GameObject rewardChestPrefab,
            GameObject recoveredFlyPropPrefab,
            GameObject collectionPrefab,
            GameObject guideGaragePrefab,
            GameObject guideBlindPrefab,
            GameObject guideConveyPrefab)
        {
            app = owner;
            uiRootPrefab = rootPrefab;
            uiHomeBgPrefab = homeBgPrefab;
            uiLoginPrefab = loginPrefab;
            uiGamePrefab = gamePrefab;
            uiWellDonePrefab = wellDonePrefab;
            uiFailPrefab = failPrefab;
            uiFailAddParkPrefab = failAddParkPrefab;
            uiFailSortPassengerPrefab = failSortPassengerPrefab;
            uiSettingPrefab = settingPrefab;
            uiSettingInGamePrefab = settingInGamePrefab;
            uiLanguagePrefab = languagePrefab;
            uiPrivacyPrefab = privacyPrefab;
            uiUserRightPrefab = userRightPrefab;
            uiFeedbackPrefab = feedbackPrefab;
            uiExitPrefab = exitPrefab;
            uiReplayPrefab = replayPrefab;
            uiGamePropPrefab = gamePropPrefab;
            uiStorePrefab = storePrefab;
            uiRemoveAdPrefab = removeAdPrefab;
            uiAdPackPrefab = adPackPrefab;
            uiCheerPackPrefab = cheerPackPrefab;
            uiStarterPackPrefab = starterPackPrefab;
            uiThreeForOnePackPrefab = threeForOnePackPrefab;
            uiThreeForOnePrefab = threeForOnePrefab;
            uiDailyBonusPrefab = dailyBonusPrefab;
            uiDailyRewardPrefab = dailyRewardPrefab;
            uiDailyTaskPrefab = dailyTaskPrefab;
            uiPrizeWheelPrefab = prizeWheelPrefab;
            uiRewardPrefab = rewardPrefab;
            uiRewardChestPrefab = rewardChestPrefab;
            flyPropPrefab = recoveredFlyPropPrefab;
            uiCollectionPrefab = collectionPrefab;
            uiGuideGaragePrefab = guideGaragePrefab;
            uiGuideBlindPrefab = guideBlindPrefab;
            uiGuideConveyPrefab = guideConveyPrefab;
        }

        public void Ensure()
        {
            EnsureUiRoot();
            EnsureHomeBackground();

            if (loginRoot == null && uiLoginPrefab != null)
            {
                loginRoot = BusGoRecoveredPrefabUtility.Instantiate(uiLoginPrefab, GetMainLayer());
                loginRoot.name = "UILogin_OriginalFlow";
                PrepareUiPageRoot(loginRoot, 20000, uiRoot == null);
                AssignUiCamera(loginRoot);
                DisableGraphicRaycasts(loginRoot);
                EnsureFullScreenInputBlocker(loginRoot, "RecoveredHomeInputBlocker");
                BindCommonButtons(loginRoot.transform, BusGoOriginalUiAction.Store);
                Bind(loginRoot.transform, "playBtn", BusGoOriginalUiAction.StartGame);
                Bind(loginRoot.transform, "settingBtn", BusGoOriginalUiAction.Settings);
                Bind(loginRoot.transform, "AdRemoveBtn", BusGoOriginalUiAction.RemoveAdPopup);
                Bind(loginRoot.transform, "SaleBtn", BusGoOriginalUiAction.StarterPackPopup);
                Bind(loginRoot.transform, "AdPackBtn", BusGoOriginalUiAction.AdPackPopup);
                Bind(loginRoot.transform, "CheerPackBtn", BusGoOriginalUiAction.CheerPackPopup);
                Bind(loginRoot.transform, "DailyBonusBtn", BusGoOriginalUiAction.DailyBonus);
                Bind(loginRoot.transform, "DailyRewardBtn", BusGoOriginalUiAction.DailyReward);
                Bind(loginRoot.transform, "DailyTaskBtn", BusGoOriginalUiAction.DailyTask);
                Bind(loginRoot.transform, "PrizeWheelBtn", BusGoOriginalUiAction.PrizeWheel);
                Bind(loginRoot.transform, "Collection", BusGoOriginalUiAction.Collection);
            }

            if (gameRoot == null && uiGamePrefab != null)
            {
                gameRoot = BusGoRecoveredPrefabUtility.Instantiate(uiGamePrefab, GetMainLayer());
                gameRoot.name = "UIGame_OriginalFlow";
                PrepareUiPageRoot(gameRoot, 21000, uiRoot == null);
                AssignUiCamera(gameRoot);
                PrepareGameUiState(gameRoot);
                DisableGraphicRaycasts(gameRoot);
                BindCommonButtons(gameRoot.transform, BusGoOriginalUiAction.Store);
                Bind(gameRoot.transform, "replayBtn", BusGoOriginalUiAction.Replay);
                Bind(gameRoot.transform, "settingBtn", BusGoOriginalUiAction.Settings);
                BindProp(gameRoot.transform, "changeCarBtn", BusGoOriginalUiAction.SortCar);
                BindProp(gameRoot.transform, "sortPassengerBtn", BusGoOriginalUiAction.SortQueue);
                BindProp(gameRoot.transform, "helicopter", BusGoOriginalUiAction.Vip);

                var levelRoot = BusGoRecoveredPrefabUtility.FindChildByName(gameRoot.transform, "level");
                levelText = levelRoot == null ? null : levelRoot.GetComponentInChildren<TMP_Text>(true);
                var coinRoot = BusGoRecoveredPrefabUtility.FindChildByName(gameRoot.transform, "coinLab");
                coinText = coinRoot == null ? null : coinRoot.GetComponentInChildren<TMP_Text>(true);
            }
        }

        public void SetLoginVisible(bool visible)
        {
            if (loginRoot != null)
            {
                loginRoot.SetActive(visible);
            }
        }

        public void SetHomeBackgroundVisible(bool visible)
        {
            if (backgroundLayer != null)
            {
                backgroundLayer.gameObject.SetActive(visible);
                var group = backgroundLayer.GetComponent<CanvasGroup>();
                if (group != null)
                {
                    group.alpha = visible ? 1f : 0f;
                    group.interactable = false;
                    group.blocksRaycasts = false;
                }
            }

            if (homeBackgroundRoot != null)
            {
                homeBackgroundRoot.SetActive(visible);
                if (visible)
                {
                    PlayHomeBackgroundAnimations(homeBackgroundRoot);
                }
            }
        }

        public void SetGameVisible(bool visible)
        {
            if (gameRoot != null)
            {
                gameRoot.SetActive(visible);
            }
        }

        internal bool IsWorldInputBlocked()
        {
            return (loginRoot != null && loginRoot.activeInHierarchy)
                || (popupRoot != null && popupRoot.activeInHierarchy)
                || (rewardPopupRoot != null && rewardPopupRoot.activeInHierarchy);
        }

        public void Refresh(int level, int coins, int hardType)
        {
            if (gameRoot != null)
            {
                PrepareGameUiState(gameRoot);
            }

            if (levelText != null)
            {
                levelText.text = "LEVEL " + level.ToString(CultureInfo.InvariantCulture);
                levelText.SetAllDirty();
            }
            if (coinText != null)
            {
                coinText.text = coins.ToString(CultureInfo.InvariantCulture);
                coinText.SetAllDirty();
            }
            RefreshLoginHomeState(level, coins, hardType);
        }

        private void RefreshLoginHomeState(int level, int coins, int hardType)
        {
            if (loginRoot == null)
            {
                return;
            }

            var login = loginRoot.transform;
            var coinRoot = BusGoRecoveredPrefabUtility.FindChildByName(login, "coinLab");
            if (coinRoot != null)
            {
                SetTextUnder(coinRoot, "Text", coins.ToString(CultureInfo.InvariantCulture));
            }

            RefreshHomePlayButton(login, level, hardType);
            NormalizeLoginCollectionTimer(login);
            NormalizeClockIdlePointers(login);
        }

        private static void RefreshHomePlayButton(Transform login, int level, int hardType)
        {
            var playButton = BusGoRecoveredPrefabUtility.FindChildByName(login, "playBtn");
            if (playButton == null)
            {
                return;
            }

            var content = BusGoRecoveredPrefabUtility.FindChildByName(playButton, "Content") ?? playButton;
            var simple = FindDirectChild(content, "simple") ?? BusGoRecoveredPrefabUtility.FindChildByName(playButton, "simple");
            var hard = FindDirectChild(content, "hard") ?? BusGoRecoveredPrefabUtility.FindChildByName(playButton, "hard");
            var isHardLevel = hardType >= 3;
            if (simple != null)
            {
                simple.gameObject.SetActive(!isHardLevel);
                SetTextUnder(simple, "level", "Level " + level.ToString(CultureInfo.InvariantCulture));
            }
            if (hard != null)
            {
                hard.gameObject.SetActive(isHardLevel);
                SetTextUnder(hard, "level", "Level " + level.ToString(CultureInfo.InvariantCulture));
                SetTextUnder(hard, "diff", hardType >= 4 ? "Super Hard" : "Hard");
            }
        }

        private static void NormalizeLoginCollectionTimer(Transform login)
        {
            var timer = FindPath(login, "Panel/Collection/Content/Timer");
            if (timer == null)
            {
                return;
            }

            var clock = FindDirectChild(timer, "ClockIdle") ?? BusGoRecoveredPrefabUtility.FindChildByName(timer, "ClockIdle");
            var clockRect = clock as RectTransform;
            if (clockRect != null)
            {
                clockRect.sizeDelta = new Vector2(80f, 84f);
                clockRect.anchoredPosition = new Vector2(-82f, 0f);
                clockRect.localScale = new Vector3(0.76f, 0.76f, 0.76f);
            }

            var image = clock == null ? null : FindDirectChild(clock, "Image");
            NormalizeClockPointerImage(image);
        }

        private static void NormalizeClockIdlePointers(Transform root)
        {
            if (root == null)
            {
                return;
            }

            var transforms = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                var child = transforms[i];
                if (child == null)
                {
                    continue;
                }

                if (string.Equals(child.name, "ClockIdle", StringComparison.Ordinal) || string.Equals(child.name, "Prf_ClockIdle", StringComparison.Ordinal))
                {
                    NormalizeClockPointerImage(FindDirectChild(child, "Image"));
                }
            }
        }

        private static void NormalizeClockPointerImage(Transform image)
        {
            var imageRect = image as RectTransform;
            if (imageRect != null)
            {
                imageRect.anchorMin = new Vector2(0.5f, 0.5f);
                imageRect.anchorMax = new Vector2(0.5f, 0.5f);
                imageRect.pivot = new Vector2(0.5f, 0.234f);
                imageRect.sizeDelta = new Vector2(BusGoOriginalFlowController.RecoveredClockPointerWidth, BusGoOriginalFlowController.RecoveredClockPointerHeight);
                imageRect.anchoredPosition = new Vector2(-0.61f, 4.23f);
                imageRect.localScale = Vector3.one;
            }

            var graphic = image == null ? null : image.GetComponent<Image>();
            if (graphic != null)
            {
                graphic.preserveAspect = true;
                graphic.useSpriteMesh = true;
                graphic.raycastTarget = false;
            }
        }

        public void RefreshPropCounts(int sortCarCount, int sortPassengerCount, int helicopterCount)
        {
            RefreshPropButtonCount("changeCarBtn", sortCarCount);
            RefreshPropButtonCount("sortPassengerBtn", sortPassengerCount);
            RefreshPropButtonCount("helicopter", helicopterCount);
        }

        public void RefreshHomeFeatureState(BusGoRecoveredHomeFeatureConfig config, BusGoRecoveredHomeFeatureState state)
        {
            if (loginRoot == null || config == null || state == null)
            {
                return;
            }

            var now = DateTime.Now;
            RefreshHomeButtonBadge("DailyBonusBtn", state.CanClaimDailyBonus(now) ? 1 : 0);
            RefreshHomeButtonBadge("DailyRewardBtn", state.GetNextDailyRewardIndex(config.DailyRewardCoins.Count) >= 0 ? 1 : 0);
            RefreshHomeButtonBadge("DailyTaskBtn", CountClaimableTasks(config, state, false) + CountClaimableTasks(config, state, true) + CountClaimableTaskRewards(config, state, false) + CountClaimableTaskRewards(config, state, true));
            var prizeAdReady = state.CanAdSpin(config, now) && app.IsRecoveredRewardedAdReady(BusGoOriginalFlowController.PrizeWheelAdPlacement);
            RefreshHomeButtonBadge("PrizeWheelBtn", state.CanFreeSpin(config) || prizeAdReady ? 1 : 0);

            var prizeWheelButton = BusGoRecoveredPrefabUtility.FindChildByName(loginRoot.transform, "PrizeWheelBtn");
            if (prizeWheelButton != null)
            {
                SetTextUnder(prizeWheelButton, "cur", state.PrizeWheelProgress.ToString(CultureInfo.InvariantCulture));
                SetTextUnder(prizeWheelButton, "target", state.GetPrizeWheelTarget(config).ToString(CultureInfo.InvariantCulture));
                SetFillUnder(prizeWheelButton, "fill", Mathf.Clamp01((float)state.PrizeWheelProgress / Mathf.Max(1, state.GetPrizeWheelTarget(config))));
            }
        }

        public void RefreshOpenHomeFeaturePopup()
        {
            if (popupRoot == null)
            {
                return;
            }

            var name = popupRoot.name;
            if (name.StartsWith("UIDailyBonus", StringComparison.Ordinal))
            {
                SetupDailyBonusPopup(popupRoot.transform);
            }
            else if (name.StartsWith("UIDailyReward", StringComparison.Ordinal))
            {
                SetupDailyRewardPopup(popupRoot.transform);
            }
            else if (name.StartsWith("UIDailyTask", StringComparison.Ordinal))
            {
                SetupDailyTaskPopup(popupRoot.transform);
            }
            else if (name.StartsWith("UIPrizeWheel", StringComparison.Ordinal))
            {
                SetupPrizeWheelPopup(popupRoot.transform);
            }
        }

        public void PlayPrizeWheelResult(int index)
        {
            if (popupRoot == null || index < 0)
            {
                return;
            }

            var dial = BusGoRecoveredPrefabUtility.FindChildByName(popupRoot.transform, "dial")
                ?? BusGoRecoveredPrefabUtility.FindChildByName(popupRoot.transform, "wheel");
            if (dial == null)
            {
                return;
            }

            var spinState = popupRoot.GetComponent<BusGoRecoveredPrizeWheelSpinState>();
            if (spinState == null)
            {
                spinState = popupRoot.AddComponent<BusGoRecoveredPrizeWheelSpinState>();
            }
            if (spinState.Routine != null)
            {
                app.StopRunning(spinState.Routine);
                spinState.Routine = null;
            }

            if (Application.isPlaying)
            {
                spinState.Routine = app.Run(PrizeWheelSpinRoutine(dial, spinState, index));
                return;
            }

            var angle = GetPrizeWheelSlotAngle(index);
            dial.localRotation = Quaternion.Euler(0f, 0f, angle);
            BusGoRecoveredPrefabUtility.PlayAnimations(dial.gameObject);
        }

        private IEnumerator PrizeWheelSpinRoutine(Transform dial, BusGoRecoveredPrizeWheelSpinState state, int index)
        {
            if (dial == null || state == null)
            {
                yield break;
            }

            state.Spinning = true;
            state.LastIndex = index;
            var targetAngle = GetPrizeWheelSlotAngle(index);
            state.LastTargetAngle = targetAngle;
            var startAngle = NormalizeAngle(dial.localEulerAngles.z);
            var endAngle = targetAngle - 360f * BusGoOriginalFlowController.InferredPrizeWheelAnimRotateCount;
            var duration = Mathf.Max(0.05f, BusGoOriginalFlowController.InferredPrizeWheelRotateAnimTime);
            var elapsed = 0f;
            BusGoRecoveredPrefabUtility.PlayAnimations(dial.gameObject);

            while (elapsed < duration && dial != null)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var eased = 1f - Mathf.Pow(1f - t, 3f);
                dial.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(startAngle, endAngle, eased));
                yield return null;
            }

            if (dial != null)
            {
                dial.localRotation = Quaternion.Euler(0f, 0f, targetAngle);
            }

            if (BusGoOriginalFlowController.InferredPrizeWheelRotateEndWaitTime > 0f)
            {
                yield return new WaitForSeconds(BusGoOriginalFlowController.InferredPrizeWheelRotateEndWaitTime);
            }

            if (state != null)
            {
                state.Spinning = false;
                state.Routine = null;
            }
        }

        private static float GetPrizeWheelSlotAngle(int index)
        {
            return -60f * Mathf.Abs(index % 6);
        }

        private static float NormalizeAngle(float angle)
        {
            angle %= 360f;
            return angle > 180f ? angle - 360f : angle;
        }

        private void RefreshHomeButtonBadge(string buttonName, int count)
        {
            if (loginRoot == null)
            {
                return;
            }

            var button = BusGoRecoveredPrefabUtility.FindChildByName(loginRoot.transform, buttonName);
            if (button == null)
            {
                return;
            }

            var redPoint = BusGoRecoveredPrefabUtility.FindChildByName(button, "redPoint");
            if (redPoint == null)
            {
                return;
            }

            redPoint.gameObject.SetActive(count > 0);
            var text = redPoint.GetComponentInChildren<TMP_Text>(true);
            if (text != null)
            {
                text.text = count > 1 ? count.ToString(CultureInfo.InvariantCulture) : "!";
                text.SetAllDirty();
            }
        }

        private int CountClaimableTasks(BusGoRecoveredHomeFeatureConfig config, BusGoRecoveredHomeFeatureState state, bool weekly)
        {
            var tasks = weekly ? config.WeeklyTasks : config.DailyTasks;
            var count = 0;
            for (var i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                if (task == null || task.UnlockLevel > app.LevelNumber || state.IsTaskClaimed(weekly, task.Id))
                {
                    continue;
                }

                var progress = weekly ? state.GetWeeklyProgress(task.Type) : state.GetDailyProgress(task.Type);
                if (progress >= task.Target)
                {
                    count++;
                }
            }
            return count;
        }

        private static int CountClaimableTaskRewards(BusGoRecoveredHomeFeatureConfig config, BusGoRecoveredHomeFeatureState state, bool weekly)
        {
            var rewards = weekly ? config.WeeklyTaskRewards : config.DailyTaskRewards;
            var stars = weekly ? state.WeeklyTaskStar : state.DailyTaskStar;
            var count = 0;
            for (var i = 0; i < rewards.Count; i++)
            {
                if (rewards[i] != null && !state.IsTaskRewardClaimed(weekly, i) && stars >= rewards[i].Require)
                {
                    count++;
                }
            }
            return count;
        }

        public void PlayPropUseFeedback(BusGoRecoveredPropType propType)
        {
            string buttonName;
            switch (propType)
            {
                case BusGoRecoveredPropType.SortCar:
                    buttonName = "changeCarBtn";
                    break;
                case BusGoRecoveredPropType.SortPassenger:
                    buttonName = "sortPassengerBtn";
                    break;
                case BusGoRecoveredPropType.Vip:
                    buttonName = "helicopter";
                    break;
                default:
                    return;
            }

            var button = gameRoot == null ? null : FindPropButtonRoot(gameRoot.transform, buttonName);
            if (button == null)
            {
                return;
            }

            PlayPropButtonReceiveAnimation(button);
        }

        private void RefreshPropButtonCount(string buttonName, int count)
        {
            if (gameRoot == null)
            {
                return;
            }

            var button = FindPropButtonRoot(gameRoot.transform, buttonName);
            if (button == null)
            {
                return;
            }

            var redPoint = BusGoRecoveredPrefabUtility.FindChildByName(button, "redPoint");
            if (redPoint != null)
            {
                redPoint.gameObject.SetActive(count > 0);
                var text = redPoint.GetComponentInChildren<TMP_Text>(true);
                if (text != null)
                {
                    text.text = count.ToString(CultureInfo.InvariantCulture);
                    text.SetAllDirty();
                }
            }

            var free = BusGoRecoveredPrefabUtility.FindChildByName(button, "free");
            if (free != null)
            {
                free.gameObject.SetActive(false);
            }
        }

        private static void PlayPropButtonReceiveAnimation(Transform button)
        {
            var content = BusGoRecoveredPrefabUtility.FindChildByName(button, "Content") ?? button;
            var animation = content.GetComponent<Animation>();
            if (animation != null)
            {
                PlayLegacyAnimation(animation, "Receive");
                return;
            }

            var effect = BusGoRecoveredPrefabUtility.FindChildByName(content, "FX")
                ?? BusGoRecoveredPrefabUtility.FindChildByName(button, "FX");
            if (effect == null)
            {
                return;
            }

            effect.gameObject.SetActive(false);
            effect.gameObject.SetActive(true);
            BusGoRecoveredPrefabUtility.PlayAnimations(effect.gameObject);
        }

        private static void PlayLegacyAnimation(Animation animation, string preferredClip)
        {
            if (animation == null)
            {
                return;
            }

            animation.Stop();
            var state = string.IsNullOrEmpty(preferredClip) ? null : animation[preferredClip];
            if (state == null && animation.clip != null)
            {
                state = animation[animation.clip.name];
            }
            if (state == null)
            {
                foreach (AnimationState candidate in animation)
                {
                    state = candidate;
                    break;
                }
            }
            if (state == null)
            {
                animation.Play();
                return;
            }

            state.time = 0f;
            state.enabled = true;
            animation.Sample();
            animation.Play(state.name);
        }

        public void PlayGameStart()
        {
            if (gameRoot != null)
            {
                BusGoRecoveredPrefabUtility.PlayAnimations(gameRoot);
            }
        }

        public void GameEnd()
        {
            if (gameRoot != null)
            {
                BusGoRecoveredPrefabUtility.SetChildActive(gameRoot.transform, "Bottom", false);
            }
        }

        public void ShowWellDone()
        {
            ShowPopup(uiWellDonePrefab, BusGoOriginalUiAction.Next);
        }

        public void ShowFailAddPark()
        {
            ShowPopup(uiFailAddParkPrefab != null ? uiFailAddParkPrefab : uiFailPrefab, BusGoOriginalUiAction.AddSlot);
        }

        public void ShowFailSortPassenger()
        {
            ShowPopup(uiFailSortPassengerPrefab != null ? uiFailSortPassengerPrefab : uiFailPrefab, BusGoOriginalUiAction.SortQueue);
        }

        public void ShowSettings(bool inGame)
        {
            ShowPopup(inGame ? uiSettingInGamePrefab : uiSettingPrefab, BusGoOriginalUiAction.ClosePopup);
        }

        public void ShowLanguage()
        {
            ShowPopup(uiLanguagePrefab, BusGoOriginalUiAction.ClosePopup);
        }

        public void ShowPrivacy()
        {
            ShowPopup(uiPrivacyPrefab, BusGoOriginalUiAction.ClosePopup);
        }

        public void ShowUserRight()
        {
            ShowPopup(uiUserRightPrefab, BusGoOriginalUiAction.ClosePopup);
        }

        public void ShowFeedback()
        {
            ShowPopup(uiFeedbackPrefab, BusGoOriginalUiAction.ClosePopup);
        }

        public void ShowExitConfirm()
        {
            ShowPopup(uiExitPrefab, BusGoOriginalUiAction.ClosePopup);
        }

        public void ShowReplay()
        {
            ShowPopup(uiReplayPrefab, BusGoOriginalUiAction.Restart);
        }

        public void ShowStore()
        {
            ShowPopup(uiStorePrefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot != null)
            {
                BindRecoveredStoreProductButtons(popupRoot.transform);
                RefreshStoreState(app.RecoveredCoinBalance, app.RecoveredAdsRemoved, null);
            }
        }

        public void ShowRemoveAdPurchase()
        {
            ShowPurchasePopup(uiRemoveAdPrefab, BusGoRecoveredPurchaseProductType.RemoveAd);
        }

        public void ShowAdPackPurchase()
        {
            ShowPurchasePopup(uiAdPackPrefab, BusGoRecoveredPurchaseProductType.AdPack);
        }

        public void ShowCheerPackPurchase()
        {
            ShowPurchasePopup(uiCheerPackPrefab, BusGoRecoveredPurchaseProductType.CheerPack);
        }

        public void ShowStarterPackPurchase()
        {
            ShowPurchasePopup(uiStarterPackPrefab, BusGoRecoveredPurchaseProductType.StarterPack);
        }

        public void ShowThreeForOnePackPurchase()
        {
            ShowPurchasePopup(uiThreeForOnePackPrefab, BusGoRecoveredPurchaseProductType.TfoPackSale);
        }

        public void ShowThreeForOne()
        {
            ShowPopup(uiThreeForOnePrefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot != null)
            {
                BindRecoveredStoreProductButtons(popupRoot.transform);
            }
        }

        private void ShowPurchasePopup(GameObject prefab, BusGoRecoveredPurchaseProductType defaultProductType)
        {
            ShowPopup(prefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot == null)
            {
                return;
            }

            BindPurchase(popupRoot.transform, "btn", defaultProductType);
            BindPurchase(popupRoot.transform, "buyBtn", defaultProductType);
            BindPurchase(popupRoot.transform, "purchaseBtn", defaultProductType);
            BindPurchase(popupRoot.transform, "m_PurchaseBtn1", BusGoRecoveredPurchaseProductType.TfoPack1);
            BindPurchase(popupRoot.transform, "m_PurchaseBtn2", BusGoRecoveredPurchaseProductType.TfoPack2);
            BindPurchase(popupRoot.transform, "m_PurchaseBtn3", BusGoRecoveredPurchaseProductType.TfoPack3);
            BindPurchase(popupRoot.transform, "m_AllPurchaseBtn", BusGoRecoveredPurchaseProductType.TfoPackSale);
            BindRecoveredStoreProductButtons(popupRoot.transform);
            RefreshStoreState(app.RecoveredCoinBalance, app.RecoveredAdsRemoved, null);
        }

        public void RefreshStoreState(int coins, bool adsRemoved, BusGoRecoveredPurchaseCatalog catalog)
        {
            if (popupRoot == null)
            {
                return;
            }

            var coinLab = BusGoRecoveredPrefabUtility.FindChildByName(popupRoot.transform, "coinLab");
            var coinText = coinLab == null ? null : coinLab.GetComponentInChildren<TMP_Text>(true);
            if (coinText != null)
            {
                coinText.text = coins.ToString(CultureInfo.InvariantCulture);
                coinText.SetAllDirty();
            }

            var noPurchase = BusGoRecoveredPrefabUtility.FindChildByName(popupRoot.transform, "noPurchase");
            if (noPurchase != null)
            {
                noPurchase.gameObject.SetActive(adsRemoved);
            }

            if (catalog != null && IsRecoveredPurchasePopup(popupRoot))
            {
                ApplyRecoveredPurchasePrices(popupRoot.transform, catalog);
            }
        }

        private static bool IsRecoveredPurchasePopup(GameObject root)
        {
            if (root == null)
            {
                return false;
            }

            var name = root.name;
            return name.IndexOf("UIStore", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Pack", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Purchase", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("ThreeForOne", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("RemoveAd", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public void ShowPropAcquire(BusGoRecoveredPropType propType, int coinCost, int coinBalance)
        {
            if (uiGamePropPrefab != null)
            {
                ShowPopup(uiGamePropPrefab, BusGoOriginalUiAction.ClosePopup);
                if (popupRoot != null)
                {
                    PreparePropAcquirePopup(popupRoot.transform, propType, coinCost, coinBalance);
                }
                return;
            }

            ShowStore();
        }

        private void PreparePropAcquirePopup(Transform root, BusGoRecoveredPropType propType, int coinCost, int coinBalance)
        {
            if (root == null)
            {
                return;
            }

            SetTextUnder(root, "Title", GetPropAcquireTitle(propType));
            SetTextUnder(root, "costTxt", coinCost.ToString(CultureInfo.InvariantCulture));
            SetTextUnder(root, "coinBtn", coinCost.ToString(CultureInfo.InvariantCulture));
            SetTextUnder(root, "coinBtnSingle", coinCost.ToString(CultureInfo.InvariantCulture));
            SetTextUnder(root, "buyBtn", coinCost.ToString(CultureInfo.InvariantCulture));
            SetTextUnder(root, "coinLab", coinBalance.ToString(CultureInfo.InvariantCulture));

            BindPropAcquire(root, "btn", propType, BusGoRecoveredPropUseChannel.Coin);
            BindPropAcquire(root, "buyBtn", propType, BusGoRecoveredPropUseChannel.Coin);
            BindPropAcquire(root, "coinBtn", propType, BusGoRecoveredPropUseChannel.Coin);
            BindPropAcquire(root, "coinBtnSingle", propType, BusGoRecoveredPropUseChannel.Coin);
            BindPropAcquire(root, "videoBtn", propType, BusGoRecoveredPropUseChannel.Ad);
            BindPropAcquire(root, "adBtn", propType, BusGoRecoveredPropUseChannel.Ad);
        }

        private void BindPropAcquire(Transform root, string childName, BusGoRecoveredPropType propType, BusGoRecoveredPropUseChannel channel)
        {
            var child = BusGoRecoveredPrefabUtility.FindChildByName(root, childName);
            if (child == null)
            {
                return;
            }

            BindTransform(child, BusGoOriginalUiAction.Purchase);
            var button = child.GetComponent<BusGoOriginalPropAcquireButton>();
            if (button == null)
            {
                button = child.gameObject.AddComponent<BusGoOriginalPropAcquireButton>();
            }
            button.Initialize(app, propType, channel);
        }

        private static string GetPropAcquireTitle(BusGoRecoveredPropType propType)
        {
            switch (propType)
            {
                case BusGoRecoveredPropType.SortCar:
                    return "REARRANGE";
                case BusGoRecoveredPropType.SortPassenger:
                    return "SORT";
                case BusGoRecoveredPropType.Vip:
                    return "VIP";
                default:
                    return propType.ToString();
            }
        }

        private static void SetTextUnder(Transform root, string childName, string value)
        {
            if (root == null || string.IsNullOrEmpty(childName))
            {
                return;
            }

            var child = BusGoRecoveredPrefabUtility.FindChildByName(root, childName);
            if (child == null)
            {
                return;
            }

            var texts = child.GetComponentsInChildren<TMP_Text>(true);
            for (var i = 0; i < texts.Length; i++)
            {
                if (texts[i] == null)
                {
                    continue;
                }
                texts[i].text = value;
                texts[i].SetAllDirty();
            }
        }

        public void TryShowGuide(BusGoRecoveredGuideType guideType)
        {
            if (shownGuideTypes.Contains(guideType))
            {
                return;
            }

            var prefab = ResolveGuidePrefab(guideType);
            if (prefab == null)
            {
                return;
            }

            shownGuideTypes.Add(guideType);
            ShowPopup(prefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot != null)
            {
                BindTransform(popupRoot.transform, BusGoOriginalUiAction.ClosePopup);
                BusGoRecoveredPrefabUtility.PlayAnimations(popupRoot);
            }
        }

        public void ShowDailyBonus()
        {
            ShowPopup(uiDailyBonusPrefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot != null)
            {
                SetupDailyBonusPopup(popupRoot.transform);
            }
        }

        public void ShowDailyReward()
        {
            ShowPopup(uiDailyRewardPrefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot != null)
            {
                SetupDailyRewardPopup(popupRoot.transform);
            }
        }

        public void ShowDailyTask()
        {
            ShowPopup(uiDailyTaskPrefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot != null)
            {
                SetupDailyTaskPopup(popupRoot.transform);
            }
        }

        public void ShowPrizeWheel()
        {
            ShowPopup(uiPrizeWheelPrefab, BusGoOriginalUiAction.ClosePopup);
            if (popupRoot != null)
            {
                SetupPrizeWheelPopup(popupRoot.transform);
            }
        }

        public void ShowCollection()
        {
            ShowPopup(uiCollectionPrefab, BusGoOriginalUiAction.ClosePopup);
        }

        internal void ShowRewardSettlement(List<BusGoRecoveredRewardItem> rewards, string source, bool chest, float delay)
        {
            if (rewards == null || rewards.Count == 0)
            {
                return;
            }

            if (rewardPopupRoutine != null)
            {
                app.StopRunning(rewardPopupRoutine);
                rewardPopupRoutine = null;
            }

            if (delay > 0f && Application.isPlaying)
            {
                rewardPopupRoutine = app.Run(ShowRewardSettlementDelayed(rewards, source, chest, delay));
                return;
            }

            ShowRewardSettlementNow(rewards, source, chest);
        }

        private IEnumerator ShowRewardSettlementDelayed(List<BusGoRecoveredRewardItem> rewards, string source, bool chest, float delay)
        {
            yield return new WaitForSeconds(Mathf.Max(0f, delay));
            rewardPopupRoutine = null;
            ShowRewardSettlementNow(rewards, source, chest);
        }

        public void CloseRewardPopup()
        {
            if (rewardPopupRoutine != null)
            {
                app.StopRunning(rewardPopupRoutine);
                rewardPopupRoutine = null;
            }

            if (rewardPopupRoot != null)
            {
                BusGoRecoveredPrefabUtility.DestroyRuntimeObject(rewardPopupRoot);
                rewardPopupRoot = null;
            }
        }

        private void ShowRewardSettlementNow(List<BusGoRecoveredRewardItem> rewards, string source, bool chest)
        {
            CloseRewardPopup();
            var prefab = chest && uiRewardChestPrefab != null ? uiRewardChestPrefab : uiRewardPrefab;
            if (prefab == null)
            {
                return;
            }

            rewardPopupRoot = BusGoRecoveredPrefabUtility.Instantiate(prefab, GetPopupLayer());
            rewardPopupRoot.name = prefab.name + "_OriginalFlow";
            PrepareUiPageRoot(rewardPopupRoot, 31000, uiRoot == null);
            AssignUiCamera(rewardPopupRoot);
            DisableGraphicRaycasts(rewardPopupRoot);
            NormalizeClockIdlePointers(rewardPopupRoot.transform);
            BindRewardPopupClose(rewardPopupRoot.transform);
            SetupRewardSettlementPopup(rewardPopupRoot.transform, rewards, source, chest);
            BusGoRecoveredPrefabUtility.PlayAnimations(rewardPopupRoot);
        }

        private void BindRewardPopupClose(Transform root)
        {
            BindTransform(root, BusGoOriginalUiAction.CloseRewardPopup);
            Bind(root, "tap", BusGoOriginalUiAction.CloseRewardPopup);
            Bind(root, "Mask", BusGoOriginalUiAction.CloseRewardPopup);
            Bind(root, "Close", BusGoOriginalUiAction.CloseRewardPopup);
            Bind(root, "close", BusGoOriginalUiAction.CloseRewardPopup);
            Bind(root, "closeBtn", BusGoOriginalUiAction.CloseRewardPopup);
        }

        private void SetupRewardSettlementPopup(Transform root, List<BusGoRecoveredRewardItem> rewards, string source, bool chest)
        {
            SetTextUnder(root, "Title", "Reward");
            var tapText = FindPath(root, "tap/Text");
            SetFirstText(tapText, "Tap to collect");
            SetTextUnder(root, "Text", "Tap to collect");

            var items = BuildVisibleRewardItems(rewards, 4);
            var rewardRoot = chest ? (BusGoRecoveredPrefabUtility.FindChildByName(root, "RewardLayer") ?? FindPath(root, "Panel/adapter")) : FindPath(root, "Panel/adapter");
            if (rewardRoot == null)
            {
                rewardRoot = root;
            }

            if (chest)
            {
                var panelAdapter = FindPath(root, "Panel/adapter");
                if (panelAdapter != null && panelAdapter != rewardRoot)
                {
                    panelAdapter.gameObject.SetActive(false);
                }
                BusGoRecoveredPrefabUtility.SetChildActive(root, "Closed", false);
                BusGoRecoveredPrefabUtility.SetChildActive(root, "Open", true);
                BusGoRecoveredPrefabUtility.SetChildActive(root, "Open2", true);
                BusGoRecoveredPrefabUtility.SetChildActive(root, "FX_Open", true);
            }

            PopulateRewardSettlementSlots(rewardRoot, items);

            if (!string.IsNullOrEmpty(source))
            {
                var state = root.gameObject.GetComponent<BusGoRecoveredRewardSettlementState>();
                if (state == null)
                {
                    state = root.gameObject.AddComponent<BusGoRecoveredRewardSettlementState>();
                }
                state.Source = source;
                state.Count = items.Count;
            }
        }

        private static List<BusGoRecoveredRewardItem> BuildVisibleRewardItems(List<BusGoRecoveredRewardItem> rewards, int maxCount)
        {
            var items = new List<BusGoRecoveredRewardItem>();
            for (var i = 0; rewards != null && i < rewards.Count && items.Count < maxCount; i++)
            {
                if (rewards[i] != null && rewards[i].Num > 0)
                {
                    items.Add(rewards[i].CloneWithMultiplier(1));
                }
            }
            return items;
        }

        private void PopulateRewardSettlementSlots(Transform rewardRoot, List<BusGoRecoveredRewardItem> rewards)
        {
            var count = Mathf.Clamp(rewards == null ? 0 : rewards.Count, 0, 4);
            var countRoot = ResolveRewardCountRoot(rewardRoot, count);
            if (countRoot == null)
            {
                return;
            }

            HideSiblingRewardCountRoots(countRoot);
            countRoot.gameObject.SetActive(true);

            for (var i = 0; i < 4; i++)
            {
                var slot = FindDirectChild(countRoot, (i + 1).ToString(CultureInfo.InvariantCulture))
                    ?? BusGoRecoveredPrefabUtility.FindChildByName(countRoot, (i + 1).ToString(CultureInfo.InvariantCulture));
                if (slot == null)
                {
                    continue;
                }

                var active = rewards != null && i < rewards.Count;
                slot.gameObject.SetActive(active);
                if (active)
                {
                    PopulateRewardSettlementSlot(slot, rewards[i]);
                }
            }
        }

        private static Transform ResolveRewardCountRoot(Transform rewardRoot, int count)
        {
            if (rewardRoot == null)
            {
                return null;
            }

            if (FindDirectChild(rewardRoot, "1") != null && (string.Equals(rewardRoot.name, "RewardLayer", StringComparison.Ordinal) || IsNumericRewardRoot(rewardRoot)))
            {
                return rewardRoot;
            }

            var names = new[] { "one", "two", "three", "four" };
            var index = Mathf.Clamp(count, 1, 4) - 1;
            return FindDirectChild(rewardRoot, names[index])
                ?? BusGoRecoveredPrefabUtility.FindChildByName(rewardRoot, names[index])
                ?? rewardRoot;
        }

        private static bool IsNumericRewardRoot(Transform root)
        {
            return root != null && FindDirectChild(root, "1") != null && FindDirectChild(root, "one") == null;
        }

        private static void HideSiblingRewardCountRoots(Transform countRoot)
        {
            if (countRoot == null || countRoot.parent == null)
            {
                return;
            }

            var names = new HashSet<string>(StringComparer.Ordinal) { "one", "two", "three", "four" };
            for (var i = 0; i < countRoot.parent.childCount; i++)
            {
                var child = countRoot.parent.GetChild(i);
                if (child != null && names.Contains(child.name))
                {
                    child.gameObject.SetActive(child == countRoot);
                }
            }
        }

        private void PopulateRewardSettlementSlot(Transform slot, BusGoRecoveredRewardItem reward)
        {
            if (slot == null || reward == null)
            {
                return;
            }

            var existing = FindDirectChild(slot, "FlyProp");
            if (existing != null)
            {
                BusGoRecoveredPrefabUtility.DestroyRuntimeObject(existing.gameObject);
            }

            var item = flyPropPrefab == null ? CreateFallbackRewardItem(slot) : BusGoRecoveredPrefabUtility.Instantiate(flyPropPrefab, slot);
            if (item == null)
            {
                return;
            }

            item.name = "FlyProp";
            var rect = item.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = new Vector2(100f, 100f);
                rect.localScale = Vector3.one;
            }

            var icon = BusGoRecoveredPrefabUtility.FindChildByName(item.transform, "Image")
                ?? BusGoRecoveredPrefabUtility.FindChildByName(item.transform, "Icon")
                ?? BusGoRecoveredPrefabUtility.FindChildByName(item.transform, "Prop");
            if (icon != null)
            {
                var image = icon.GetComponent<Image>();
                if (image == null)
                {
                    image = icon.gameObject.AddComponent<Image>();
                }
                image.sprite = app.ResolveRecoveredRewardSprite(reward.Prop);
                image.preserveAspect = true;
                image.raycastTarget = false;
                var iconRect = icon as RectTransform;
                if (iconRect != null)
                {
                    iconRect.sizeDelta = new Vector2(150f, 150f);
                }
            }

            SetTextUnder(item.transform, "num", FormatRewardCount(reward.Num));
            BusGoRecoveredPrefabUtility.PlayAnimations(item);
        }

        private static GameObject CreateFallbackRewardItem(Transform parent)
        {
            var root = new GameObject("FlyProp", typeof(RectTransform), typeof(CanvasGroup));
            root.transform.SetParent(parent, false);
            var icon = new GameObject("Image", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            icon.transform.SetParent(root.transform, false);
            var iconRect = icon.GetComponent<RectTransform>();
            iconRect.anchoredPosition = new Vector2(0f, 24f);
            iconRect.sizeDelta = new Vector2(150f, 150f);
            var label = new GameObject("num", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            label.transform.SetParent(root.transform, false);
            var labelRect = label.GetComponent<RectTransform>();
            labelRect.anchoredPosition = new Vector2(-2f, -72f);
            labelRect.sizeDelta = new Vector2(240f, 100f);
            var text = label.GetComponent<TextMeshProUGUI>();
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 64f;
            text.color = new Color(1f, 0.992f, 0.953f, 1f);
            return root;
        }

        private void SetupDailyBonusPopup(Transform root)
        {
            var config = app.RecoveredHomeFeatureConfig;
            var state = app.RecoveredHomeFeatureState;
            var canClaim = state.CanClaimDailyBonus(DateTime.Now);
            var currentIndex = state.GetDailyBonusIndex(config.DailyBonusRewards.Count);
            BindHomeFeatureButton(root, "claim", BusGoRecoveredHomeFeatureAction.DailyBonusClaim, 0);
            BindHomeFeatureButton(root, "adBtn", BusGoRecoveredHomeFeatureAction.DailyBonusAdClaim, 0);
            BusGoRecoveredPrefabUtility.SetChildActive(root, "claim", canClaim);
            BusGoRecoveredPrefabUtility.SetChildActive(root, "claimGrayBtn", !canClaim);
            SetTextUnder(root, "Top", canClaim ? "Tap to Claim" : "Today Claimed");

            for (var i = 0; i < config.DailyBonusRewards.Count; i++)
            {
                var day = BusGoRecoveredPrefabUtility.FindChildByName(root, "Day" + (i + 1).ToString(CultureInfo.InvariantCulture));
                if (day == null)
                {
                    continue;
                }

                SetTextUnder(day, "TitleY", "Day " + (i + 1).ToString(CultureInfo.InvariantCulture));
                SetTextUnder(day, "TitleB", "Day " + (i + 1).ToString(CultureInfo.InvariantCulture));
                SetRewardBundleText(day, config.DailyBonusRewards[i]);
                var checkedToday = !canClaim && currentIndex == i;
                var checkedPrevious = i < (state.DailyBonusClaimCount % Mathf.Max(1, config.DailyBonusRewards.Count));
                BusGoRecoveredPrefabUtility.SetChildActive(day, "Checked", checkedToday || checkedPrevious);
                BusGoRecoveredPrefabUtility.SetChildActive(day, "Mask", i == currentIndex && canClaim);
            }
        }

        private void SetupDailyRewardPopup(Transform root)
        {
            var config = app.RecoveredHomeFeatureConfig;
            var state = app.RecoveredHomeFeatureState;
            var nextIndex = state.GetNextDailyRewardIndex(config.DailyRewardCoins.Count);
            for (var i = 0; i < config.DailyRewardCoins.Count; i++)
            {
                var item = BusGoRecoveredPrefabUtility.FindChildByName(root, i.ToString(CultureInfo.InvariantCulture));
                if (item == null)
                {
                    continue;
                }

                SetTextUnder(item, "num", "\u00D7" + config.DailyRewardCoins[i].ToString(CultureInfo.InvariantCulture));
                BindHomeFeatureButton(item, "Btn", BusGoRecoveredHomeFeatureAction.DailyRewardClaim, i);
                BindHomeFeatureButton(item, "btn", BusGoRecoveredHomeFeatureAction.DailyRewardAdClaim, i);
                var claimed = state.IsDailyRewardClaimed(i);
                var available = !claimed && i == nextIndex;
                BusGoRecoveredPrefabUtility.SetChildActive(item, "tick", claimed);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "get", claimed);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "state2", claimed);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "state1", available);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "grayBtn", !available && !claimed);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "mask", !available && !claimed);
            }

            var remaining = DateTime.Today.AddDays(1d) - DateTime.Now;
            SetTextUnder(root, "Timer", FormatTimeSpan(remaining));
        }

        private void SetupDailyTaskPopup(Transform root)
        {
            var config = app.RecoveredHomeFeatureConfig;
            var state = app.RecoveredHomeFeatureState;
            SetupDailyTaskItems(root, "DailyItems", config.DailyTasks, state, false);
            SetupDailyTaskItems(root, "WeeklyItems", config.WeeklyTasks, state, true);
            SetupDailyTaskRewardItems(root, "Daily", config.DailyTaskRewards, state, false);
            SetupDailyTaskRewardItems(root, "Weekly", config.WeeklyTaskRewards, state, true);
            RecoverDailyTaskScrollViews(root);
            HideDailyTaskRewardBubbles(root);
            SetTextUnder(root, "daily", FormatTimeSpan(DateTime.Today.AddDays(1d) - DateTime.Now));
            SetTextUnder(root, "weekly", FormatTimeSpan(GetNextWeekStart(DateTime.Now) - DateTime.Now));
            var tabState = root.GetComponent<BusGoRecoveredDailyTaskTabState>();
            if (tabState == null)
            {
                tabState = root.gameObject.AddComponent<BusGoRecoveredDailyTaskTabState>();
            }
            tabState.DailyFill = Mathf.Clamp01((float)state.DailyTaskStar / Mathf.Max(1, config.MaxDailyStar));
            tabState.WeeklyFill = Mathf.Clamp01((float)state.WeeklyTaskStar / Mathf.Max(1, config.MaxWeeklyStar));
            SetFillOn(FindPath(root, "Panel/Progress/Bg/Fill"), tabState.Weekly ? tabState.WeeklyFill : tabState.DailyFill);
            RefreshDailyTaskTabBadge(root, "DailyBtn", CountClaimableTasks(config, state, false) + CountClaimableTaskRewards(config, state, false));
            RefreshDailyTaskTabBadge(root, "WeeklyBtn", CountClaimableTasks(config, state, true) + CountClaimableTaskRewards(config, state, true));
            BindDailyTaskTabButton(root, "DailyBtn", false);
            BindDailyTaskTabButton(root, "WeeklyBtn", true);
            ApplyDailyTaskTab(root, tabState != null && tabState.Weekly);
        }

        private static void RecoverDailyTaskScrollViews(Transform root)
        {
            RecoverDailyTaskScrollView(BusGoRecoveredPrefabUtility.FindChildByName(root, "DailyItems"));
            RecoverDailyTaskScrollView(BusGoRecoveredPrefabUtility.FindChildByName(root, "WeeklyItems"));
        }

        private static void RecoverDailyTaskScrollView(Transform section)
        {
            if (section == null)
            {
                return;
            }

            var scrollView = BusGoRecoveredPrefabUtility.FindChildByName(section, "ScrollView");
            var viewport = scrollView == null ? null : (FindDirectChild(scrollView, "Viewport") ?? BusGoRecoveredPrefabUtility.FindChildByName(scrollView, "Viewport"));
            var content = viewport == null ? null : (FindDirectChild(viewport, "Content") ?? BusGoRecoveredPrefabUtility.FindChildByName(viewport, "Content"));
            if (scrollView == null || viewport == null || content == null)
            {
                return;
            }

            if (viewport.GetComponent<RectMask2D>() == null)
            {
                viewport.gameObject.AddComponent<RectMask2D>();
            }

            var viewportImage = viewport.GetComponent<Image>();
            if (viewportImage != null)
            {
                viewportImage.raycastTarget = true;
                viewportImage.color = new Color(viewportImage.color.r, viewportImage.color.g, viewportImage.color.b, 0.001f);
            }

            var scrollRect = scrollView.GetComponent<ScrollRect>();
            if (scrollRect == null)
            {
                scrollRect = scrollView.gameObject.AddComponent<ScrollRect>();
            }
            scrollRect.viewport = viewport as RectTransform;
            scrollRect.content = content as RectTransform;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 60f;
            scrollRect.verticalNormalizedPosition = 1f;
        }

        private static void HideDailyTaskRewardBubbles(Transform root)
        {
            if (root == null)
            {
                return;
            }

            var transforms = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                var child = transforms[i];
                if (child != null && string.Equals(child.name, "bubble", StringComparison.Ordinal))
                {
                    SetCanvasGroupVisible(child, false);
                    child.gameObject.SetActive(false);
                }
            }
        }

        private void SetupDailyTaskItems(Transform root, string sectionName, List<BusGoRecoveredDailyTaskInfo> tasks, BusGoRecoveredHomeFeatureState state, bool weekly)
        {
            var section = BusGoRecoveredPrefabUtility.FindChildByName(root, sectionName);
            if (section == null || tasks == null)
            {
                return;
            }

            for (var i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                var item = FindDailyTaskItem(section, i);
                if (task == null || item == null)
                {
                    continue;
                }

                var progress = weekly ? state.GetWeeklyProgress(task.Type) : state.GetDailyProgress(task.Type);
                var unlocked = task.UnlockLevel <= 0 || app.LevelNumber >= task.UnlockLevel;
                var claimed = state.IsTaskClaimed(weekly, task.Id);
                var claimable = unlocked && !claimed && progress >= task.Target;
                SetTextUnder(item, "Title", task.GetRecoveredTitle());
                SetTextUnder(item, "cur", Mathf.Min(progress, task.Target).ToString(CultureInfo.InvariantCulture));
                SetTextUnder(item, "target1", task.Target.ToString(CultureInfo.InvariantCulture));
                SetTextUnder(item, "target2", task.Target.ToString(CultureInfo.InvariantCulture));
                SetTextUnder(item, "star", task.Star.ToString(CultureInfo.InvariantCulture));
                SetFillUnder(item, "Fill", Mathf.Clamp01((float)progress / Mathf.Max(1, task.Target)));
                BusGoRecoveredPrefabUtility.SetChildActive(item, "lock", !unlocked);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "Completed", claimed);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "redPoint", claimable);
                var lockRoot = BusGoRecoveredPrefabUtility.FindChildByName(item, "lock");
                if (lockRoot != null)
                {
                    SetFirstText(BusGoRecoveredPrefabUtility.FindChildByName(lockRoot, "Text"), "Level " + Mathf.Max(1, task.UnlockLevel).ToString(CultureInfo.InvariantCulture));
                }
                BindHomeFeatureButton(item, "Btn", weekly ? BusGoRecoveredHomeFeatureAction.WeeklyTaskClaim : BusGoRecoveredHomeFeatureAction.DailyTaskClaim, i);
                SetCanvasGroupInteractable(BusGoRecoveredPrefabUtility.FindChildByName(item, "Btn"), claimable);
            }
        }

        private void SetupDailyTaskRewardItems(Transform root, string sectionName, List<BusGoRecoveredDailyTaskReward> rewards, BusGoRecoveredHomeFeatureState state, bool weekly)
        {
            var section = BusGoRecoveredPrefabUtility.FindChildByName(root, sectionName);
            if (section == null || rewards == null)
            {
                return;
            }

            var stars = weekly ? state.WeeklyTaskStar : state.DailyTaskStar;
            for (var i = 0; i < rewards.Count; i++)
            {
                var reward = rewards[i];
                var item = FindDailyTaskRewardGift(section, reward == null ? i : reward.Sort);
                if (reward == null || item == null)
                {
                    continue;
                }

                var claimed = state.IsTaskRewardClaimed(weekly, i);
                var claimable = !claimed && stars >= reward.Require;
                SetFirstText(FindDirectChild(item, "Text"), reward.Require.ToString(CultureInfo.InvariantCulture));
                SetRewardBubbleItems(item, reward.Rewards);
                var chest = FindDirectChild(item, "Chest") ?? BusGoRecoveredPrefabUtility.FindChildByName(item, "Chest");
                BusGoRecoveredPrefabUtility.SetChildActive(chest, "Open", claimed);
                BusGoRecoveredPrefabUtility.SetChildActive(chest, "Close", !claimed);
                BusGoRecoveredPrefabUtility.SetChildActive(item, "redPoint", claimable);
                SetFirstText(BusGoRecoveredPrefabUtility.FindChildByName(item, "redPoint"), "!");
                BindHomeFeatureButton(item, "Btn", weekly ? BusGoRecoveredHomeFeatureAction.WeeklyTaskRewardClaim : BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim, i);
                BindHomeFeatureButton(item, "Open", weekly ? BusGoRecoveredHomeFeatureAction.WeeklyTaskRewardClaim : BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim, i);
                SetCanvasGroupInteractable(BusGoRecoveredPrefabUtility.FindChildByName(item, "Btn"), claimable);
                SetCanvasGroupInteractable(BusGoRecoveredPrefabUtility.FindChildByName(item, "Open"), claimable);
            }
        }

        private void RefreshDailyTaskTabBadge(Transform root, string tabName, int count)
        {
            var tab = BusGoRecoveredPrefabUtility.FindChildByName(root, tabName);
            if (tab == null)
            {
                return;
            }

            var redPoint = BusGoRecoveredPrefabUtility.FindChildByName(tab, "redPoint");
            if (redPoint != null)
            {
                redPoint.gameObject.SetActive(count > 0);
                SetFirstText(redPoint, count > 1 ? count.ToString(CultureInfo.InvariantCulture) : "!");
            }
        }

        private void BindDailyTaskTabButton(Transform root, string childName, bool weekly)
        {
            var child = BusGoRecoveredPrefabUtility.FindChildByName(root, childName);
            if (child == null)
            {
                return;
            }

            var oldButton = child.GetComponent<BusGoOriginalUiButton>();
            if (oldButton != null)
            {
                oldButton.enabled = false;
                BusGoRecoveredPrefabUtility.DestroyRuntimeComponent(oldButton);
            }

            EnsurePointerTarget(child);
            var tab = child.GetComponent<BusGoRecoveredDailyTaskTabButton>();
            if (tab == null)
            {
                tab = child.gameObject.AddComponent<BusGoRecoveredDailyTaskTabButton>();
            }
            tab.Initialize(root, weekly);
        }

        internal static void ApplyDailyTaskTab(Transform root, bool weekly)
        {
            if (root == null)
            {
                return;
            }

            var state = root.GetComponent<BusGoRecoveredDailyTaskTabState>();
            if (state == null)
            {
                state = root.gameObject.AddComponent<BusGoRecoveredDailyTaskTabState>();
            }
            state.Weekly = weekly;
            SetFillOn(FindPath(root, "Panel/Progress/Bg/Fill"), weekly ? state.WeeklyFill : state.DailyFill);

            SetDailyTaskSectionVisible(BusGoRecoveredPrefabUtility.FindChildByName(root, "DailyItems"), !weekly);
            SetDailyTaskSectionVisible(BusGoRecoveredPrefabUtility.FindChildByName(root, "WeeklyItems"), weekly);
            SetTabVisual(root, "DailyBtn", !weekly);
            SetTabVisual(root, "WeeklyBtn", weekly);
            var dailyTimer = BusGoRecoveredPrefabUtility.FindChildByName(root, "daily");
            if (dailyTimer != null)
            {
                dailyTimer.gameObject.SetActive(!weekly);
            }
            var weeklyTimer = BusGoRecoveredPrefabUtility.FindChildByName(root, "weekly");
            if (weeklyTimer != null)
            {
                weeklyTimer.gameObject.SetActive(weekly);
            }
        }

        private static void SetTabVisual(Transform root, string tabName, bool selected)
        {
            var tab = BusGoRecoveredPrefabUtility.FindChildByName(root, tabName);
            if (tab == null)
            {
                return;
            }

            var content = BusGoRecoveredPrefabUtility.FindChildByName(tab, "Content") ?? tab;
            SetChildActiveExact(content, "green", selected);
            SetChildActiveExact(content, "blue", !selected);
        }

        private static void SetDailyTaskSectionVisible(Transform section, bool visible)
        {
            if (section == null)
            {
                return;
            }

            section.gameObject.SetActive(visible);
            SetCanvasGroupVisible(section, visible);
        }

        private static Transform FindDailyTaskItem(Transform section, int taskIndex)
        {
            var originalSlots = new[] { 1, 2, 4, 5, 6, 7 };
            var slot = taskIndex >= 0 && taskIndex < originalSlots.Length ? originalSlots[taskIndex] : taskIndex + 1;
            return BusGoRecoveredPrefabUtility.FindChildByName(section, "Item" + slot.ToString(CultureInfo.InvariantCulture));
        }

        private static Transform FindDailyTaskRewardGift(Transform section, int sort)
        {
            var slotNumber = Mathf.Max(1, sort + 1);
            var slot = FindDirectChild(section, slotNumber.ToString(CultureInfo.InvariantCulture))
                ?? BusGoRecoveredPrefabUtility.FindChildByName(section, slotNumber.ToString(CultureInfo.InvariantCulture));
            if (slot == null)
            {
                return null;
            }
            return FindDirectChild(slot, "Gift") ?? BusGoRecoveredPrefabUtility.FindChildByName(slot, "Gift") ?? slot;
        }

        private static void SetRewardBubbleItems(Transform gift, List<BusGoRecoveredRewardItem> rewards)
        {
            var bubble = BusGoRecoveredPrefabUtility.FindChildByName(gift, "bubble");
            if (bubble == null)
            {
                return;
            }

            for (var i = 0; i < 3; i++)
            {
                var item = FindDirectChild(bubble, "reward" + (i + 1).ToString(CultureInfo.InvariantCulture))
                    ?? BusGoRecoveredPrefabUtility.FindChildByName(bubble, "reward" + (i + 1).ToString(CultureInfo.InvariantCulture));
                if (item == null)
                {
                    continue;
                }

                var active = rewards != null && i < rewards.Count && rewards[i] != null;
                item.gameObject.SetActive(active);
                if (active)
                {
                    SetFirstText(BusGoRecoveredPrefabUtility.FindChildByName(item, "Text"), FormatRewardCount(rewards[i].Num));
                }
            }
        }

        private void SetupPrizeWheelPopup(Transform root)
        {
            var config = app.RecoveredHomeFeatureConfig;
            var state = app.RecoveredHomeFeatureState;
            for (var i = 0; i < config.PrizeWheelRewards.Count; i++)
            {
                var reward = config.PrizeWheelRewards[i];
                SetTextUnder(root, "Text" + (i + 1).ToString(CultureInfo.InvariantCulture), reward == null ? string.Empty : reward.Num.ToString(CultureInfo.InvariantCulture));
            }

            var target = state.GetPrizeWheelTarget(config);
            var now = DateTime.Now;
            var canFree = state.CanFreeSpin(config);
            var adCooldownReady = state.CanAdSpin(config, now);
            var adReady = adCooldownReady && app.IsRecoveredRewardedAdReady(BusGoOriginalFlowController.PrizeWheelAdPlacement);
            SetTextUnder(root, "cur", state.PrizeWheelProgress.ToString(CultureInfo.InvariantCulture));
            SetTextUnder(root, "target", target.ToString(CultureInfo.InvariantCulture));
            SetTextUnder(root, "spinHelp", "Win " + target.ToString(CultureInfo.InvariantCulture) + " levels to spin the Wheel");
            SetTextUnder(root, "countdownTxt", GetPrizeWheelAdStateText(adCooldownReady, adReady, state.GetPrizeWheelAdRemaining(config, now)));
            SetFillUnder(root, "fill", Mathf.Clamp01((float)state.PrizeWheelProgress / Mathf.Max(1, target)));
            ApplyPrizeWheelButtonState(root, canFree, adCooldownReady, adReady);

            var spin = BusGoRecoveredPrefabUtility.FindChildByName(root, "spin");
            BindHomeFeatureTransform(spin, BusGoRecoveredHomeFeatureAction.PrizeWheelSpin, 0);
            BindHomeFeatureTransform(spin == null ? null : (FindDirectChild(spin, "btn") ?? BusGoRecoveredPrefabUtility.FindChildByName(spin, "btn")), BusGoRecoveredHomeFeatureAction.PrizeWheelSpin, 0);

            var adSpin = BusGoRecoveredPrefabUtility.FindChildByName(root, "adSpin");
            BindHomeFeatureTransform(adSpin, BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin, 0);
            BindHomeFeatureTransform(adSpin == null ? null : (FindDirectChild(adSpin, "adBtn") ?? BusGoRecoveredPrefabUtility.FindChildByName(adSpin, "adBtn")), BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin, 0);

            var adSpinGray = BusGoRecoveredPrefabUtility.FindChildByName(root, "adSpinGray");
            BindHomeFeatureTransform(adSpinGray, BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin, 0);
            BindHomeFeatureTransform(adSpinGray == null ? null : (FindDirectChild(adSpinGray, "btn") ?? BusGoRecoveredPrefabUtility.FindChildByName(adSpinGray, "btn")), BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin, 0);
        }

        private static string GetPrizeWheelAdStateText(bool adCooldownReady, bool adReady, TimeSpan remaining)
        {
            if (!adCooldownReady)
            {
                return FormatTimeSpan(remaining);
            }
            return adReady ? "Free" : "No Ad";
        }

        private static void ApplyPrizeWheelButtonState(Transform root, bool canFree, bool adCooldownReady, bool adReady)
        {
            var spin = BusGoRecoveredPrefabUtility.FindChildByName(root, "spin");
            var spinBtn = spin == null ? null : (FindDirectChild(spin, "btn") ?? BusGoRecoveredPrefabUtility.FindChildByName(spin, "btn"));
            var spinContent = spinBtn == null ? null : (FindDirectChild(spinBtn, "Content") ?? BusGoRecoveredPrefabUtility.FindChildByName(spinBtn, "Content"));
            SetChildActiveExact(spinContent, "green", canFree);
            SetChildActiveExact(spinContent, "gray", !canFree);
            SetCanvasGroupInteractable(spinBtn ?? spin, canFree);

            var adSpin = BusGoRecoveredPrefabUtility.FindChildByName(root, "adSpin");
            var adSpinGray = BusGoRecoveredPrefabUtility.FindChildByName(root, "adSpinGray");
            if (adSpin != null)
            {
                adSpin.gameObject.SetActive(adReady);
                SetCanvasGroupInteractable(adSpin, adReady);
                BusGoRecoveredPrefabUtility.SetChildActive(adSpin, "noAd", false);
            }
            if (adSpinGray != null)
            {
                adSpinGray.gameObject.SetActive(!adReady);
                SetCanvasGroupInteractable(adSpinGray, adCooldownReady);
                BusGoRecoveredPrefabUtility.SetChildActive(adSpinGray, "noAd", adCooldownReady && !adReady);
            }
        }

        private void BindHomeFeatureButton(Transform root, string childName, BusGoRecoveredHomeFeatureAction action, int index)
        {
            var child = BusGoRecoveredPrefabUtility.FindChildByName(root, childName);
            if (child == null)
            {
                return;
            }
            BindHomeFeatureTransform(child, action, index);
        }

        private void BindHomeFeatureTransform(Transform child, BusGoRecoveredHomeFeatureAction action, int index)
        {
            if (child == null)
            {
                return;
            }

            BindTransform(child, BusGoOriginalUiAction.Purchase);
            var button = child.GetComponent<BusGoRecoveredHomeFeatureButton>();
            if (button == null)
            {
                button = child.gameObject.AddComponent<BusGoRecoveredHomeFeatureButton>();
            }
            button.Initialize(app, action, index);
        }

        private static void SetRewardBundleText(Transform root, BusGoRecoveredRewardBundle bundle)
        {
            if (bundle == null || bundle.Rewards.Count == 0)
            {
                return;
            }

            SetRewardItemsText(root, bundle.Rewards);
        }

        private static void SetRewardItemsText(Transform root, List<BusGoRecoveredRewardItem> rewards)
        {
            if (root == null || rewards == null || rewards.Count == 0)
            {
                return;
            }

            var countText = FormatRewardCount(rewards[0].Num);
            if (BusGoRecoveredPrefabUtility.FindChildByName(root, "Count") != null)
            {
                SetTextUnder(root, "Count", countText);
                return;
            }

            if (string.Equals(root.name, "Day7", StringComparison.Ordinal))
            {
                SetTextUnder(root, "Text", countText);
            }
        }

        private static string FormatRewardCount(int count)
        {
            return "\u00D7" + count.ToString(CultureInfo.InvariantCulture);
        }

        private static void SetFirstText(Transform root, string value)
        {
            if (root == null)
            {
                return;
            }

            var text = root.GetComponent<TMP_Text>() ?? root.GetComponentInChildren<TMP_Text>(true);
            if (text != null)
            {
                text.text = value;
                text.SetAllDirty();
            }
        }

        private static void SetFillUnder(Transform root, string childName, float fillAmount)
        {
            if (root == null || string.IsNullOrEmpty(childName))
            {
                return;
            }

            var child = BusGoRecoveredPrefabUtility.FindChildByName(root, childName);
            if (child == null)
            {
                return;
            }

            var image = child.GetComponent<Image>();
            if (image != null)
            {
                image.fillAmount = Mathf.Clamp01(fillAmount);
            }
            var slider = child.GetComponent<Slider>();
            if (slider != null)
            {
                slider.value = Mathf.Clamp01(fillAmount);
            }
        }

        private static void SetFillOn(Transform child, float fillAmount)
        {
            if (child == null)
            {
                return;
            }

            var image = child.GetComponent<Image>();
            if (image != null)
            {
                image.fillAmount = Mathf.Clamp01(fillAmount);
            }
            var slider = child.GetComponent<Slider>();
            if (slider != null)
            {
                slider.value = Mathf.Clamp01(fillAmount);
            }
        }

        private static void SetCanvasGroupVisible(Transform root, bool visible)
        {
            if (root == null)
            {
                return;
            }

            var group = root.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = root.gameObject.AddComponent<CanvasGroup>();
            }
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }

        private static void SetCanvasGroupInteractable(Transform root, bool interactable)
        {
            if (root == null)
            {
                return;
            }

            var group = root.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = root.gameObject.AddComponent<CanvasGroup>();
            }
            group.alpha = 1f;
            group.interactable = interactable;
            group.blocksRaycasts = interactable;
        }

        private static string FormatTimeSpan(TimeSpan time)
        {
            if (time <= TimeSpan.Zero)
            {
                return "0m";
            }
            if (time.TotalHours >= 1d)
            {
                return Mathf.CeilToInt((float)time.TotalHours).ToString(CultureInfo.InvariantCulture) + "h";
            }
            return Mathf.CeilToInt((float)time.TotalMinutes).ToString(CultureInfo.InvariantCulture) + "m";
        }

        private static DateTime GetNextWeekStart(DateTime now)
        {
            var daysUntilMonday = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
            if (daysUntilMonday == 0)
            {
                daysUntilMonday = 7;
            }
            return now.Date.AddDays(daysUntilMonday);
        }

        public void ClosePopup()
        {
            CloseRewardPopup();
            if (popupRoot != null)
            {
                BusGoRecoveredPrefabUtility.DestroyRuntimeObject(popupRoot);
                popupRoot = null;
            }
        }

        private void ShowPopup(GameObject prefab, BusGoOriginalUiAction primaryAction)
        {
            ClosePopup();
            if (prefab == null)
            {
                return;
            }

            popupRoot = BusGoRecoveredPrefabUtility.Instantiate(prefab, GetPopupLayer());
            popupRoot.name = prefab.name + "_OriginalFlow";
            PrepareUiPageRoot(popupRoot, 30000, uiRoot == null);
            AssignUiCamera(popupRoot);
            DisableGraphicRaycasts(popupRoot);
            NormalizeClockIdlePointers(popupRoot.transform);
            BindCommonButtons(popupRoot.transform, primaryAction);
            Bind(popupRoot.transform, "continueBtn", BusGoOriginalUiAction.Next);
            Bind(popupRoot.transform, "btn", primaryAction);
            Bind(popupRoot.transform, "adBtn", primaryAction);
            Bind(popupRoot.transform, "coinBtn", primaryAction);
            Bind(popupRoot.transform, "coinBtnSingle", primaryAction);
            Bind(popupRoot.transform, "closeBtn", BusGoOriginalUiAction.ClosePopup);
            Bind(popupRoot.transform, "Close", BusGoOriginalUiAction.ClosePopup);
            Bind(popupRoot.transform, "close", BusGoOriginalUiAction.ClosePopup);
            Bind(popupRoot.transform, "okBtn", BusGoOriginalUiAction.ClosePopup);
            Bind(popupRoot.transform, "noBtn", BusGoOriginalUiAction.ClosePopup);
            Bind(popupRoot.transform, "yesBtn", BusGoOriginalUiAction.ReturnHome);
            Bind(popupRoot.transform, "homeBtn", BusGoOriginalUiAction.ReturnHome);
            Bind(popupRoot.transform, "tryAgainBtn", BusGoOriginalUiAction.Restart);
            Bind(popupRoot.transform, "replayBtn", BusGoOriginalUiAction.Restart);
            Bind(popupRoot.transform, "SoundBtn", BusGoOriginalUiAction.ToggleSound);
            Bind(popupRoot.transform, "MusicBtn", BusGoOriginalUiAction.ToggleMusic);
            Bind(popupRoot.transform, "VibrateBtn", BusGoOriginalUiAction.ToggleVibrate);
            Bind(popupRoot.transform, "languageBtn", BusGoOriginalUiAction.Language);
            Bind(popupRoot.transform, "privacyBtn", BusGoOriginalUiAction.Privacy);
            Bind(popupRoot.transform, "userRightBtn", BusGoOriginalUiAction.UserRight);
            Bind(popupRoot.transform, "feedbackBtn", BusGoOriginalUiAction.Feedback);
            Bind(popupRoot.transform, "quitBtn", BusGoOriginalUiAction.Exit);
            Bind(popupRoot.transform, "restoreBtn", BusGoOriginalUiAction.Restore);
        }

        private void BindRecoveredStoreProductButtons(Transform root)
        {
            if (root == null)
            {
                return;
            }

            var transforms = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                var child = transforms[i];
                if (child == null || child == root)
                {
                    continue;
                }

                if (!LooksLikePurchaseButton(child.name))
                {
                    continue;
                }

                BusGoRecoveredPurchaseProductType type;
                if (BusGoRecoveredPurchaseCatalog.TryResolveProductTypeFromHierarchy(HierarchyPath(child), out type))
                {
                    BindTransform(child, BusGoOriginalUiAction.Purchase);
                    var button = child.GetComponent<BusGoOriginalPurchaseButton>();
                    if (button == null)
                    {
                        button = child.gameObject.AddComponent<BusGoOriginalPurchaseButton>();
                    }
                    button.Initialize(app, type, HierarchyPath(child));
                }
            }
        }

        private void BindPurchase(Transform root, string childName, BusGoRecoveredPurchaseProductType productType)
        {
            var child = BusGoRecoveredPrefabUtility.FindChildByName(root, childName);
            if (child == null)
            {
                return;
            }

            BindTransform(child, BusGoOriginalUiAction.Purchase);
            var button = child.GetComponent<BusGoOriginalPurchaseButton>();
            if (button == null)
            {
                button = child.gameObject.AddComponent<BusGoOriginalPurchaseButton>();
            }
            button.Initialize(app, productType, HierarchyPath(child));
        }

        private static bool LooksLikePurchaseButton(string rawName)
        {
            if (string.IsNullOrEmpty(rawName))
            {
                return false;
            }

            var name = rawName.Replace(" ", string.Empty).Replace("_", string.Empty).Replace("-", string.Empty).ToLowerInvariant();
            if (name.Contains("close") || name.Contains("restore") || name.Contains("free") || name.Contains("nopurchase"))
            {
                return false;
            }

            return name == "btn"
                || name == "buybtn"
                || name == "purchasebtn"
                || name == "mpurchasebtn1"
                || name == "mpurchasebtn2"
                || name == "mpurchasebtn3"
                || name == "mallpurchasebtn"
                || name.Contains("coinitem")
                || name.Contains("subscription")
                || name.EndsWith("packitem", StringComparison.Ordinal)
                || name.EndsWith("btn", StringComparison.Ordinal);
        }

        private static string HierarchyPath(Transform transform)
        {
            if (transform == null)
            {
                return string.Empty;
            }

            var path = transform.name;
            var parent = transform.parent;
            while (parent != null)
            {
                path = parent.name + "/" + path;
                parent = parent.parent;
            }
            return path;
        }

        private static void ApplyRecoveredPurchasePrices(Transform root, BusGoRecoveredPurchaseCatalog catalog)
        {
            if (root == null || catalog == null)
            {
                return;
            }

            var texts = root.GetComponentsInChildren<TMP_Text>(true);
            for (var i = 0; i < texts.Length; i++)
            {
                var text = texts[i];
                if (text == null)
                {
                    continue;
                }

                BusGoRecoveredPurchaseProductType type;
                BusGoRecoveredPurchaseProduct product;
                if (BusGoRecoveredPurchaseCatalog.TryResolveProductTypeFromHierarchy(HierarchyPath(text.transform), out type) && catalog.TryGetProduct(type, out product) && !string.IsNullOrEmpty(product.Price))
                {
                    var name = text.name.Replace(" ", string.Empty).ToLowerInvariant();
                    if (name.Contains("price") || name == "text")
                    {
                        text.text = product.Price;
                        text.SetAllDirty();
                    }
                }
            }
        }

        private GameObject ResolveGuidePrefab(BusGoRecoveredGuideType guideType)
        {
            switch (guideType)
            {
                case BusGoRecoveredGuideType.Garage:
                    return uiGuideGaragePrefab != null ? uiGuideGaragePrefab : LoadGuidePrefabInEditor("UIGuideGarage");
                case BusGoRecoveredGuideType.Blind:
                    return uiGuideBlindPrefab != null ? uiGuideBlindPrefab : LoadGuidePrefabInEditor("UIGuideBlind");
                case BusGoRecoveredGuideType.Convey:
                    return uiGuideConveyPrefab != null ? uiGuideConveyPrefab : LoadGuidePrefabInEditor("UIGuideConvey");
                default:
                    return null;
            }
        }

        private static GameObject LoadGuidePrefabInEditor(string prefabName)
        {
#if UNITY_EDITOR
            return AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/UI/Game/" + prefabName + ".prefab");
#else
            return null;
#endif
        }

        private void EnsureUiRoot()
        {
            if (uiRoot != null)
            {
                return;
            }

            if (uiRootPrefab == null)
            {
                mainLayer = app.transform;
                middleLayer = app.transform;
                return;
            }

            uiRoot = BusGoRecoveredPrefabUtility.Instantiate(uiRootPrefab, app.transform);
            uiRoot.name = "UIRoot_OriginalFlow";
            uiRoot.SetActive(true);
            PrepareUiManagerRoot(uiRoot);
            AssignUiCamera(uiRoot);
            backgroundLayer = FindDirectChild(uiRoot.transform, "Bg") ?? uiRoot.transform;
            PrepareBackgroundLayer(backgroundLayer);
            mainLayer = FindDirectChild(uiRoot.transform, "Main") ?? uiRoot.transform;
            middleLayer = FindDirectChild(uiRoot.transform, "Middle") ?? mainLayer;
        }

        private void EnsureHomeBackground()
        {
            if (homeBackgroundRoot != null || uiHomeBgPrefab == null)
            {
                return;
            }

            homeBackgroundRoot = BusGoRecoveredPrefabUtility.Instantiate(uiHomeBgPrefab, GetBackgroundLayer());
            homeBackgroundRoot.name = "UIHomeBg_OriginalFlow";
            PrepareHomeBackgroundRoot(homeBackgroundRoot);
            DisableGraphicRaycasts(homeBackgroundRoot);
            PlayHomeBackgroundAnimations(homeBackgroundRoot);
        }

        private Transform GetBackgroundLayer()
        {
            EnsureUiRoot();
            return backgroundLayer == null ? GetMainLayer() : backgroundLayer;
        }

        private Transform GetMainLayer()
        {
            EnsureUiRoot();
            return mainLayer == null ? app.transform : mainLayer;
        }

        private Transform GetPopupLayer()
        {
            EnsureUiRoot();
            return middleLayer == null ? GetMainLayer() : middleLayer;
        }

        private void AssignUiCamera(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            var uiCamera = ResolveUiCamera();
            if (uiCamera == null)
            {
                return;
            }

            var canvases = root.GetComponentsInChildren<Canvas>(true);
            for (var i = 0; i < canvases.Length; i++)
            {
                var canvas = canvases[i];
                if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null)
                {
                    canvas.worldCamera = uiCamera;
                }
            }
        }

        private static Camera ResolveUiCamera()
        {
            var named = GameObject.Find("UI Camera");
            if (named != null)
            {
                var camera = named.GetComponent<Camera>();
                if (camera != null)
                {
                    return camera;
                }
            }

            var cameras = UnityEngine.Object.FindObjectsOfType<Camera>();
            for (var i = 0; i < cameras.Length; i++)
            {
                if (cameras[i] != null && cameras[i].name.IndexOf("UI", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return cameras[i];
                }
            }
            return null;
        }

        private void Bind(Transform root, string childName, BusGoOriginalUiAction action)
        {
            var child = BusGoRecoveredPrefabUtility.FindChildByName(root, childName);
            if (child == null)
            {
                return;
            }

            BindTransform(child, action);
        }

        private void BindProp(Transform root, string childName, BusGoOriginalUiAction action)
        {
            var child = FindPropButtonRoot(root, childName);
            if (child == null)
            {
                return;
            }

            BindTransform(child, action);
            var content = BusGoRecoveredPrefabUtility.FindChildByName(child, "Content");
            if (content != null)
            {
                BindTransform(content, action);
            }
            var add = BusGoRecoveredPrefabUtility.FindChildByName(child, "add");
            if (add != null)
            {
                BindTransform(add, action);
            }
        }

        private void BindCommonButtons(Transform root, BusGoOriginalUiAction defaultAction)
        {
            if (root == null)
            {
                return;
            }

            var transforms = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                var child = transforms[i];
                if (child == null || child == root)
                {
                    continue;
                }

                BusGoOriginalUiAction action;
                if (TryResolveCommonAction(child.name, defaultAction, out action))
                {
                    BindTransform(child, action);
                }
            }
        }

        private void BindTransform(Transform child, BusGoOriginalUiAction action)
        {
            var button = child.GetComponent<BusGoOriginalUiButton>();
            if (button == null)
            {
                button = child.gameObject.AddComponent<BusGoOriginalUiButton>();
            }
            button.Initialize(app, action);
            EnsurePointerTarget(child);
        }

        private static void EnsurePointerTarget(Transform child)
        {
            if (child == null)
            {
                return;
            }

            var graphics = child.GetComponentsInChildren<Graphic>(true);
            if (graphics.Length == 0)
            {
                var image = child.gameObject.AddComponent<Image>();
                image.color = new Color(1f, 1f, 1f, 0f);
                image.raycastTarget = true;
            }
            else
            {
                for (var i = 0; i < graphics.Length; i++)
                {
                    if (graphics[i] != null)
                    {
                        graphics[i].raycastTarget = true;
                    }
                }
            }
        }

        private static bool TryResolveCommonAction(string rawName, BusGoOriginalUiAction defaultAction, out BusGoOriginalUiAction action)
        {
            action = defaultAction;
            if (string.IsNullOrEmpty(rawName))
            {
                return false;
            }

            var name = rawName.Replace(" ", string.Empty).Replace("_", string.Empty).Replace("-", string.Empty).ToLowerInvariant();
            var looksLikeControl =
                name.Contains("btn") ||
                name == "button" ||
                name == "btn" ||
                name == "close" ||
                name == "ok" ||
                name == "yes" ||
                name == "no" ||
                name == "claim" ||
                name == "free" ||
                name == "nopurchase" ||
                name.EndsWith("item", StringComparison.Ordinal);

            if (!looksLikeControl)
            {
                return false;
            }

            if (name.Contains("close") || name == "no" || name == "nobtn" || name == "ok" || name == "okbtn")
            {
                action = BusGoOriginalUiAction.ClosePopup;
                return true;
            }
            if (name.Contains("home"))
            {
                action = BusGoOriginalUiAction.ReturnHome;
                return true;
            }
            if (name.Contains("play") || name.Contains("start"))
            {
                action = BusGoOriginalUiAction.StartGame;
                return true;
            }
            if (name.Contains("replay") || name.Contains("tryagain") || name.Contains("restart"))
            {
                action = defaultAction == BusGoOriginalUiAction.Restart ? BusGoOriginalUiAction.Restart : BusGoOriginalUiAction.Replay;
                return true;
            }
            if (name.Contains("setting"))
            {
                action = BusGoOriginalUiAction.Settings;
                return true;
            }
            if (name.Contains("sound"))
            {
                action = BusGoOriginalUiAction.ToggleSound;
                return true;
            }
            if (name.Contains("music"))
            {
                action = BusGoOriginalUiAction.ToggleMusic;
                return true;
            }
            if (name.Contains("vibrate"))
            {
                action = BusGoOriginalUiAction.ToggleVibrate;
                return true;
            }
            if (name.Contains("language"))
            {
                action = BusGoOriginalUiAction.Language;
                return true;
            }
            if (name.Contains("privacy"))
            {
                action = BusGoOriginalUiAction.Privacy;
                return true;
            }
            if (name.Contains("userright"))
            {
                action = BusGoOriginalUiAction.UserRight;
                return true;
            }
            if (name.Contains("feedback"))
            {
                action = BusGoOriginalUiAction.Feedback;
                return true;
            }
            if (name.Contains("quit") || name.Contains("exit"))
            {
                action = BusGoOriginalUiAction.Exit;
                return true;
            }
            if (name.Contains("restore"))
            {
                action = BusGoOriginalUiAction.Restore;
                return true;
            }
            if (name.Contains("adremove") || name.Contains("removead"))
            {
                action = BusGoOriginalUiAction.RemoveAdPopup;
                return true;
            }
            if (name.Contains("adpack"))
            {
                action = BusGoOriginalUiAction.AdPackPopup;
                return true;
            }
            if (name.Contains("cheer"))
            {
                action = BusGoOriginalUiAction.CheerPackPopup;
                return true;
            }
            if (name.Contains("starter") || name.Contains("sale"))
            {
                action = BusGoOriginalUiAction.StarterPackPopup;
                return true;
            }
            if (name.Contains("threeforone") || name.Contains("tfo"))
            {
                action = BusGoOriginalUiAction.ThreeForOnePackPopup;
                return true;
            }
            if (name.Contains("dailybonus"))
            {
                action = BusGoOriginalUiAction.DailyBonus;
                return true;
            }
            if (name.Contains("dailyreward"))
            {
                action = BusGoOriginalUiAction.DailyReward;
                return true;
            }
            if (name.Contains("dailytask") || name == "dailybtn" || name == "weeklybtn")
            {
                action = BusGoOriginalUiAction.DailyTask;
                return true;
            }
            if (name.Contains("prize") || name.Contains("wheel"))
            {
                action = BusGoOriginalUiAction.PrizeWheel;
                return true;
            }
            if (name.Contains("collection"))
            {
                action = BusGoOriginalUiAction.Collection;
                return true;
            }
            if (name.Contains("changecar"))
            {
                action = BusGoOriginalUiAction.SortCar;
                return true;
            }
            if (name.Contains("addparking") || name.Contains("addpark"))
            {
                action = BusGoOriginalUiAction.AddSlot;
                return true;
            }
            if (name.Contains("vip"))
            {
                action = BusGoOriginalUiAction.Vip;
                return true;
            }
            if (name.Contains("sortpassenger"))
            {
                action = BusGoOriginalUiAction.SortQueue;
                return true;
            }
            if (name.Contains("helicopter"))
            {
                action = BusGoOriginalUiAction.Vip;
                return true;
            }
            if (name.Contains("store") || name.Contains("pack") || name.Contains("purchase") || name.Contains("coinitem"))
            {
                action = BusGoOriginalUiAction.Store;
                return true;
            }

            return true;
        }

        private static void PrepareUiManagerRoot(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            StretchRect(root.transform);
            SetDirectChildActive(root.transform, "Loading", false);
            SetDirectChildActive(root.transform, "Shield", false);
            SetDirectChildActive(root.transform, "HotAd", false);
            DisableGraphicRaycasts(root);

            var canvases = root.GetComponentsInChildren<Canvas>(true);
            for (var i = 0; i < canvases.Length; i++)
            {
                if (canvases[i] == null)
                {
                    continue;
                }
                canvases[i].enabled = true;
                if (canvases[i].GetComponent<GraphicRaycaster>() == null)
                {
                    canvases[i].gameObject.AddComponent<GraphicRaycaster>();
                }
            }
        }

        private static void PrepareBackgroundLayer(Transform layer)
        {
            if (layer == null)
            {
                return;
            }

            layer.gameObject.SetActive(true);
            StretchRect(layer);
            layer.localScale = Vector3.one;

            var canvas = layer.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = layer.gameObject.AddComponent<Canvas>();
            }
            canvas.enabled = true;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = ResolveUiCamera();
            canvas.overrideSorting = true;
            canvas.sortingOrder = 0;

            var group = layer.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = layer.gameObject.AddComponent<CanvasGroup>();
            }
            group.alpha = 1f;
            group.interactable = false;
            group.blocksRaycasts = false;

            var raycaster = layer.GetComponent<GraphicRaycaster>();
            if (raycaster != null)
            {
                raycaster.enabled = false;
            }
        }

        private static Transform EnsureFullScreenInputBlocker(GameObject root, string blockerName)
        {
            if (root == null || string.IsNullOrEmpty(blockerName))
            {
                return null;
            }

            var blocker = FindDirectChild(root.transform, blockerName);
            if (blocker == null)
            {
                var blockerObject = new GameObject(blockerName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                blocker = blockerObject.transform;
                blocker.SetParent(root.transform, false);
                blocker.SetAsFirstSibling();
            }

            blocker.gameObject.SetActive(true);
            StretchRect(blocker);
            var image = blocker.GetComponent<Image>();
            if (image == null)
            {
                image = blocker.gameObject.AddComponent<Image>();
            }
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = true;
            return blocker;
        }

        private static void PrepareHomeBackgroundRoot(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            StretchRect(root.transform);
            root.transform.localScale = Vector3.one;
            var group = root.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = root.AddComponent<CanvasGroup>();
            }
            group.alpha = 1f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        private static void PlayHomeBackgroundAnimations(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            BusGoRecoveredPrefabUtility.PlayAnimations(root);
            var spines = root.GetComponentsInChildren<SkeletonAnimation>(true);
            for (var i = 0; i < spines.Length; i++)
            {
                var spine = spines[i];
                if (spine == null)
                {
                    continue;
                }

                spine.gameObject.SetActive(true);
                spine.Initialize(false);
                if (spine.AnimationState != null && spine.SkeletonDataAsset != null && spine.SkeletonDataAsset.GetSkeletonData(false) != null)
                {
                    var skeletonData = spine.SkeletonDataAsset.GetSkeletonData(false);
                    if (skeletonData.FindAnimation("Appear") != null)
                    {
                        spine.AnimationState.SetAnimation(0, "Appear", false);
                        if (skeletonData.FindAnimation("Idle") != null)
                        {
                            spine.AnimationState.AddAnimation(0, "Idle", true, 0f);
                        }
                    }
                    else if (skeletonData.FindAnimation("Idle") != null)
                    {
                        spine.AnimationState.SetAnimation(0, "Idle", true);
                    }
                }
            }
        }

        private static void PrepareUiPageRoot(GameObject root, int sortingOrder, bool standaloneCanvas)
        {
            if (root == null)
            {
                return;
            }

            StretchRect(root.transform);
            if (standaloneCanvas)
            {
                var canvas = root.GetComponent<Canvas>();
                if (canvas == null)
                {
                    canvas = root.AddComponent<Canvas>();
                }
                canvas.enabled = true;
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.overrideSorting = true;
                canvas.sortingOrder = sortingOrder;

                if (root.GetComponent<GraphicRaycaster>() == null)
                {
                    root.AddComponent<GraphicRaycaster>();
                }

                var scaler = root.GetComponent<CanvasScaler>();
                if (scaler == null)
                {
                    scaler = root.AddComponent<CanvasScaler>();
                }
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080f, 1920f);
                scaler.matchWidthOrHeight = 1f;
            }

            var group = root.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = root.AddComponent<CanvasGroup>();
            }
            var groups = root.GetComponentsInChildren<CanvasGroup>(true);
            for (var i = 0; i < groups.Length; i++)
            {
                if (groups[i] == null)
                {
                    continue;
                }
                groups[i].alpha = 1f;
                groups[i].interactable = true;
                groups[i].blocksRaycasts = true;
            }
        }

        private static void PrepareGameUiState(GameObject root)
        {
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "Loading", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "TrafficLight", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "DifficultyRising", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "Tips", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "tip", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "guide", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "flyProp", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "propGuide", false);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "Bottom", true);
            BusGoRecoveredPrefabUtility.SetChildActive(root.transform, "Top", true);
        }

        private static void DisableGraphicRaycasts(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            var graphics = root.GetComponentsInChildren<Graphic>(true);
            for (var i = 0; i < graphics.Length; i++)
            {
                if (graphics[i] != null)
                {
                    graphics[i].raycastTarget = false;
                }
            }
        }

        private static void StretchRect(Transform transform)
        {
            var rect = transform as RectTransform;
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            rect.anchoredPosition3D = Vector3.zero;
        }

        private static Transform FindDirectChild(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                var child = root.GetChild(i);
                if (child != null && child.name == name)
                {
                    return child;
                }
            }
            return null;
        }

        private static Transform FindPath(Transform root, string path)
        {
            if (root == null || string.IsNullOrEmpty(path))
            {
                return null;
            }

            var current = root;
            var parts = path.Split('/');
            for (var i = 0; i < parts.Length; i++)
            {
                if (string.IsNullOrEmpty(parts[i]))
                {
                    continue;
                }
                if (i == 0 && current.name == parts[i])
                {
                    continue;
                }
                current = FindDirectChild(current, parts[i]);
                if (current == null)
                {
                    return null;
                }
            }
            return current;
        }

        private static void SetChildActiveExact(Transform root, string name, bool active)
        {
            var child = FindDirectChild(root, name);
            if (child != null)
            {
                child.gameObject.SetActive(active);
            }
        }

        private static Transform FindPropButtonRoot(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name))
            {
                return null;
            }

            var bottom = BusGoRecoveredPrefabUtility.FindChildByName(root, "Bottom");
            var searchRoot = bottom == null ? root : bottom;
            var direct = FindDirectChild(searchRoot, name);
            if (direct != null)
            {
                return direct;
            }
            return BusGoRecoveredPrefabUtility.FindChildByName(searchRoot, name);
        }

        private static void SetDirectChildActive(Transform root, string name, bool active)
        {
            var child = FindDirectChild(root, name);
            if (child != null)
            {
                child.gameObject.SetActive(active);
            }
        }
    }

    public enum BusGoOriginalUiAction
    {
        StartGame,
        Restart,
        Next,
        AddSlot,
        SortCar,
        SortQueue,
        Vip,
        Settings,
        ClosePopup,
        CloseRewardPopup,
        ReturnHome,
        Replay,
        ToggleMusic,
        ToggleSound,
        ToggleVibrate,
        Language,
        Privacy,
        UserRight,
        Feedback,
        Exit,
        Restore,
        Store,
        DailyBonus,
        DailyReward,
        DailyTask,
        PrizeWheel,
        Collection,
        RemoveAdPopup,
        AdPackPopup,
        CheerPackPopup,
        StarterPackPopup,
        ThreeForOnePackPopup,
        ThreeForOne,
        Purchase
    }

    public sealed class BusGoOriginalUiButton : MonoBehaviour, IPointerClickHandler
    {
        private BusGoOriginalFlowController controller;
        private BusGoOriginalUiAction action;

        public void Initialize(BusGoOriginalFlowController owner, BusGoOriginalUiAction uiAction)
        {
            controller = owner;
            action = uiAction;
        }

        public BusGoOriginalUiAction Action { get { return action; } }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (controller == null)
            {
                controller = GetComponentInParent<BusGoOriginalFlowController>();
            }
            if (controller == null)
            {
                return;
            }

            switch (action)
            {
                case BusGoOriginalUiAction.StartGame:
                    controller.StartGameFromLogin();
                    break;
                case BusGoOriginalUiAction.Restart:
                    controller.RestartLevel();
                    break;
                case BusGoOriginalUiAction.Next:
                    controller.LoadNextLevel();
                    break;
                case BusGoOriginalUiAction.AddSlot:
                    controller.AddParkingSlot();
                    break;
                case BusGoOriginalUiAction.SortCar:
                    controller.SortParkedVehiclesForQueue();
                    break;
                case BusGoOriginalUiAction.SortQueue:
                    controller.SortQueueForParkedVehicles();
                    break;
                case BusGoOriginalUiAction.Vip:
                    controller.ForceReleasePendingVehicle();
                    break;
                case BusGoOriginalUiAction.Settings:
                    controller.ShowSettings();
                    break;
                case BusGoOriginalUiAction.ClosePopup:
                    controller.ClosePopup();
                    break;
                case BusGoOriginalUiAction.CloseRewardPopup:
                    controller.CloseRecoveredRewardPopup();
                    break;
                case BusGoOriginalUiAction.ReturnHome:
                    controller.ReturnHome();
                    break;
                case BusGoOriginalUiAction.Replay:
                    controller.ShowReplay();
                    break;
                case BusGoOriginalUiAction.ToggleMusic:
                    controller.ToggleMusic();
                    break;
                case BusGoOriginalUiAction.ToggleSound:
                    controller.ToggleSound();
                    break;
                case BusGoOriginalUiAction.ToggleVibrate:
                    controller.ToggleVibrate();
                    break;
                case BusGoOriginalUiAction.Language:
                    controller.ShowLanguage();
                    break;
                case BusGoOriginalUiAction.Privacy:
                    controller.ShowPrivacy();
                    break;
                case BusGoOriginalUiAction.UserRight:
                    controller.ShowUserRight();
                    break;
                case BusGoOriginalUiAction.Feedback:
                    controller.ShowFeedback();
                    break;
                case BusGoOriginalUiAction.Exit:
                    controller.ShowExitConfirm();
                    break;
                case BusGoOriginalUiAction.Restore:
                    controller.RestorePurchases();
                    break;
                case BusGoOriginalUiAction.Store:
                    controller.ShowStore();
                    break;
                case BusGoOriginalUiAction.RemoveAdPopup:
                    controller.ShowRemoveAdPurchase();
                    break;
                case BusGoOriginalUiAction.AdPackPopup:
                    controller.ShowAdPackPurchase();
                    break;
                case BusGoOriginalUiAction.CheerPackPopup:
                    controller.ShowCheerPackPurchase();
                    break;
                case BusGoOriginalUiAction.StarterPackPopup:
                    controller.ShowStarterPackPurchase();
                    break;
                case BusGoOriginalUiAction.ThreeForOnePackPopup:
                    controller.ShowThreeForOnePackPurchase();
                    break;
                case BusGoOriginalUiAction.ThreeForOne:
                    controller.ShowThreeForOne();
                    break;
                case BusGoOriginalUiAction.Purchase:
                    break;
                case BusGoOriginalUiAction.DailyBonus:
                    controller.ShowDailyBonus();
                    break;
                case BusGoOriginalUiAction.DailyReward:
                    controller.ShowDailyReward();
                    break;
                case BusGoOriginalUiAction.DailyTask:
                    controller.ShowDailyTask();
                    break;
                case BusGoOriginalUiAction.PrizeWheel:
                    controller.ShowPrizeWheel();
                    break;
                case BusGoOriginalUiAction.Collection:
                    controller.ShowCollection();
                    break;
            }
        }
    }

    public sealed class BusGoOriginalPurchaseButton : MonoBehaviour, IPointerClickHandler
    {
        private BusGoOriginalFlowController controller;
        private BusGoRecoveredPurchaseProductType productType;
        private string hierarchyName;

        public BusGoRecoveredPurchaseProductType ProductType { get { return productType; } }

        public void Initialize(BusGoOriginalFlowController owner, BusGoRecoveredPurchaseProductType type, string recoveredHierarchyName)
        {
            controller = owner;
            productType = type;
            hierarchyName = recoveredHierarchyName;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (controller == null)
            {
                controller = GetComponentInParent<BusGoOriginalFlowController>();
            }
            if (controller == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(hierarchyName))
            {
                BusGoRecoveredPurchaseProductType resolved;
                if (BusGoRecoveredPurchaseCatalog.TryResolveProductTypeFromHierarchy(hierarchyName, out resolved))
                {
                    productType = resolved;
                }
            }
            controller.PurchaseRecoveredProduct(productType);
        }
    }

    public sealed class BusGoOriginalPropAcquireButton : MonoBehaviour, IPointerClickHandler
    {
        private BusGoOriginalFlowController controller;
        private BusGoRecoveredPropType propType;
        private BusGoRecoveredPropUseChannel channel;

        public BusGoRecoveredPropType PropType { get { return propType; } }
        public BusGoRecoveredPropUseChannel Channel { get { return channel; } }

        public void Initialize(BusGoOriginalFlowController owner, BusGoRecoveredPropType recoveredPropType, BusGoRecoveredPropUseChannel useChannel)
        {
            controller = owner;
            propType = recoveredPropType;
            channel = useChannel;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (controller == null)
            {
                controller = GetComponentInParent<BusGoOriginalFlowController>();
            }
            if (controller == null)
            {
                return;
            }

            switch (channel)
            {
                case BusGoRecoveredPropUseChannel.Coin:
                    controller.BuyRecoveredPropWithCoins(propType);
                    break;
                case BusGoRecoveredPropUseChannel.Ad:
                    controller.UseRecoveredPropFromAd(propType);
                    break;
            }
        }
    }

    public sealed class BusGoRecoveredHomeFeatureButton : MonoBehaviour, IPointerClickHandler
    {
        private BusGoOriginalFlowController controller;
        private BusGoRecoveredHomeFeatureAction action;
        private int index;

        public BusGoRecoveredHomeFeatureAction Action { get { return action; } }
        public int Index { get { return index; } }

        public void Initialize(BusGoOriginalFlowController owner, BusGoRecoveredHomeFeatureAction recoveredAction, int recoveredIndex)
        {
            controller = owner;
            action = recoveredAction;
            index = recoveredIndex;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (controller == null)
            {
                controller = GetComponentInParent<BusGoOriginalFlowController>();
            }
            if (controller != null)
            {
                controller.HandleRecoveredHomeFeatureAction(action, index);
            }
        }
    }

    public sealed class BusGoRecoveredDailyTaskTabState : MonoBehaviour
    {
        public bool Weekly;
        public float DailyFill;
        public float WeeklyFill;
    }

    public sealed class BusGoRecoveredPrizeWheelSpinState : MonoBehaviour
    {
        public bool Spinning;
        public int LastIndex = -1;
        public float LastTargetAngle;
        public Coroutine Routine;
    }

    public sealed class BusGoRecoveredRewardSettlementState : MonoBehaviour
    {
        public string Source;
        public int Count;
    }

    public sealed class BusGoRecoveredDailyTaskTabButton : MonoBehaviour, IPointerClickHandler
    {
        private Transform root;
        private bool weekly;

        public void Initialize(Transform dailyTaskRoot, bool showWeekly)
        {
            root = dailyTaskRoot;
            weekly = showWeekly;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            BusGoRecoveredUiController.ApplyDailyTaskTab(root, weekly);
        }
    }

    public sealed class BusGoOriginalParkingUnlockProxy : MonoBehaviour
    {
        private BusGoOriginalFlowController controller;
        private int slotIndex;

        public void Initialize(BusGoOriginalFlowController owner, int index)
        {
            controller = owner;
            slotIndex = index;
        }

        private void OnMouseDown()
        {
            if (controller == null)
            {
                controller = GetComponentInParent<BusGoOriginalFlowController>();
            }
            if (controller != null)
            {
                if (controller.IsRecoveredWorldInputBlocked())
                {
                    return;
                }
                controller.UnlockParkingSlot(slotIndex);
            }
        }
    }

    public sealed class BusGoRecoveredPassengerGeneratorConfig
    {
        public int RoleCount = 24;
        public int MaxMixColorCount = 8;
        public readonly List<int> SuperEasyStepWeight = new List<int>();
        public readonly List<int> EasyStepWeight = new List<int>();
        public readonly List<int> NormalStepWeight = new List<int>();
        public readonly List<int> HardStepWeight = new List<int>();
        public readonly List<int> SuperHardStepWeight = new List<int>();
        public readonly List<int> SuperEasyList = new List<int>();
        public readonly List<int> EasyList = new List<int>();
        public readonly List<int> NormalList = new List<int>();
        public readonly List<int> HardList = new List<int>();
        public readonly List<int> SuperHardList = new List<int>();

        public static BusGoRecoveredPassengerGeneratorConfig Default
        {
            get
            {
                var config = new BusGoRecoveredPassengerGeneratorConfig();
                config.SuperEasyStepWeight.AddRange(new[] { 100, 0, 0, 0 });
                config.EasyStepWeight.AddRange(new[] { 100, 100, 0, 0 });
                config.NormalStepWeight.AddRange(new[] { 100, 100, 0, 0 });
                config.HardStepWeight.AddRange(new[] { 50, 100, 0, 0 });
                config.SuperHardStepWeight.AddRange(new[] { 50, 100, 0, 0 });
                config.EasyList.Add(80);
                config.NormalList.AddRange(new[] { 80, 90 });
                config.HardList.AddRange(new[] { 60, 70, 90 });
                config.SuperHardList.AddRange(new[] { 55, 60, 65, 70, 75, 80, 85, 90 });
                return config;
            }
        }

        public static BusGoRecoveredPassengerGeneratorConfig Load(string path)
        {
            var config = Default;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return config;
            }

            foreach (var raw in File.ReadAllLines(path))
            {
                var line = raw.Trim();
                if (line.StartsWith("RoleCount:", StringComparison.Ordinal))
                {
                    config.RoleCount = Mathf.Max(1, ParseInt(line.Substring("RoleCount:".Length), config.RoleCount));
                }
                else if (line.StartsWith("MaxMixColorCount:", StringComparison.Ordinal))
                {
                    config.MaxMixColorCount = Mathf.Max(1, ParseInt(line.Substring("MaxMixColorCount:".Length), config.MaxMixColorCount));
                }
                else
                {
                    ReadList(line, "SuperEasyStepWeight:", config.SuperEasyStepWeight);
                    ReadList(line, "EasyStepWeight:", config.EasyStepWeight);
                    ReadList(line, "NormalStepWeight:", config.NormalStepWeight);
                    ReadList(line, "HardStepWeight:", config.HardStepWeight);
                    ReadList(line, "SuperHardStepWeight:", config.SuperHardStepWeight);
                    ReadList(line, "SuperEasyList:", config.SuperEasyList);
                    ReadList(line, "EasyList:", config.EasyList);
                    ReadList(line, "NormalList:", config.NormalList);
                    ReadList(line, "HardList:", config.HardList);
                    ReadList(line, "SuperHardList:", config.SuperHardList);
                }
            }

            return config;
        }

        private static void ReadList(string line, string key, List<int> target)
        {
            if (!line.StartsWith(key, StringComparison.Ordinal))
            {
                return;
            }

            target.Clear();
            var hex = line.Substring(key.Length).Trim();
            if (hex.Length == 0)
            {
                return;
            }

            for (var i = 0; i + 7 < hex.Length; i += 8)
            {
                int value;
                if (TryParseLittleEndianInt(hex.Substring(i, 8), out value))
                {
                    target.Add(value);
                }
            }
        }

        private static int ParseInt(string value, int fallback)
        {
            int parsed;
            return int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) ? parsed : fallback;
        }

        private static bool TryParseLittleEndianInt(string hex, out int value)
        {
            value = 0;
            if (hex.Length != 8)
            {
                return false;
            }

            var reordered = hex.Substring(6, 2) + hex.Substring(4, 2) + hex.Substring(2, 2) + hex.Substring(0, 2);
            return int.TryParse(reordered, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
        }
    }

    internal static class BusGoRecoveredPassengerGenerator
    {
        private sealed class VehiclePassengerGroup
        {
            public int Id;
            public int Color;
            public int Remaining;
        }

        public static List<int> BuildInitialQueue(BusGoLevelData level, Dictionary<int, BusGoVehicleData> vehicleDataById, BusGoRecoveredPassengerGeneratorConfig config)
        {
            var groups = BuildGroups(level, vehicleDataById);
            var target = level == null || level.sum <= 0 ? SumGroups(groups) : level.sum;
            var result = BuildQueueFromSortOrder(groups, target);
            if (result.Count < target)
            {
                FillFromGroupCounts(result, groups, target);
            }
            return result;
        }

        public static List<int> SelectFrontWindow(List<int> queue, int count, Dictionary<int, int> priorityDemand, List<int> activeColors, BusGoRecoveredPassengerGeneratorConfig config)
        {
            var selected = new List<int>(Mathf.Max(0, count));
            if (queue == null || queue.Count == 0 || count <= 0)
            {
                return selected;
            }

            var available = CountColors(queue);
            var target = Mathf.Min(count, queue.Count);
            while (selected.Count < target)
            {
                var color = PickDemandColor(priorityDemand, available, selected.Count == 0 ? 0 : selected[selected.Count - 1]);
                if (color <= 0)
                {
                    color = PickOrderedColor(queue, activeColors, available, selected.Count == 0 ? 0 : selected[selected.Count - 1]);
                }
                if (color <= 0)
                {
                    break;
                }

                selected.Add(color);
                available[color] = available[color] - 1;
            }

            return selected;
        }

        public static List<int> SelectInitialOrderWindow(BusGoLevelData level, Dictionary<int, BusGoVehicleData> vehicleDataById, List<int> queue, int count, List<int> activeColors, BusGoRecoveredPassengerGeneratorConfig config)
        {
            var selected = new List<int>(Mathf.Max(0, count));
            if (queue == null || queue.Count == 0 || count <= 0)
            {
                return selected;
            }

            var target = Mathf.Min(count, queue.Count);
            var available = CountColors(queue);
            var initialOrder = BuildInitialQueue(level, vehicleDataById, config);
            for (var i = 0; i < initialOrder.Count && selected.Count < target; i++)
            {
                var color = initialOrder[i];
                int colorCount;
                if (color <= 0 || !available.TryGetValue(color, out colorCount) || colorCount <= 0)
                {
                    continue;
                }

                selected.Add(color);
                available[color] = colorCount - 1;
            }

            while (selected.Count < target)
            {
                var color = PickOrderedColor(queue, activeColors, available, selected.Count == 0 ? 0 : selected[selected.Count - 1]);
                if (color <= 0)
                {
                    break;
                }
                selected.Add(color);
                available[color] = available[color] - 1;
            }

            return selected;
        }

        public static List<int> SelectVipWindow(List<int> queue, int count, int vipColor, int seats, List<int> activeColors, BusGoRecoveredPassengerGeneratorConfig config)
        {
            var selected = new List<int>(Mathf.Max(0, count));
            if (queue == null || queue.Count == 0 || count <= 0 || vipColor <= 0)
            {
                return selected;
            }

            var available = CountColors(queue);
            int vipAvailable;
            available.TryGetValue(vipColor, out vipAvailable);
            var vipCount = Mathf.Min(Mathf.Min(seats, count), vipAvailable);
            for (var i = 0; i < vipCount; i++)
            {
                selected.Add(vipColor);
                available[vipColor] = available[vipColor] - 1;
            }

            while (selected.Count < Mathf.Min(count, queue.Count))
            {
                var color = PickOrderedColor(queue, activeColors, available, selected.Count == 0 ? 0 : selected[selected.Count - 1]);
                if (color <= 0)
                {
                    break;
                }
                selected.Add(color);
                available[color] = available[color] - 1;
            }

            return selected;
        }

        public static void CommitFrontWindow(List<int> queue, List<int> selected)
        {
            if (queue == null || selected == null || selected.Count == 0)
            {
                return;
            }

            var need = CountColors(selected);
            var rest = new List<int>(queue.Count);
            for (var i = 0; i < queue.Count; i++)
            {
                var color = queue[i];
                int count;
                if (need.TryGetValue(color, out count) && count > 0)
                {
                    need[color] = count - 1;
                }
                else
                {
                    rest.Add(color);
                }
            }

            queue.Clear();
            queue.AddRange(selected);
            queue.AddRange(rest);
        }

        private static List<VehiclePassengerGroup> BuildGroups(BusGoLevelData level, Dictionary<int, BusGoVehicleData> vehicleDataById)
        {
            var groups = new List<VehiclePassengerGroup>();
            if (level == null || vehicleDataById == null)
            {
                return groups;
            }

            var used = new HashSet<int>();
            for (var i = 0; i < level.sortedVehicleIds.Count; i++)
            {
                AddGroup(level.sortedVehicleIds[i], vehicleDataById, used, groups);
            }

            var ids = new List<int>(vehicleDataById.Keys);
            ids.Sort();
            for (var i = 0; i < ids.Count; i++)
            {
                AddGroup(ids[i], vehicleDataById, used, groups);
            }

            return groups;
        }

        private static void AddGroup(int id, Dictionary<int, BusGoVehicleData> vehicleDataById, HashSet<int> used, List<VehiclePassengerGroup> groups)
        {
            if (used.Contains(id))
            {
                return;
            }

            BusGoVehicleData data;
            if (!vehicleDataById.TryGetValue(id, out data) || data == null || data.color <= 0 || data.Capacity <= 0)
            {
                return;
            }

            used.Add(id);
            groups.Add(new VehiclePassengerGroup { Id = data.id, Color = data.color, Remaining = data.Capacity });
        }

        private static List<int> BuildQueueFromSortOrder(List<VehiclePassengerGroup> sourceGroups, int target)
        {
            var result = new List<int>(Mathf.Max(0, target));
            if (sourceGroups == null)
            {
                return result;
            }

            for (var i = 0; i < sourceGroups.Count && result.Count < target; i++)
            {
                var group = sourceGroups[i];
                var count = Mathf.Max(0, group.Remaining);
                for (var j = 0; j < count && result.Count < target; j++)
                {
                    result.Add(group.Color);
                }
            }

            return result;
        }

        private static void FillFromGroupCounts(List<int> result, List<VehiclePassengerGroup> groups, int target)
        {
            for (var i = 0; i < groups.Count && result.Count < target; i++)
            {
                for (var j = 0; j < groups[i].Remaining && result.Count < target; j++)
                {
                    result.Add(groups[i].Color);
                }
            }
        }

        private static int SumGroups(List<VehiclePassengerGroup> groups)
        {
            var sum = 0;
            for (var i = 0; i < groups.Count; i++)
            {
                sum += Mathf.Max(0, groups[i].Remaining);
            }
            return sum;
        }

        private static Dictionary<int, int> CountColors(IList<int> colors)
        {
            var counts = new Dictionary<int, int>();
            if (colors == null)
            {
                return counts;
            }
            for (var i = 0; i < colors.Count; i++)
            {
                var color = colors[i];
                if (color <= 0)
                {
                    continue;
                }
                int count;
                counts[color] = counts.TryGetValue(color, out count) ? count + 1 : 1;
            }
            return counts;
        }

        private static int PickDemandColor(Dictionary<int, int> demand, Dictionary<int, int> available, int lastColor)
        {
            if (demand == null)
            {
                return 0;
            }

            var bestColor = 0;
            var bestScore = 0;
            foreach (var item in demand)
            {
                int availableCount;
                if (item.Value <= 0 || !available.TryGetValue(item.Key, out availableCount) || availableCount <= 0)
                {
                    continue;
                }
                if (item.Key == lastColor && HasAlternativeDemand(demand, available, lastColor))
                {
                    continue;
                }
                if (item.Value > bestScore)
                {
                    bestColor = item.Key;
                    bestScore = item.Value;
                }
            }

            if (bestColor > 0)
            {
                demand[bestColor] = Mathf.Max(0, bestScore - 1);
            }
            return bestColor;
        }

        private static bool HasAlternativeDemand(Dictionary<int, int> demand, Dictionary<int, int> available, int lastColor)
        {
            foreach (var item in demand)
            {
                int availableCount;
                if (item.Key != lastColor && item.Value > 0 && available.TryGetValue(item.Key, out availableCount) && availableCount > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static int PickOrderedColor(IList<int> queue, IList<int> activeColors, Dictionary<int, int> available, int lastColor)
        {
            var color = PickFromOrder(queue, available, lastColor, true);
            if (color > 0)
            {
                return color;
            }
            color = PickFromOrder(activeColors, available, lastColor, true);
            if (color > 0)
            {
                return color;
            }
            color = PickFromOrder(queue, available, lastColor, false);
            return color > 0 ? color : PickFromOrder(activeColors, available, lastColor, false);
        }

        private static int PickFromOrder(IList<int> order, Dictionary<int, int> available, int lastColor, bool avoidLast)
        {
            if (order == null)
            {
                return 0;
            }
            for (var i = 0; i < order.Count; i++)
            {
                var color = order[i];
                int count;
                if (color > 0 && (!avoidLast || color != lastColor) && available.TryGetValue(color, out count) && count > 0)
                {
                    return color;
                }
            }
            return 0;
        }
    }

    public struct BusGoRecoveredSceneAnimData
    {
        public Vector3 RoleQueueScale;
        public Vector3 RoleSeatScale;
        public Vector3 GarageBornScale;
        public float VehicleToParkingSpeed;
        public float VehicleLeaveParkingSpeed;
        public float VehicleParkingScale;
        public float ParkingVipHideTime;
        public AnimationCurve ParkingVipHideCurve;
        public float RoleMoveToCarSpeed;
        public float RoleMoveOnQueueSpeed;
        public float BoardingInterval;
        public float RoleStartInterval;
        public float RoleMoveWhenBornSpeed;
        public float RoleRotateSpeed;
        public int RoleRefreshTimes;
        public float RoleRefreshInterval;
        public float RoleRefreshAnimTime;
        public float VehicleRotateSpeed;
        public float VehicleLeaveParkingSpeedCorrection;
        public float VehicleHintSpeedV0;
        public float VehicleHintSpeedA;
        public AnimationCurve VehicleToHintCurve;
        public float VehicleToHintDelay;
        public float VehicleTimeHintBack;
        public AnimationCurve VehicleBackCurve;
        public int VehicleRefreshTimes;
        public float VehicleRefreshInterval;
        public float VehicleRefreshAnimTime;
        public int BlindVehicleRefreshTimes;
        public float BlindVehicleRefreshInterval;
        public int BlindVehicleRefreshAnimStart;
        public float BlindVehicleRefreshEndTime;
        public float CollideEffDestroyDelay;
        public float HelicopterMoveSpeed;
        public float HelicopterMoveHeight;
        public float HelicopterRotateSpeed;
        public float HelicopterRotateTime;
        public int EmojiRefreshIntervalMinMs;
        public int EmojiRefreshIntervalMaxMs;
        public float[] VehicleLengthByType;

        public static BusGoRecoveredSceneAnimData Default
        {
            get
            {
                return new BusGoRecoveredSceneAnimData
                {
                    RoleQueueScale = new Vector3(1.48f, 1.48f, 1.48f),
                    RoleSeatScale = new Vector3(1.6f, 1.6f, 1.6f),
                    GarageBornScale = new Vector3(0.6f, 0.6f, 0.6f),
                    VehicleToParkingSpeed = 31.5f,
                    VehicleLeaveParkingSpeed = 31f,
                    VehicleParkingScale = 0.9f,
                    ParkingVipHideTime = 0.45f,
                    ParkingVipHideCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f),
                    RoleMoveToCarSpeed = 8f,
                    RoleMoveOnQueueSpeed = 8f,
                    BoardingInterval = 0.05f,
                    RoleStartInterval = 0.1f,
                    RoleMoveWhenBornSpeed = 10f,
                    RoleRotateSpeed = 10f,
                    RoleRefreshTimes = 6,
                    RoleRefreshInterval = 0.1f,
                    RoleRefreshAnimTime = 1.5f,
                    VehicleRotateSpeed = 26f,
                    VehicleLeaveParkingSpeedCorrection = 0.2f,
                    VehicleHintSpeedV0 = 30f,
                    VehicleHintSpeedA = 500f,
                    VehicleToHintCurve = CreateDefaultVehicleToHintCurve(),
                    VehicleToHintDelay = 0.1f,
                    VehicleTimeHintBack = 2.5f,
                    VehicleBackCurve = CreateDefaultVehicleBackCurve(),
                    VehicleRefreshTimes = 6,
                    VehicleRefreshInterval = 0.1f,
                    VehicleRefreshAnimTime = 1.5f,
                    BlindVehicleRefreshTimes = 6,
                    BlindVehicleRefreshInterval = 0.1f,
                    BlindVehicleRefreshAnimStart = 3,
                    BlindVehicleRefreshEndTime = 0.7f,
                    CollideEffDestroyDelay = 1f,
                    HelicopterMoveSpeed = 20f,
                    HelicopterMoveHeight = 5f,
                    HelicopterRotateSpeed = 19f,
                    HelicopterRotateTime = 0.4f,
                    EmojiRefreshIntervalMinMs = 3000,
                    EmojiRefreshIntervalMaxMs = 10000,
                    VehicleLengthByType = new[] { 3.3f, 3.7488f, 5.104f }
                };
            }
        }

        public static BusGoRecoveredSceneAnimData Load(string path)
        {
            var data = Default;
            if (!File.Exists(path))
            {
                return data;
            }

            var yaml = File.ReadAllText(path);
            data.RoleQueueScale = ReadVector(yaml, "m_ScalingOfRoleInQueue:", data.RoleQueueScale);
            data.RoleSeatScale = ReadVector(yaml, "m_ScalingOfRoleInSeat:", data.RoleSeatScale);
            data.GarageBornScale = ReadVector(yaml, "m_GarageBornScale:", data.GarageBornScale);
            data.VehicleToParkingSpeed = ReadFloat(yaml, "m_VehicleToParkingSpeed:", data.VehicleToParkingSpeed);
            data.VehicleLeaveParkingSpeed = ReadFloat(yaml, "m_VehicleLeaveParkingSpeed:", data.VehicleLeaveParkingSpeed);
            data.VehicleParkingScale = ReadFloat(yaml, "m_VehicleParkingScale:", data.VehicleParkingScale);
            data.ParkingVipHideTime = ReadFloat(yaml, "m_ParkingVipHieTime:", data.ParkingVipHideTime);
            data.ParkingVipHideCurve = ReadCurve(yaml, "m_ParkingVipHideCurve:", data.ParkingVipHideCurve);
            data.RoleMoveToCarSpeed = ReadFloat(yaml, "m_RoleMoveToCarSpeed:", data.RoleMoveToCarSpeed);
            data.RoleMoveOnQueueSpeed = ReadFloat(yaml, "m_RoleMoveOnQueueSpeed:", data.RoleMoveOnQueueSpeed);
            data.BoardingInterval = ReadFloat(yaml, "m_RoleBoardingVipInterval:", data.BoardingInterval);
            data.RoleStartInterval = ReadFloat(yaml, "m_RoleStartInterval:", data.RoleStartInterval);
            data.RoleMoveWhenBornSpeed = ReadFloat(yaml, "m_RoleMoveWhenBornSpeed:", data.RoleMoveWhenBornSpeed);
            data.RoleRotateSpeed = ReadFloat(yaml, "m_RoleRotateSpeed:", data.RoleRotateSpeed);
            data.RoleRefreshTimes = ReadInt(yaml, "m_RoleRefreshTimes:", data.RoleRefreshTimes);
            data.RoleRefreshInterval = ReadFloat(yaml, "m_RoleRefreshInterval:", data.RoleRefreshInterval);
            data.RoleRefreshAnimTime = ReadFloat(yaml, "m_RoleRefreshAnimTime:", data.RoleRefreshAnimTime);
            data.VehicleRotateSpeed = ReadFloat(yaml, "m_VehicleRotateSpeed:", data.VehicleRotateSpeed);
            data.VehicleLeaveParkingSpeedCorrection = ReadFloat(yaml, "m_VehicleLeaveParkingSpeedCorrection:", data.VehicleLeaveParkingSpeedCorrection);
            data.VehicleHintSpeedV0 = ReadFloat(yaml, "m_VehicleHintSpeedV0:", data.VehicleHintSpeedV0);
            data.VehicleHintSpeedA = ReadFloat(yaml, "m_VehicleHintSpeedA:", data.VehicleHintSpeedA);
            data.VehicleToHintCurve = ReadCurve(yaml, "m_VehicleToHintCurve:", data.VehicleToHintCurve);
            data.VehicleToHintDelay = ReadFloat(yaml, "m_VehicleToHintDelay:", data.VehicleToHintDelay);
            data.VehicleTimeHintBack = ReadFloat(yaml, "m_VehicleTimeHintBack:", data.VehicleTimeHintBack);
            data.VehicleBackCurve = ReadCurve(yaml, "m_VehicleBackCurve:", data.VehicleBackCurve);
            data.VehicleRefreshTimes = ReadInt(yaml, "m_VehicleRefreshTimes:", data.VehicleRefreshTimes);
            data.VehicleRefreshInterval = ReadFloat(yaml, "m_VehicleRefreshInterval:", data.VehicleRefreshInterval);
            data.VehicleRefreshAnimTime = ReadFloat(yaml, "m_VehicleRefreshAnimTime:", data.VehicleRefreshAnimTime);
            data.BlindVehicleRefreshTimes = ReadInt(yaml, "m_BlindVehicleRefreshTimes:", data.BlindVehicleRefreshTimes);
            data.BlindVehicleRefreshInterval = ReadFloat(yaml, "m_BlindVehicleRefreshInterval:", data.BlindVehicleRefreshInterval);
            data.BlindVehicleRefreshAnimStart = ReadInt(yaml, "m_BlindVehicleRefreshAnimStart:", data.BlindVehicleRefreshAnimStart);
            data.BlindVehicleRefreshEndTime = ReadFloat(yaml, "m_BlindVehicleRefreshEndTime:", data.BlindVehicleRefreshEndTime);
            data.CollideEffDestroyDelay = ReadFloat(yaml, "m_CollideEffDestroyDelay:", data.CollideEffDestroyDelay);
            data.HelicopterMoveSpeed = ReadFloat(yaml, "m_HelicopterMoveSpeed:", data.HelicopterMoveSpeed);
            data.HelicopterMoveHeight = ReadFloat(yaml, "m_HelicopterMoveHeight:", data.HelicopterMoveHeight);
            data.HelicopterRotateSpeed = ReadFloat(yaml, "m_HelicopterRotateSpeed:", data.HelicopterRotateSpeed);
            data.HelicopterRotateTime = ReadFloat(yaml, "m_HelicopterRotateTime:", data.HelicopterRotateTime);
            data.EmojiRefreshIntervalMinMs = ReadInt(yaml, "m_EmojiRefreshIntervalMin:", data.EmojiRefreshIntervalMinMs);
            data.EmojiRefreshIntervalMaxMs = ReadInt(yaml, "m_EmojiRefreshIntervalMax:", data.EmojiRefreshIntervalMaxMs);
            data.VehicleLengthByType = ReadFloatArray(yaml, "m_VehicleLengthArr:", data.VehicleLengthByType);
            return data;
        }

        private static readonly Regex VectorRegex = new Regex(@"\{x:\s*(?<x>[-+0-9.eE]+),\s*y:\s*(?<y>[-+0-9.eE]+),\s*z:\s*(?<z>[-+0-9.eE]+)\}", RegexOptions.Compiled);
        private static readonly Regex CurveKeyRegex = new Regex(@"-\s+serializedVersion:\s*3\s*\n\s*time:\s*(?<time>[-+0-9.eE]+)\s*\n\s*value:\s*(?<value>[-+0-9.eE]+)\s*\n\s*inSlope:\s*(?<inSlope>[-+0-9.eE]+)\s*\n\s*outSlope:\s*(?<outSlope>[-+0-9.eE]+)\s*\n\s*weightedMode:\s*(?<weightedMode>\d+)\s*\n\s*inWeight:\s*(?<inWeight>[-+0-9.eE]+)\s*\n\s*outWeight:\s*(?<outWeight>[-+0-9.eE]+)", RegexOptions.Compiled);

        private static AnimationCurve CreateDefaultVehicleToHintCurve()
        {
            return CreateCurve(
                CreateKeyframe(0f, 0f, 0.036915507f, 0.036915507f, WeightedMode.Out, 0.33333334f, 0.19166666f),
                CreateKeyframe(1f, 1f, 1f, 1f, WeightedMode.None, 0.33333334f, 0f));
        }

        private static AnimationCurve CreateDefaultVehicleBackCurve()
        {
            return CreateCurve(
                CreateKeyframe(0f, 0f, 1f, 1f, WeightedMode.None, 0f, 0.33333334f),
                CreateKeyframe(1f, 1f, 0.036518652f, 0.036518652f, WeightedMode.None, 0.12916666f, 0f));
        }

        private static AnimationCurve CreateCurve(params Keyframe[] keys)
        {
            var curve = new AnimationCurve(keys);
            curve.preWrapMode = WrapMode.ClampForever;
            curve.postWrapMode = WrapMode.ClampForever;
            return curve;
        }

        private static Keyframe CreateKeyframe(float time, float value, float inSlope, float outSlope, WeightedMode weightedMode, float inWeight, float outWeight)
        {
            var keyframe = new Keyframe(time, value, inSlope, outSlope, inWeight, outWeight);
            keyframe.weightedMode = weightedMode;
            return keyframe;
        }

        private static Vector3 ReadVector(string yaml, string key, Vector3 fallback)
        {
            var index = yaml.IndexOf(key, StringComparison.Ordinal);
            if (index < 0)
            {
                return fallback;
            }
            var end = yaml.IndexOf('\n', index);
            var line = end < 0 ? yaml.Substring(index) : yaml.Substring(index, end - index);
            var match = VectorRegex.Match(line);
            if (!match.Success)
            {
                return fallback;
            }
            return new Vector3(Parse(match.Groups["x"].Value, fallback.x), Parse(match.Groups["y"].Value, fallback.y), Parse(match.Groups["z"].Value, fallback.z));
        }

        private static float ReadFloat(string yaml, string key, float fallback)
        {
            var index = yaml.IndexOf(key, StringComparison.Ordinal);
            if (index < 0)
            {
                return fallback;
            }
            index += key.Length;
            var end = yaml.IndexOf('\n', index);
            var text = (end < 0 ? yaml.Substring(index) : yaml.Substring(index, end - index)).Trim();
            return Parse(text, fallback);
        }

        private static int ReadInt(string yaml, string key, int fallback)
        {
            var index = yaml.IndexOf(key, StringComparison.Ordinal);
            if (index < 0)
            {
                return fallback;
            }
            index += key.Length;
            var end = yaml.IndexOf('\n', index);
            var text = (end < 0 ? yaml.Substring(index) : yaml.Substring(index, end - index)).Trim();
            int result;
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : fallback;
        }

        private static AnimationCurve ReadCurve(string yaml, string key, AnimationCurve fallback)
        {
            var index = yaml.IndexOf(key, StringComparison.Ordinal);
            if (index < 0)
            {
                return fallback;
            }

            var next = yaml.IndexOf("\n  m_", index + key.Length, StringComparison.Ordinal);
            var block = next < 0 ? yaml.Substring(index + key.Length) : yaml.Substring(index + key.Length, next - index - key.Length);
            var matches = CurveKeyRegex.Matches(block.Replace("\r\n", "\n"));
            if (matches.Count == 0)
            {
                return fallback;
            }

            var keys = new Keyframe[matches.Count];
            for (var i = 0; i < matches.Count; i++)
            {
                var match = matches[i];
                keys[i] = CreateKeyframe(
                    Parse(match.Groups["time"].Value, 0f),
                    Parse(match.Groups["value"].Value, 0f),
                    Parse(match.Groups["inSlope"].Value, 0f),
                    Parse(match.Groups["outSlope"].Value, 0f),
                    (WeightedMode)ReadInt(match.Groups["weightedMode"].Value, 0),
                    Parse(match.Groups["inWeight"].Value, 0f),
                    Parse(match.Groups["outWeight"].Value, 0f));
            }

            return CreateCurve(keys);
        }

        private static int ReadInt(string value, int fallback)
        {
            int result;
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : fallback;
        }

        private static float[] ReadFloatArray(string yaml, string key, float[] fallback)
        {
            var index = yaml.IndexOf(key, StringComparison.Ordinal);
            if (index < 0)
            {
                return fallback;
            }

            var values = new List<float>();
            var lines = yaml.Substring(index + key.Length).Replace("\r\n", "\n").Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                if (!line.StartsWith("  - ", StringComparison.Ordinal))
                {
                    if (values.Count > 0)
                    {
                        break;
                    }
                    continue;
                }

                values.Add(Parse(line.Substring(4).Trim(), 0f));
            }

            return values.Count == 0 ? fallback : values.ToArray();
        }

        private static float Parse(string value, float fallback)
        {
            float result;
            return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) ? result : fallback;
        }
    }

    public sealed class BusGoRecoveredColorPalette
    {
        private readonly List<BusGoRecoveredMaterialConfig> vehicleColors = new List<BusGoRecoveredMaterialConfig>();
        private readonly List<BusGoRecoveredMaterialConfig> roleColors = new List<BusGoRecoveredMaterialConfig>();

        public static BusGoRecoveredColorPalette Load(string path)
        {
            var palette = new BusGoRecoveredColorPalette();
            if (File.Exists(path))
            {
                var yaml = File.ReadAllText(path).Replace("\r\n", "\n");
                ReadSection(yaml, "m_VehicleMatConfigList:", "m_RoleMatConfigList:", palette.vehicleColors);
                ReadSection(yaml, "m_RoleMatConfigList:", null, palette.roleColors);
            }

            if (palette.vehicleColors.Count == 0)
            {
                palette.AddFallback();
            }
            if (palette.roleColors.Count == 0)
            {
                palette.roleColors.AddRange(palette.vehicleColors);
            }
            return palette;
        }

        public BusGoRecoveredMaterialConfig GetVehicleColor(int color)
        {
            return Get(vehicleColors, color);
        }

        public BusGoRecoveredMaterialConfig GetBlindVehicleColor()
        {
            return Get(vehicleColors, vehicleColors.Count);
        }

        public int VehicleColorCount
        {
            get { return vehicleColors.Count; }
        }

        public BusGoRecoveredMaterialConfig GetRoleColor(int color)
        {
            return Get(roleColors, color);
        }

        public int RoleColorCount
        {
            get { return roleColors.Count; }
        }

        private static BusGoRecoveredMaterialConfig Get(List<BusGoRecoveredMaterialConfig> colors, int color)
        {
            if (colors.Count == 0)
            {
                return BusGoRecoveredMaterialConfig.White;
            }
            var index = color - 1;
            if (index < 0)
            {
                index = 0;
            }
            if (index >= colors.Count)
            {
                index = colors.Count - 1;
            }
            return colors[index];
        }

        private static void ReadSection(string yaml, string startKey, string endKey, List<BusGoRecoveredMaterialConfig> target)
        {
            var start = yaml.IndexOf(startKey, StringComparison.Ordinal);
            if (start < 0)
            {
                return;
            }
            var end = string.IsNullOrEmpty(endKey) ? -1 : yaml.IndexOf(endKey, start + startKey.Length, StringComparison.Ordinal);
            var section = end < 0 ? yaml.Substring(start) : yaml.Substring(start, end - start);
            BusGoRecoveredMaterialConfig current = null;
            var lines = section.Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (line.StartsWith("- m_MainColor:", StringComparison.Ordinal))
                {
                    if (current != null)
                    {
                        target.Add(current);
                    }
                    current = new BusGoRecoveredMaterialConfig();
                    current.MainColor = ReadColor(line, Color.white);
                }
                else if (current != null && line.StartsWith("m_HsvOffset:", StringComparison.Ordinal))
                {
                    current.HsvOffset = ReadVector4(line, Vector4.zero);
                }
                else if (current != null && line.StartsWith("m_EmissionColor:", StringComparison.Ordinal))
                {
                    current.EmissionColor = ReadColor(line, Color.black);
                }
                else if (current != null && line.StartsWith("m_EmissionStrength:", StringComparison.Ordinal))
                {
                    current.EmissionStrength = ReadFloatAfterColon(line, 0f);
                }
            }
            if (current != null)
            {
                target.Add(current);
            }
        }

        private void AddFallback()
        {
            var colors = new[]
            {
                new Color(1f, 0.55f, 0f),
                new Color(1f, 0.83f, 0f),
                new Color(0.68f, 0.95f, 0.12f),
                new Color(0f, 0.65f, 0.14f),
                new Color(1f, 0.32f, 0.79f),
                new Color(1f, 0.14f, 0.14f),
                new Color(0.11f, 0.81f, 0.93f),
                new Color(0.11f, 0.42f, 0.93f)
            };
            for (var i = 0; i < colors.Length; i++)
            {
                var config = new BusGoRecoveredMaterialConfig();
                config.MainColor = colors[i];
                vehicleColors.Add(config);
            }
        }

        private static readonly Regex ColorRegex = new Regex(@"\{r:\s*(?<r>[-+0-9.eE]+),\s*g:\s*(?<g>[-+0-9.eE]+),\s*b:\s*(?<b>[-+0-9.eE]+),\s*a:\s*(?<a>[-+0-9.eE]+)\}", RegexOptions.Compiled);
        private static readonly Regex Vector4Regex = new Regex(@"\{x:\s*(?<x>[-+0-9.eE]+),\s*y:\s*(?<y>[-+0-9.eE]+),\s*z:\s*(?<z>[-+0-9.eE]+),\s*w:\s*(?<w>[-+0-9.eE]+)\}", RegexOptions.Compiled);

        private static Color ReadColor(string line, Color fallback)
        {
            var match = ColorRegex.Match(line);
            if (!match.Success)
            {
                return fallback;
            }
            var color = new Color(Parse(match.Groups["r"].Value, fallback.r), Parse(match.Groups["g"].Value, fallback.g), Parse(match.Groups["b"].Value, fallback.b), 1f);
            return color;
        }

        private static Vector4 ReadVector4(string line, Vector4 fallback)
        {
            var match = Vector4Regex.Match(line);
            if (!match.Success)
            {
                return fallback;
            }
            return new Vector4(Parse(match.Groups["x"].Value, fallback.x), Parse(match.Groups["y"].Value, fallback.y), Parse(match.Groups["z"].Value, fallback.z), Parse(match.Groups["w"].Value, fallback.w));
        }

        private static float ReadFloatAfterColon(string line, float fallback)
        {
            var index = line.IndexOf(':');
            return index < 0 ? fallback : Parse(line.Substring(index + 1).Trim(), fallback);
        }

        private static float Parse(string value, float fallback)
        {
            float result;
            return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) ? result : fallback;
        }
    }

    public sealed class BusGoRecoveredMaterialConfig
    {
        public Color MainColor = Color.white;
        public Vector4 HsvOffset = Vector4.zero;
        public Color EmissionColor = Color.black;
        public float EmissionStrength;
        public Color SpecularColor = new Color(0.62352943f, 0.62352943f, 0.62352943f, 1f);
        public float Glossiness = 0.08f;
        public Color AmbientColor = new Color(0.2f, 0.2f, 0.2f, 1f);

        public static BusGoRecoveredMaterialConfig White
        {
            get { return new BusGoRecoveredMaterialConfig(); }
        }
    }

    public static class BusGoRecoveredMaterialApplier
    {
        public static void ApplyVehicle(GameObject root, BusGoRecoveredMaterialConfig config)
        {
            Apply(root, config, true);
        }

        public static void ApplyRole(GameObject root, BusGoRecoveredMaterialConfig config)
        {
            Apply(root, config, false);
        }

        public static void ApplyRenderers(List<Renderer> renderers, BusGoRecoveredMaterialConfig config)
        {
            if (renderers == null || config == null)
            {
                return;
            }

            var block = new MaterialPropertyBlock();
            for (var i = 0; i < renderers.Count; i++)
            {
                ApplyRenderer(renderers[i], config, block);
            }
        }

        private static void Apply(GameObject root, BusGoRecoveredMaterialConfig config, bool vehicle)
        {
            if (root == null || config == null)
            {
                return;
            }

            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var block = new MaterialPropertyBlock();
            for (var i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                if (renderer == null || !ShouldTint(renderer.transform, vehicle))
                {
                    continue;
                }

                ApplyRenderer(renderer, config, block);
            }
        }

        private static void ApplyRenderer(Renderer renderer, BusGoRecoveredMaterialConfig config, MaterialPropertyBlock block)
        {
            if (renderer == null || config == null || block == null)
            {
                return;
            }

            block.Clear();
            renderer.GetPropertyBlock(block);
            var mainColor = config.MainColor;
            if (mainColor.a <= 0.01f)
            {
                mainColor.a = 1f;
            }
            block.SetColor("_ObjectColor", mainColor);
            block.SetColor("_Color", mainColor);
            block.SetColor("_BaseColor", mainColor);
            block.SetVector("_HSVShift", config.HsvOffset);
            block.SetColor("_EmissionColor", config.EmissionColor);
            block.SetFloat("_EmissionStrength", config.EmissionStrength);
            renderer.SetPropertyBlock(block);
        }

        private static bool ShouldTint(Transform transform, bool vehicle)
        {
            var path = HierarchyPath(transform).ToLowerInvariant();
            if (path.Contains("shadow") || path.Contains("emoji") || path.Contains("exhaust") || path.Contains("collide") || path.Contains("blindrefresh") || path.Contains("wenhao") || path.Contains("jiantou"))
            {
                return false;
            }
            if (!vehicle)
            {
                return string.Equals(transform.name, "man", StringComparison.OrdinalIgnoreCase);
            }
            var name = transform.name.ToLowerInvariant();
            return name == "car_body"
                || name == "car_top"
                || name == "car_glass"
                || name == "midibus_body"
                || name == "midibus_top"
                || name == "minibus_body"
                || name == "minibus_top"
                || name == "bus_body"
                || name == "bus_top";
        }

        private static string HierarchyPath(Transform transform)
        {
            var path = transform == null ? string.Empty : transform.name;
            var current = transform == null ? null : transform.parent;
            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return path;
        }
    }

    public static class BusGoRecoveredPrefabUtility
    {
        public static GameObject Instantiate(GameObject prefab, Transform parent)
        {
            if (prefab == null)
            {
                return null;
            }

            GameObject instance = null;
#if UNITY_EDITOR
            var path = AssetDatabase.GetAssetPath(prefab);
            if (!string.IsNullOrEmpty(path))
            {
                var loaded = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    RemoveMissingScriptsRecursive(loaded);
                    instance = UnityEngine.Object.Instantiate(loaded, parent);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(loaded);
                }
            }
#endif
            if (instance == null)
            {
                instance = UnityEngine.Object.Instantiate(prefab, parent);
            }
            instance.name = prefab.name;
            RemoveNestedEventSystems(instance);
            return instance;
        }

        public static Transform FindChildByName(Transform root, string name)
        {
            if (root == null)
            {
                return null;
            }
            if (root.name == name)
            {
                return root;
            }
            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindChildByName(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        public static void SetChildActive(Transform root, string name, bool active)
        {
            var child = FindChildByName(root, name);
            if (child != null)
            {
                child.gameObject.SetActive(active);
            }
        }

        public static void PlayAnimations(GameObject root)
        {
            if (root == null)
            {
                return;
            }
            var animations = root.GetComponentsInChildren<Animation>(true);
            for (var i = 0; i < animations.Length; i++)
            {
                var animation = animations[i];
                if (animation == null)
                {
                    continue;
                }

                if (animation.clip != null)
                {
                    var state = animation[animation.clip.name];
                    if (state != null)
                    {
                        state.time = 0f;
                    }
                    animation.Play(animation.clip.name);
                    continue;
                }

                AnimationState firstState = null;
                foreach (AnimationState state in animation)
                {
                    if (state != null && state.clip != null)
                    {
                        firstState = state;
                        break;
                    }
                }

                if (firstState != null)
                {
                    animation.clip = firstState.clip;
                    firstState.time = 0f;
                    animation.Play(firstState.name);
                }
            }
            var animators = root.GetComponentsInChildren<Animator>(true);
            for (var i = 0; i < animators.Length; i++)
            {
                if (animators[i] != null)
                {
                    animators[i].enabled = true;
                    animators[i].Rebind();
                    if (animators[i].gameObject.activeInHierarchy)
                    {
                        animators[i].Update(0f);
                    }
                }
            }
            PlaySpineAnimations(root);
        }

        public static float ActivateAndPlayEffect(GameObject root, float fallbackLifetime)
        {
            if (root == null)
            {
                return fallbackLifetime;
            }

            var transforms = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i] != null)
                {
                    transforms[i].gameObject.SetActive(true);
                }
            }

            var lifetime = Mathf.Max(0.05f, fallbackLifetime);
            var particles = root.GetComponentsInChildren<ParticleSystem>(true);
            for (var i = 0; i < particles.Length; i++)
            {
                var particle = particles[i];
                if (particle == null)
                {
                    continue;
                }

                particle.Clear(true);
                particle.Play(true);
                var main = particle.main;
                lifetime = Mathf.Max(lifetime, main.duration + main.startLifetime.constantMax + main.startDelay.constantMax);
            }

            PlayAnimations(root);
            return lifetime;
        }

        private static void PlaySpineAnimations(GameObject root)
        {
            var skeletons = root.GetComponentsInChildren<SkeletonAnimation>(true);
            for (var i = 0; i < skeletons.Length; i++)
            {
                var skeleton = skeletons[i];
                if (skeleton == null)
                {
                    continue;
                }

                var animationName = skeleton.AnimationName;
                if (string.IsNullOrWhiteSpace(animationName))
                {
                    animationName = "Expression";
                }

                skeleton.enabled = true;
                skeleton.AnimationName = animationName;
                try
                {
                    RepairSpineRendererMaterial(root, skeleton);
                    skeleton.Initialize(true);
                    RepairSpineRendererMaterial(root, skeleton);
                    if (skeleton.AnimationState != null)
                    {
                        skeleton.AnimationState.SetAnimation(0, animationName, false);
                    }
                }
                catch
                {
                    // Some extracted Spine assets are incomplete; keep the recovered gameplay loop alive.
                }
            }
        }

        private static void RepairSpineRendererMaterial(GameObject root, SkeletonAnimation skeleton)
        {
            if (skeleton == null)
            {
                return;
            }

            var renderer = skeleton.GetComponent<Renderer>();
            if (renderer == null || !NeedsRendererMaterialRepair(renderer))
            {
                return;
            }

            var material = ResolveSpineMaterial(root, skeleton);
            if (material != null)
            {
                renderer.sharedMaterials = new[] { material };
            }
        }

        private static bool NeedsRendererMaterialRepair(Renderer renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            var materials = renderer.sharedMaterials;
            if (materials == null || materials.Length == 0)
            {
                return true;
            }

            for (var i = 0; i < materials.Length; i++)
            {
                var material = materials[i];
                if (material == null || material.shader == null || string.Equals(material.shader.name, "Hidden/InternalErrorShader", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static Material ResolveSpineMaterial(GameObject root, SkeletonAnimation skeleton)
        {
            var material = ResolveSpineMaterialFromSkeleton(skeleton);
            if (material != null)
            {
                return material;
            }

#if UNITY_EDITOR
            var emojiName = root == null ? null : root.name;
            if (!string.IsNullOrEmpty(emojiName))
            {
                emojiName = emojiName.Replace("RecoveredEmoji_", string.Empty).Replace("(Clone)", string.Empty).Trim();
                if (!string.IsNullOrEmpty(emojiName))
                {
                    material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/" + emojiName + "_Material.mat");
                    if (material != null)
                    {
                        return material;
                    }
                }
            }
#endif

            return null;
        }

        private static Material ResolveSpineMaterialFromSkeleton(SkeletonAnimation skeleton)
        {
            if (skeleton == null)
            {
                return null;
            }

            var dataAsset = GetMemberValue(skeleton, "skeletonDataAsset") ?? GetMemberValue(skeleton, "SkeletonDataAsset");
            var material = ResolveMaterialFromObject(dataAsset);
            if (material != null)
            {
                return material;
            }

            var atlasAssets = GetMemberValue(dataAsset, "atlasAssets") ?? GetMemberValue(dataAsset, "AtlasAssets");
            return ResolveMaterialFromObject(atlasAssets);
        }

        private static Material ResolveMaterialFromObject(object source)
        {
            if (source == null)
            {
                return null;
            }

            var direct = source as Material;
            if (direct != null)
            {
                return direct;
            }

            var directEnumerable = source as IEnumerable;
            if (directEnumerable != null && !(source is string))
            {
                foreach (var item in directEnumerable)
                {
                    var material = ResolveMaterialFromObject(item);
                    if (material != null)
                    {
                        return material;
                    }
                }
            }

            var primary = GetMemberValue(source, "PrimaryMaterial") ?? GetMemberValue(source, "primaryMaterial");
            direct = primary as Material;
            if (direct != null)
            {
                return direct;
            }

            var materials = GetMemberValue(source, "Materials") ?? GetMemberValue(source, "materials");
            var materialEnumerable = materials as IEnumerable;
            if (materialEnumerable != null && !(materials is string))
            {
                foreach (var item in materialEnumerable)
                {
                    direct = item as Material;
                    if (direct != null)
                    {
                        return direct;
                    }
                }
            }

            return null;
        }

        private static object GetMemberValue(object source, string memberName)
        {
            if (source == null || string.IsNullOrEmpty(memberName))
            {
                return null;
            }

            var type = source.GetType();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var property = type.GetProperty(memberName, flags);
            if (property != null && property.GetIndexParameters().Length == 0)
            {
                return property.GetValue(source, null);
            }

            var field = type.GetField(memberName, flags);
            return field == null ? null : field.GetValue(source);
        }

        public static void PlayAnimationByName(GameObject root, string clipName)
        {
            if (root == null || string.IsNullOrEmpty(clipName))
            {
                return;
            }
            var animations = root.GetComponentsInChildren<Animation>(true);
            for (var i = 0; i < animations.Length; i++)
            {
                if (animations[i] != null && animations[i].GetClip(clipName) != null)
                {
                    animations[i].Play(clipName);
                    return;
                }
            }
        }

        public static void DestroyRuntimeObject(UnityEngine.Object obj)
        {
            if (obj == null)
            {
                return;
            }
            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(obj);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }

        public static void DestroyRuntimeComponent(Component component)
        {
            DestroyRuntimeObject(component);
        }

        private static void RemoveNestedEventSystems(GameObject root)
        {
            var systems = root.GetComponentsInChildren<EventSystem>(true);
            for (var i = systems.Length - 1; i >= 0; i--)
            {
                var system = systems[i];
                if (system == null)
                {
                    continue;
                }
                var modules = system.GetComponents<BaseInputModule>();
                for (var j = modules.Length - 1; j >= 0; j--)
                {
                    DestroyRuntimeComponent(modules[j]);
                }
                DestroyRuntimeComponent(system);
            }
        }

#if UNITY_EDITOR
        private static void RemoveMissingScriptsRecursive(GameObject root)
        {
            if (root == null)
            {
                return;
            }
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);
            for (var i = 0; i < root.transform.childCount; i++)
            {
                RemoveMissingScriptsRecursive(root.transform.GetChild(i).gameObject);
            }
        }
#endif
    }
#pragma warning restore 0649
}
