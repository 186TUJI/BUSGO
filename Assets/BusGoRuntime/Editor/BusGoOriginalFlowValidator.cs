using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Spine.Unity;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BusGo.Runtime.Editor
{
    public static class BusGoOriginalFlowValidator
    {
        private const string MainScenePath = "Assets/Scenes/Main.unity";

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Validate Original Flow Main")]
#endif
        public static void ValidateOriginalFlowMain()
        {
            EditorSceneManager.OpenScene(MainScenePath);

            var bootstrap = UnityEngine.Object.FindObjectOfType<BusGoMainSceneBootstrap>();
            if (bootstrap == null)
            {
                throw new MissingComponentException("BusGoMainSceneBootstrap was not found in Main.unity.");
            }

            bootstrap.Boot();

            var controller = UnityEngine.Object.FindObjectOfType<BusGoOriginalFlowController>();
            if (controller == null)
            {
                throw new MissingComponentException("BusGoOriginalFlowController was not created by Main bootstrap.");
            }

            var sceneAnchor = FindSceneObject("SceneAnchor_OriginalFlow");
            Require(sceneAnchor != null, "SceneAnchor_OriginalFlow was not instantiated.");

            var login = FindSceneObject("UILogin_OriginalFlow");
            var game = FindSceneObject("UIGame_OriginalFlow");
            Require(login != null, "UILogin_OriginalFlow was not instantiated.");
            Require(game != null, "UIGame_OriginalFlow was not instantiated.");
            Require(login.activeInHierarchy, "UILogin_OriginalFlow should be active before pressing play.");
            Require(!game.activeInHierarchy, "UIGame_OriginalFlow should be hidden before pressing play.");
            RequireVisibleUi(login, "UILogin", false);
            RequireHomeMenuInputBlocker(login, controller);
            RequireHomePlayButton(login, controller.LevelNumber, ReadLevelHardType(controller.LevelNumber));
            RequireClockPointerRecovered(login.transform, "UILogin");
            RequireScreenSpaceCameraAssignments(FindSceneObject("UIRoot_OriginalFlow"));
            var homeBg = FindSceneObject("UIHomeBg_OriginalFlow");
            RequireHomeBackground(homeBg, true);
            RequireBoundButton(login, "playBtn");
            RequireBoundButton(login, "settingBtn");
            RequireBoundButton(login, "DailyBonusBtn");
            RequireBoundButton(login, "DailyRewardBtn");
            RequireBoundButton(login, "DailyTaskBtn");
            RequireBoundButton(login, "PrizeWheelBtn");
            RequireBoundButton(login, "AdRemoveBtn");
            RequireBoundButton(login, "AdPackBtn");
            RequireBoundButton(login, "SaleBtn");
            RequireBoundButton(login, "CheerPackBtn");
            RequireBoundButton(login, "Collection");

            controller.StartGameFromLogin();
            RequireHomeBackground(homeBg, false);
            Require(!controller.IsRecoveredWorldInputBlocked(), "World input should be unblocked after leaving the home menu.");
            controller.LoadLevel(1);

            Require(game.activeInHierarchy, "UIGame_OriginalFlow is not active after StartGameFromLogin.");

            var vehicleRoot = sceneAnchor.transform.Find("Vehicle/Root");
            var roleRoot = sceneAnchor.transform.Find("Role/Root");
            var parkingAnchor = sceneAnchor.transform.Find("Parking/Anchor");
            Require(vehicleRoot != null, "SceneAnchor Vehicle/Root is missing.");
            Require(roleRoot != null, "SceneAnchor Role/Root is missing.");
            Require(parkingAnchor != null, "SceneAnchor Parking/Anchor is missing.");

            var vehicles = vehicleRoot.GetComponentsInChildren<BusGoRecoveredVehicleEntity>(true);
            Require(vehicles.Length >= 4, "Level 1 should instantiate at least four recovered vehicle entities.");
            RequireVehicleBindings(vehicles, "Level 1");

            var roles = roleRoot.GetComponentsInChildren<BusGoRecoveredRoleEntity>(true);
            Require(roles.Length > 0, "Recovered RoleManager did not instantiate visible queue roles.");

            var tmpTexts = RequireVisibleUi(game, "UIGame", true);
            Require(tmpTexts.Any(t => t != null && t.text.IndexOf("LEVEL", StringComparison.OrdinalIgnoreCase) >= 0), "UIGame level text was not refreshed.");

            RequireBoundButton(game, "settingBtn");
            RequireBoundButton(game, "replayBtn");
            RequireBoundButton(game, "changeCarBtn");
            RequireBoundButton(game, "sortPassengerBtn");
            RequireBoundButton(game, "helicopter");
            RequireButtonAction(game, "changeCarBtn", BusGoOriginalUiAction.SortCar);
            RequireButtonAction(game, "sortPassengerBtn", BusGoOriginalUiAction.SortQueue);
            RequireButtonAction(game, "helicopter", BusGoOriginalUiAction.Vip);
            RequirePropCounter(game, "changeCarBtn", controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar));
            RequirePropCounter(game, "sortPassengerBtn", controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortPassenger));
            RequirePropCounter(game, "helicopter", controller.GetRecoveredPropStock(BusGoRecoveredPropType.Vip));
            RequireOriginalFlowUiPopups(controller);

            var vehicleRenderers = vehicles.SelectMany(v => v.GetComponentsInChildren<Renderer>(true)).Where(IsRecoveredVehicleBodyRenderer).ToArray();
            Require(vehicleRenderers.Length > 0, "Recovered vehicles have no renderers.");
            Require(vehicleRenderers.Any(HasMaterial), "Recovered vehicles have no assigned renderer materials.");
            RequireRendererShaders(vehicleRenderers, "Level 1 vehicles");
            var tintedRenderers = vehicleRenderers.Count(HasObjectColorPropertyBlock);
            Require(tintedRenderers > 0, "Recovered vehicle renderers did not receive VehicleMatData color property blocks.");

            var activeEventSystems = UnityEngine.Object.FindObjectsOfType<EventSystem>(true).Count(e => e != null && e.gameObject.activeInHierarchy);
            var activeAudioListeners = UnityEngine.Object.FindObjectsOfType<AudioListener>(true).Count(a => a != null && a.enabled && a.gameObject.activeInHierarchy);
            Require(activeEventSystems == 1, "Expected exactly one active EventSystem, found " + activeEventSystems + ".");
            Require(activeAudioListeners == 1, "Expected exactly one active AudioListener, found " + activeAudioListeners + ".");

            Debug.Log("Validated OriginalFlow Main. Vehicles=" + vehicles.Length + ", Roles=" + roles.Length + ", TMPTexts=" + tmpTexts.Length + ", Renderers=" + vehicleRenderers.Length + ", TintedRenderers=" + tintedRenderers + ".");
        }

        private static void RequireHomeBackground(GameObject homeBg, bool expectedVisible)
        {
            Require(homeBg != null, "UIHomeBg_OriginalFlow was not instantiated from the recovered home background prefab.");
            Require(homeBg.activeInHierarchy == expectedVisible,
                "UIHomeBg_OriginalFlow visibility mismatch. ExpectedVisible=" + expectedVisible + ", Actual=" + homeBg.activeInHierarchy + ".");

            var parentCanvas = homeBg.GetComponentInParent<Canvas>(true);
            Require(parentCanvas != null && parentCanvas.sortingOrder == 0,
                "UIHomeBg_OriginalFlow should stay on the original UIRoot/Bg sorting order 0 so the home car renders between the scene and login controls. Actual="
                + (parentCanvas == null ? "(none)" : parentCanvas.name + ":" + parentCanvas.sortingOrder.ToString())
                + ", Path=" + HierarchyPath(homeBg.transform) + ".");

            var images = homeBg.GetComponentsInChildren<Image>(true)
                .Where(i => i != null && i.sprite != null && i.color.a > 0.01f)
                .ToArray();
            Require(images.Length > 0, "UIHomeBg_OriginalFlow has no sprite-backed Image from Bg0.prefab.");

            var spines = homeBg.GetComponentsInChildren<SkeletonAnimation>(true);
            Require(spines.Length > 0, "UIHomeBg_OriginalFlow has no recovered SkeletonAnimation car layer.");
            for (var i = 0; i < spines.Length; i++)
            {
                var spine = spines[i];
                Require(spine != null && spine.SkeletonDataAsset != null, "UIHomeBg_OriginalFlow SkeletonAnimation has no SkeletonDataAsset.");
                spine.Initialize(false);
                Require(spine.AnimationState != null, "UIHomeBg_OriginalFlow SkeletonAnimation did not initialize AnimationState.");
                var skeletonData = spine.SkeletonDataAsset.GetSkeletonData(false);
                Require(skeletonData != null && skeletonData.FindAnimation("Appear") != null,
                    "UIHomeBg_OriginalFlow SkeletonAnimation is missing the recovered Appear animation.");
                var renderer = spine.GetComponent<Renderer>();
                Require(renderer != null && renderer.enabled, "UIHomeBg_OriginalFlow SkeletonAnimation car has no enabled renderer.");
                Require(HasUsableMaterial(renderer), "UIHomeBg_OriginalFlow SkeletonAnimation car has no usable recovered material.");
            }
        }

        private static void RequireHomeMenuInputBlocker(GameObject login, BusGoOriginalFlowController controller)
        {
            Require(controller != null && controller.IsRecoveredWorldInputBlocked(),
                "Home menu should block recovered world input while UILogin_OriginalFlow is visible.");

            var blocker = FindDirectChild(login.transform, "RecoveredHomeInputBlocker");
            Require(blocker != null && blocker.gameObject.activeInHierarchy,
                "UILogin_OriginalFlow should have a recovered full-screen input blocker so empty home-menu clicks cannot hit 3D vehicles.");
            var blockerImage = blocker.GetComponent<Image>();
            Require(blockerImage != null && blockerImage.raycastTarget,
                "RecoveredHomeInputBlocker should be a raycast target.");
            var rect = blocker as RectTransform;
            Require(rect != null && rect.anchorMin == Vector2.zero && rect.anchorMax == Vector2.one,
                "RecoveredHomeInputBlocker should stretch across the whole home menu.");
        }

        private static void RequireOriginalFlowUiPopups(BusGoOriginalFlowController controller)
        {
            controller.ShowSettings();
            var gameSettings = FindSceneObject("UISettingInGame_OriginalFlow");
            Require(gameSettings != null && gameSettings.activeInHierarchy, "UISettingInGame popup did not open from UIGame settingBtn.");
            RequireBoundButton(gameSettings, "SoundBtn");
            RequireBoundButton(gameSettings, "MusicBtn");
            RequireBoundButton(gameSettings, "VibrateBtn");
            RequireBoundButton(gameSettings, "languageBtn");
            RequireBoundButton(gameSettings, "replayBtn");
            RequireBoundButton(gameSettings, "homeBtn");
            RequireBoundButton(gameSettings, "restoreBtn");
            RequireBoundButton(gameSettings, "closeBtn");
            controller.ClosePopup();

            controller.ReturnHome();
            controller.ShowSettings();
            var homeSettings = FindSceneObject("UISetting_OriginalFlow");
            Require(homeSettings != null && homeSettings.activeInHierarchy, "UISetting popup did not open from UILogin settingBtn.");
            RequireBoundButton(homeSettings, "SoundBtn");
            RequireBoundButton(homeSettings, "MusicBtn");
            RequireBoundButton(homeSettings, "VibrateBtn");
            RequireBoundButton(homeSettings, "languageBtn");
            RequireBoundButton(homeSettings, "quitBtn");
            RequireBoundButton(homeSettings, "feedbackBtn");
            RequireBoundButton(homeSettings, "privacyBtn");
            RequireBoundButton(homeSettings, "closeBtn");
            controller.ClosePopup();
            controller.StartGameFromLogin();
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Validate OriginalFlow UI Click Routing")]
#endif
        public static void ValidateOriginalFlowUiClickRouting()
        {
            EditorSceneManager.OpenScene(MainScenePath);

            var bootstrap = UnityEngine.Object.FindObjectOfType<BusGoMainSceneBootstrap>();
            if (bootstrap == null)
            {
                throw new MissingComponentException("BusGoMainSceneBootstrap was not found in Main.unity.");
            }

            bootstrap.Boot();

            var controller = UnityEngine.Object.FindObjectOfType<BusGoOriginalFlowController>();
            if (controller == null)
            {
                throw new MissingComponentException("BusGoOriginalFlowController was not created by Main bootstrap.");
            }

            Require(UnityEngine.Object.FindObjectsOfType<EventSystem>(true).Count(e => e != null && e.gameObject.activeInHierarchy) == 1,
                "UI click routing requires exactly one active EventSystem.");

            var login = FindSceneObject("UILogin_OriginalFlow");
            Require(login != null && login.activeInHierarchy, "UILogin_OriginalFlow is not visible for UI click routing.");

            ClickButton(login, "settingBtn");
            RequirePopup("UISetting_OriginalFlow", "home setting button");
            ClickButton(FindSceneObject("UISetting_OriginalFlow"), "closeBtn", "close", "Close");

            ClickButton(login, "AdRemoveBtn");
            var removeAd = FindSceneObject("UIRemoveAd_OriginalFlow");
            RequirePopup("UIRemoveAd_OriginalFlow", "remove ads button");
            RequirePurchaseButton(removeAd, BusGoRecoveredPurchaseProductType.RemoveAd, "btn");
            ClickButton(removeAd, "btn");
            Require(controller.RecoveredAdsRemoved, "RemoveAd purchase did not update the ad-removed state through the null purchase SDK.");

            ClickButton(login, "AdPackBtn");
            var adPack = FindSceneObject("UIAdPack_OriginalFlow");
            RequirePopup("UIAdPack_OriginalFlow", "ad pack button");
            RequirePurchaseButton(adPack, BusGoRecoveredPurchaseProductType.AdPack, "btn");
            var beforeAdPackCoins = controller.RecoveredCoinBalance;
            ClickButton(adPack, "btn");
            Require(controller.RecoveredCoinBalance > beforeAdPackCoins, "AdPack purchase did not apply recovered ConfIap coin reward.");

            ClickButton(login, "SaleBtn");
            var starter = FindSceneObject("UIStarterPack_OriginalFlow");
            RequirePopup("UIStarterPack_OriginalFlow", "starter pack button");
            RequirePurchaseButton(starter, BusGoRecoveredPurchaseProductType.StarterPack, "btn");
            var beforeStarterCoins = controller.RecoveredCoinBalance;
            var beforeStarterSortCar = controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar);
            ClickButton(starter, "btn");
            Require(controller.RecoveredCoinBalance > beforeStarterCoins, "StarterPack purchase did not apply recovered ConfIap coin reward.");
            Require(controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar) > beforeStarterSortCar, "StarterPack purchase did not apply recovered ConfIap prop reward.");

            ClickButton(login, "CheerPackBtn");
            var cheer = FindSceneObject("UICheerPack_OriginalFlow");
            RequirePopup("UICheerPack_OriginalFlow", "cheer pack button");
            RequirePurchaseButton(cheer, BusGoRecoveredPurchaseProductType.CheerPack, "btn");
            ClickButton(cheer, "closeBtn", "Close", "close");

            controller.ShowStore();
            var store = FindSceneObject("UIStore_OriginalFlow");
            RequirePopup("UIStore_OriginalFlow", "store route");
            RequirePurchaseButton(store, BusGoRecoveredPurchaseProductType.Coin1, "coinItem1");
            var beforeCoinItemCoins = controller.RecoveredCoinBalance;
            ClickButton(store, "coinItem1");
            Require(controller.RecoveredCoinBalance > beforeCoinItemCoins, "UIStore coin item purchase did not apply recovered ConfIap coin reward.");

            controller.ShowThreeForOnePackPurchase();
            var tfoPack = FindSceneObject("UIThreeForOnePack_OriginalFlow");
            RequirePopup("UIThreeForOnePack_OriginalFlow", "three-for-one pack route");
            RequirePurchaseButton(tfoPack, BusGoRecoveredPurchaseProductType.TfoPackSale, "btn");
            ClickButton(tfoPack, "closeBtn", "Close", "close");

            controller.DebugResetRecoveredHomeFeatureState();

            ClickButton(login, "DailyBonusBtn");
            RequirePopup("UIDailyBonus_OriginalFlow", "daily bonus button");
            var dailyBonus = FindSceneObject("UIDailyBonus_OriginalFlow");
            RequireDailyBonusPopupRecovered(dailyBonus);
            RequireHomeFeatureButton(dailyBonus, BusGoRecoveredHomeFeatureAction.DailyBonusClaim, 0);
            var beforeDailyBonusCoins = controller.RecoveredCoinBalance;
            ClickHomeFeatureButton(dailyBonus, BusGoRecoveredHomeFeatureAction.DailyBonusClaim, 0);
            Require(controller.RecoveredCoinBalance == beforeDailyBonusCoins + 20,
                "UIDailyBonus claim did not apply ConfDailyBonus day-1 RewardPropItem coins.");
            var dailyBonusReward = FindSceneObject("UIReward_OriginalFlow");
            RequireRewardSettlementPopupRecovered(dailyBonusReward, false, 1, "UIDailyBonus");
            ClickButton(dailyBonusReward, "tap", "Mask");
            ClickButton(FindSceneObject("UIDailyBonus_OriginalFlow"), "closeBtn", "Close", "close");

            ClickButton(login, "DailyRewardBtn");
            RequirePopup("UIDailyReward_OriginalFlow", "daily reward button");
            var dailyReward = FindSceneObject("UIDailyReward_OriginalFlow");
            RequireHomeFeatureButton(dailyReward, BusGoRecoveredHomeFeatureAction.DailyRewardClaim, 0);
            var beforeDailyRewardCoins = controller.RecoveredCoinBalance;
            ClickHomeFeatureButton(dailyReward, BusGoRecoveredHomeFeatureAction.DailyRewardClaim, 0);
            Require(controller.RecoveredCoinBalance == beforeDailyRewardCoins + 5,
                "UIDailyReward free item did not apply the recovered prefab coin amount.");
            var dailyRewardSettlement = FindSceneObject("UIReward_OriginalFlow");
            RequireRewardSettlementPopupRecovered(dailyRewardSettlement, false, 1, "UIDailyReward");
            ClickButton(dailyRewardSettlement, "tap", "Mask");
            ClickButton(FindSceneObject("UIDailyReward_OriginalFlow"), "closeBtn", "Close", "close");

            controller.DebugAddRecoveredHomeTaskProgress(BusGoRecoveredDailyTaskType.Passenger, 1000);
            controller.DebugAddRecoveredHomeTaskProgress(BusGoRecoveredDailyTaskType.Win, 5);
            ClickButton(login, "DailyTaskBtn");
            RequirePopup("UIDailyTask_OriginalFlow", "daily task button");
            var dailyTask = FindSceneObject("UIDailyTask_OriginalFlow");
            RequireDailyTaskPopupRecovered(dailyTask);
            ClickDailyTaskTab(dailyTask, "WeeklyBtn");
            RequireDailyTaskTab(dailyTask, true);
            ClickDailyTaskTab(dailyTask, "DailyBtn");
            RequireDailyTaskTab(dailyTask, false);
            RequireHomeFeatureButton(dailyTask, BusGoRecoveredHomeFeatureAction.DailyTaskClaim, 0);
            ClickHomeFeatureButton(dailyTask, BusGoRecoveredHomeFeatureAction.DailyTaskClaim, 0);
            dailyTask = FindSceneObject("UIDailyTask_OriginalFlow");
            RequireHomeFeatureButton(dailyTask, BusGoRecoveredHomeFeatureAction.DailyTaskClaim, 1);
            ClickHomeFeatureButton(dailyTask, BusGoRecoveredHomeFeatureAction.DailyTaskClaim, 1);
            dailyTask = FindSceneObject("UIDailyTask_OriginalFlow");
            RequireHomeFeatureButton(dailyTask, BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim, 0);
            ClickHomeFeatureButton(dailyTask, BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim, 0);
            var taskChestSettlement = FindSceneObject("UIRewardChest_OriginalFlow");
            RequireRewardSettlementPopupRecovered(taskChestSettlement, true, 1, "UIDailyTaskReward");
            ClickButton(taskChestSettlement, "tap", "Mask");
            ClickButton(FindSceneObject("UIDailyTask_OriginalFlow"), "closeBtn", "Close", "close");

            ClickButton(login, "PrizeWheelBtn");
            RequirePopup("UIPrizeWheel_OriginalFlow", "prize wheel button");
            var prizeWheel = FindSceneObject("UIPrizeWheel_OriginalFlow");
            RequirePrizeWheelPopupRecovered(prizeWheel, controller.DebugIsRecoveredRewardedAdReady(BusGoOriginalFlowController.PrizeWheelAdPlacement));
            RequireHomeFeatureButton(prizeWheel, BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin, 0);
            var beforeWheelCoins = controller.RecoveredCoinBalance;
            var beforeWheelSortCar = controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar);
            var beforeWheelSortPassenger = controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortPassenger);
            var beforeWheelVip = controller.GetRecoveredPropStock(BusGoRecoveredPropType.Vip);
            ClickHomeFeatureButton(prizeWheel, BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin, 0);
            Require(controller.RecoveredCoinBalance == beforeWheelCoins
                && controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar) == beforeWheelSortCar
                && controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortPassenger) == beforeWheelSortPassenger
                && controller.GetRecoveredPropStock(BusGoRecoveredPropType.Vip) == beforeWheelVip,
                "UIPrizeWheel ad spin granted a reward even though the recovered null ad SDK is not ready.");
            controller.DebugAddRecoveredPrizeWheelProgress(100);
            beforeWheelCoins = controller.RecoveredCoinBalance;
            beforeWheelSortCar = controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar);
            beforeWheelSortPassenger = controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortPassenger);
            beforeWheelVip = controller.GetRecoveredPropStock(BusGoRecoveredPropType.Vip);
            RequireHomeFeatureButton(prizeWheel, BusGoRecoveredHomeFeatureAction.PrizeWheelSpin, 0);
            ClickHomeFeatureButton(prizeWheel, BusGoRecoveredHomeFeatureAction.PrizeWheelSpin, 0);
            Require(controller.RecoveredCoinBalance > beforeWheelCoins
                || controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar) > beforeWheelSortCar
                || controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortPassenger) > beforeWheelSortPassenger
                || controller.GetRecoveredPropStock(BusGoRecoveredPropType.Vip) > beforeWheelVip,
                "UIPrizeWheel free spin did not apply any recovered ConfPrizeWheel reward after progress reached the original target.");
            var wheelSettlement = FindSceneObject("UIReward_OriginalFlow");
            RequireRewardSettlementPopupRecovered(wheelSettlement, false, 1, "UIPrizeWheel");
            ClickButton(wheelSettlement, "tap", "Mask");
            ClickButton(FindSceneObject("UIPrizeWheel_OriginalFlow"), "Close", "closeBtn", "close");

            ClickButton(login, "Collection");
            RequirePopup("UICollection_OriginalFlow", "collection button");
            ClickButton(FindSceneObject("UICollection_OriginalFlow"), "Close", "closeBtn", "close");

            ClickButton(login, "playBtn");
            var game = FindSceneObject("UIGame_OriginalFlow");
            Require(game != null && game.activeInHierarchy, "UIGame_OriginalFlow did not open from login playBtn click.");

            RequireButtonAction(game, "changeCarBtn", BusGoOriginalUiAction.SortCar);
            var sortCarStock = controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar);
            ClickButton(game, "changeCarBtn");
            Require(controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar) == sortCarStock - 1,
                "changeCarBtn should route to SortCar/RearrangeCar and consume one stock when recovered road-vehicle refresh succeeds.");
            RequirePropReceiveAnimation(game, "changeCarBtn");
            Require(controller.DebugValidateSortCarRefreshPreservesVehicleData(),
                "SortCar/RearrangeCar should play the recovered vehicle refresh animation without mutating VehicleData.color or blind usage.");

            var addParkingStock = controller.GetRecoveredPropStock(BusGoRecoveredPropType.Vip);
            ClickButton(game, "helicopter");
            Require(controller.GetRecoveredPropStock(BusGoRecoveredPropType.Vip) == addParkingStock - 1,
                "helicopter button should route to the recovered VIP prop and consume exactly one stock when its effect succeeds.");
            RequirePropReceiveAnimation(game, "helicopter");

            ClickButton(game, "settingBtn");
            RequirePopup("UISettingInGame_OriginalFlow", "in-game setting button");
            ClickButton(FindSceneObject("UISettingInGame_OriginalFlow"), "closeBtn", "close", "Close");

            ClickButton(game, "replayBtn");
            RequirePopup("UIReplay_OriginalFlow", "in-game replay button");
            ClickButton(FindSceneObject("UIReplay_OriginalFlow"), "closeBtn", "close", "Close");

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            controller.DebugSetRecoveredPropStock(BusGoRecoveredPropType.SortPassenger, 0);
            controller.DebugSetRecoveredCoins(controller.GetRecoveredPropCoinCost(BusGoRecoveredPropType.SortPassenger));
            ClickButton(game, "sortPassengerBtn");
            var propAcquire = FindSceneObject("UIGameProp_OriginalFlow");
            RequirePopup("UIGameProp_OriginalFlow", "empty SortPassenger prop button");
            RequirePropAcquireButton(propAcquire, BusGoRecoveredPropType.SortPassenger, BusGoRecoveredPropUseChannel.Coin, "coinBtn", "coinBtnSingle", "buyBtn", "btn");
            RequirePropAcquireButton(propAcquire, BusGoRecoveredPropType.SortPassenger, BusGoRecoveredPropUseChannel.Ad, "adBtn", "videoBtn");
            var beforeCoinPropBuy = controller.RecoveredCoinBalance;
            ClickButton(propAcquire, "coinBtn", "coinBtnSingle", "buyBtn", "btn");
            Require(controller.RecoveredCoinBalance < beforeCoinPropBuy,
                "UIProp coin acquire path did not spend recovered coins through PropUseChannel.Coin.");
            RequirePropReceiveAnimation(game, "sortPassengerBtn");

            var beforeRewardCoins = controller.RecoveredCoinBalance;
            var beforeRewardSortCar = controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar);
            controller.GrantRecoveredRewardItem((int)BusGoRecoveredRewardProp.Coins, 20, "validator");
            controller.GrantRecoveredRewardItem((int)BusGoRecoveredRewardProp.Rearrange, 1, "validator");
            Require(controller.RecoveredCoinBalance == beforeRewardCoins + 20,
                "RewardPropItem prop=0 should map to Coins, not a gameplay prop.");
            Require(controller.GetRecoveredPropStock(BusGoRecoveredPropType.SortCar) == beforeRewardSortCar + 1,
                "RewardPropItem prop=1 should map to Rearrange/SortCar stock.");
#endif

            Require(UnityEngine.Object.FindObjectsOfType<EventSystem>(true).Count(e => e != null && e.gameObject.activeInHierarchy) == 1,
                "UI click routing left duplicate EventSystems active.");

            Debug.Log("Validated OriginalFlow UI click routing for home, purchase/store menus, daily menus, collection, settings, replay, and play button.");
        }

#if BUSGO_INTERNAL_TOOLS
        [MenuItem("Bus Go/Reconstruction/Validate Original Flow Representative Levels")]
#endif
        public static void ValidateOriginalFlowRepresentativeLevels()
        {
            EditorSceneManager.OpenScene(MainScenePath);

            var bootstrap = UnityEngine.Object.FindObjectOfType<BusGoMainSceneBootstrap>();
            if (bootstrap == null)
            {
                throw new MissingComponentException("BusGoMainSceneBootstrap was not found in Main.unity.");
            }

            bootstrap.Boot();

            var controller = UnityEngine.Object.FindObjectOfType<BusGoOriginalFlowController>();
            if (controller == null)
            {
                throw new MissingComponentException("BusGoOriginalFlowController was not created by Main bootstrap.");
            }

            controller.StartGameFromLogin();

            var levels = new[] { 1, 2, 6, 7, 8, 14, 17, 1000 };
            for (var i = 0; i < levels.Length; i++)
            {
                controller.LoadLevel(levels[i]);
                ValidateLoadedLevel(levels[i]);
            }

            ValidateRecoveredSortPassengerResetChain(controller);
            ValidateRecoveredEmojiPrefabs();
            ValidateRecoveredCollisionEffectPrefab();
            ValidateRecoveredRoleBoardingEffectPrefab();
            Debug.Log("Validated OriginalFlow representative levels: " + string.Join(", ", levels) + ".");
        }

        private static void ValidateRecoveredEmojiPrefabs()
        {
            var names = new[] { "Happy", "Laugh", "Loving", "Proud", "Sad", "Cry", "Angry", "Anger" };
            for (var i = 0; i < names.Length; i++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/Game/Emoji/" + names[i] + ".prefab");
                Require(prefab != null, "Recovered emoji prefab " + names[i] + " is missing.");

                var instance = UnityEngine.Object.Instantiate(prefab);
                instance.name = names[i];
                try
                {
                    BusGoRecoveredPrefabUtility.PlayAnimations(instance);
                    var renderers = instance.GetComponentsInChildren<Renderer>(true);
                    Require(renderers.Length > 0, "Recovered emoji prefab " + names[i] + " has no renderer.");
                    Require(renderers.Any(HasUsableMaterial), "Recovered emoji prefab " + names[i] + " still has no usable renderer material after runtime repair.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(instance);
                }
            }

            Debug.Log("Recovered emoji prefabs validated: " + string.Join(", ", names) + ".");
        }

        public static void ValidateRecoveredCollisionEffectPrefab()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/Effect/Collide.prefab");
            Require(prefab != null, "Recovered collision effect prefab Collide is missing.");

            var instance = UnityEngine.Object.Instantiate(prefab);
            instance.name = "Collide_Diagnostic";
            try
            {
                BusGoRecoveredPrefabUtility.PlayAnimations(instance);
                var renderers = instance.GetComponentsInChildren<Renderer>(true);
                Require(renderers.Length > 0, "Recovered collision effect prefab has no renderers.");
                for (var i = 0; i < renderers.Length; i++)
                {
                    var renderer = renderers[i];
                    if (renderer == null)
                    {
                        continue;
                    }

                    var materials = renderer.sharedMaterials;
                    for (var j = 0; j < materials.Length; j++)
                    {
                        var material = materials[j];
                        Require(material != null, "Recovered collision effect renderer '" + renderer.name + "' has a missing material.");
                        Require(material.shader != null, "Recovered collision effect material '" + material.name + "' has no shader.");
                        Require(material.shader.isSupported, "Recovered collision effect material '" + material.name + "' uses unsupported shader '" + material.shader.name + "'.");
                        Require(!string.Equals(material.shader.name, "Hidden/InternalErrorShader", StringComparison.Ordinal), "Recovered collision effect material '" + material.name + "' is using Unity's error shader.");
                    }
                }

                var particles = instance.GetComponentsInChildren<ParticleSystem>(true);
                Require(particles.Length > 0, "Recovered collision effect prefab has no particle systems.");
                for (var i = 0; i < particles.Length; i++)
                {
                    var main = particles[i].main;
                    Require(main.simulationSpeed > 0.95f && main.simulationSpeed < 1.05f, "Recovered collision effect particle '" + particles[i].name + "' has unexpected simulationSpeed " + main.simulationSpeed.ToString("F3") + ".");
                }

                Debug.Log("Recovered collision effect validated. Renderers=" + renderers.Length + ", ParticleSystems=" + particles.Length + ".");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        public static void ValidateRecoveredRoleBoardingEffectPrefab()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/Effect/RoleBoarding.prefab");
            Require(prefab != null, "Recovered role boarding effect prefab RoleBoarding is missing.");

            var instance = UnityEngine.Object.Instantiate(prefab);
            instance.name = "RoleBoarding_Diagnostic";
            try
            {
                BusGoRecoveredPrefabUtility.PlayAnimations(instance);
                var renderers = instance.GetComponentsInChildren<Renderer>(true);
                Require(renderers.Length > 0, "Recovered role boarding effect prefab has no renderers.");
                for (var i = 0; i < renderers.Length; i++)
                {
                    var renderer = renderers[i];
                    if (renderer == null)
                    {
                        continue;
                    }

                    var materials = renderer.sharedMaterials;
                    for (var j = 0; j < materials.Length; j++)
                    {
                        var material = materials[j];
                        Require(material != null, "Recovered role boarding renderer '" + renderer.name + "' has a missing material.");
                        Require(material.shader != null, "Recovered role boarding material '" + material.name + "' has no shader.");
                        Require(material.shader.isSupported, "Recovered role boarding material '" + material.name + "' uses unsupported shader '" + material.shader.name + "'.");
                        Require(!string.Equals(material.shader.name, "Hidden/InternalErrorShader", StringComparison.Ordinal),
                            "Recovered role boarding material '" + material.name + "' is using Unity's error shader.");

                        var shaderPath = AssetDatabase.GetAssetPath(material.shader);
                        if (!string.IsNullOrEmpty(shaderPath) && File.Exists(shaderPath))
                        {
                            var source = File.ReadAllText(shaderPath);
                            Require(source.IndexOf("DummyShaderTextExporter", StringComparison.OrdinalIgnoreCase) < 0,
                                "Recovered role boarding material '" + material.name + "' still uses AssetRipper dummy shader at " + shaderPath + ".");
                        }
                    }
                }

                var particles = instance.GetComponentsInChildren<ParticleSystem>(true);
                Require(particles.Length > 0, "Recovered role boarding effect prefab has no particle systems.");

                Debug.Log("Recovered role boarding effect validated. Renderers=" + renderers.Length + ", ParticleSystems=" + particles.Length + ".");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        public static void DiagnoseRecoveredEmojiSpineAnimation()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Res/Addr/Game/Emoji/Anger.prefab");
            Require(prefab != null, "Recovered emoji prefab Anger is missing.");

            var instance = UnityEngine.Object.Instantiate(prefab);
            instance.name = "Anger_Diagnostic";
            try
            {
                var skeleton = instance.GetComponentInChildren<SkeletonAnimation>(true);
                Require(skeleton != null, "Anger prefab has no SkeletonAnimation component.");

                Exception initializeException = null;
                try
                {
                    skeleton.Initialize(true);
                }
                catch (Exception exception)
                {
                    initializeException = exception;
                }
                BusGoRecoveredPrefabUtility.PlayAnimations(instance);
                var meshFilter = instance.GetComponentInChildren<MeshFilter>(true);
                Require(meshFilter != null, "Anger prefab has no MeshFilter after Spine initialization.");

                var animationName = string.IsNullOrWhiteSpace(skeleton.AnimationName) ? "Expression" : skeleton.AnimationName;
                var duration = skeleton.Skeleton == null || skeleton.Skeleton.Data == null ? 0f : skeleton.Skeleton.Data.FindAnimation(animationName)?.Duration ?? 0f;
                var animationNames = skeleton.Skeleton == null || skeleton.Skeleton.Data == null
                    ? "(no skeleton data)"
                    : string.Join(", ", skeleton.Skeleton.Data.Animations.Select(animation => animation.Name + ":" + animation.Duration.ToString("F3")));
                var skeletonDataAsset = GetDiagnosticMemberValue(skeleton, "skeletonDataAsset") ?? GetDiagnosticMemberValue(skeleton, "SkeletonDataAsset");
                var skeletonDataAssetUnityObject = skeletonDataAsset as UnityEngine.Object;
                var skeletonDataAssetInfo = skeletonDataAsset == null ? "(null)" : skeletonDataAsset.GetType().FullName + ":" + (skeletonDataAssetUnityObject == null ? "(unnamed)" : skeletonDataAssetUnityObject.name);
                var atlasAssets = GetDiagnosticMemberValue(skeletonDataAsset, "atlasAssets") ?? GetDiagnosticMemberValue(skeletonDataAsset, "AtlasAssets");
                var skeletonJson = GetDiagnosticMemberValue(skeletonDataAsset, "skeletonJSON") ?? GetDiagnosticMemberValue(skeletonDataAsset, "SkeletonJSON");
                var atlasDetails = DescribeAtlasDiagnostics(atlasAssets);
                var getSkeletonDataCachedResult = InvokeDiagnosticMethod(skeletonDataAsset, "GetSkeletonData", false);
                var getSkeletonDataFreshResult = InvokeDiagnosticMethod(skeletonDataAsset, "GetSkeletonData", true);
                var getSkeletonDataInfo = DescribeDiagnosticObject(getSkeletonDataCachedResult) + "/" + DescribeDiagnosticObject(getSkeletonDataFreshResult);
                var before = HashMeshVertices(meshFilter.sharedMesh);
                InvokeSpineUpdate(skeleton, 0.15f);
                var afterA = HashMeshVertices(meshFilter.sharedMesh);
                InvokeSpineUpdate(skeleton, 0.15f);
                var afterB = HashMeshVertices(meshFilter.sharedMesh);

                Debug.Log("Recovered emoji Spine diagnostic: type=" + skeleton.GetType().FullName
                    + ", animation=" + animationName
                    + ", duration=" + duration.ToString("F3")
                    + ", skeletonNull=" + (skeleton.Skeleton == null)
                    + ", animationStateNull=" + (skeleton.AnimationState == null)
                    + ", animations=[" + animationNames + "]"
                    + ", skeletonDataAsset=" + skeletonDataAssetInfo
                    + ", atlasAssets=" + DescribeDiagnosticObject(atlasAssets)
                    + ", atlasDetails=" + atlasDetails
                    + ", skeletonJSON=" + DescribeDiagnosticObject(skeletonJson)
                    + ", getSkeletonData=" + getSkeletonDataInfo
                    + ", initializeException=" + (initializeException == null ? "(none)" : initializeException.GetType().Name + ": " + initializeException.Message)
                    + ", meshHash0=" + before
                    + ", meshHash1=" + afterA
                    + ", meshHash2=" + afterB
                    + ", updateMethods=" + DescribeSpineUpdateMethods(skeleton));

                Require(duration > 0f, "Anger Spine animation '" + animationName + "' has no recovered duration.");
                Require(before != afterA || afterA != afterB, "Anger Spine mesh did not change when manually advancing animation time.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        private static void InvokeSpineUpdate(SkeletonAnimation skeleton, float deltaTime)
        {
            var type = skeleton.GetType();
            var update = type.GetMethod("Update", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(float) }, null);
            update?.Invoke(skeleton, new object[] { deltaTime });

            var lateUpdate = type.GetMethod("LateUpdate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
            lateUpdate?.Invoke(skeleton, null);
        }

        private static object GetDiagnosticMemberValue(object source, string memberName)
        {
            if (source == null)
            {
                return null;
            }

            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var type = source.GetType();
            var property = type.GetProperty(memberName, flags);
            if (property != null && property.GetIndexParameters().Length == 0)
            {
                return property.GetValue(source, null);
            }

            var field = type.GetField(memberName, flags);
            return field == null ? null : field.GetValue(source);
        }

        private static object InvokeDiagnosticMethod(object source, string methodName, params object[] args)
        {
            if (source == null)
            {
                return null;
            }

            try
            {
                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                var method = source.GetType().GetMethods(flags).FirstOrDefault(candidate =>
                    candidate.Name == methodName && candidate.GetParameters().Length == args.Length);
                return method == null ? null : method.Invoke(source, args);
            }
            catch (TargetInvocationException exception)
            {
                return exception.InnerException == null ? exception : exception.InnerException;
            }
        }

        private static string DescribeDiagnosticObject(object value)
        {
            if (value == null)
            {
                return "(null)";
            }

            var exception = value as Exception;
            if (exception != null)
            {
                return exception.GetType().Name + ":" + exception.Message;
            }

            var unityObject = value as UnityEngine.Object;
            if (unityObject != null)
            {
                return value.GetType().FullName + ":" + unityObject.name;
            }

            var enumerable = value as System.Collections.IEnumerable;
            if (enumerable != null && !(value is string))
            {
                var items = enumerable.Cast<object>().Select(DescribeDiagnosticObject).Take(8);
                return value.GetType().FullName + "[" + string.Join("|", items) + "]";
            }

            return value.GetType().FullName;
        }

        private static string DescribeAtlasDiagnostics(object atlasAssets)
        {
            var enumerable = atlasAssets as System.Collections.IEnumerable;
            if (enumerable == null || atlasAssets is string)
            {
                return "(none)";
            }

            return string.Join("; ", enumerable.Cast<object>().Select(atlasAsset =>
            {
                var atlasFile = GetDiagnosticMemberValue(atlasAsset, "atlasFile") ?? GetDiagnosticMemberValue(atlasAsset, "AtlasFile");
                var materials = GetDiagnosticMemberValue(atlasAsset, "materials") ?? GetDiagnosticMemberValue(atlasAsset, "Materials");
                var atlas = InvokeDiagnosticMethod(atlasAsset, "GetAtlas");
                return DescribeDiagnosticObject(atlasAsset)
                    + ", atlasFile=" + DescribeDiagnosticObject(atlasFile)
                    + ", materials=" + DescribeDiagnosticObject(materials)
                    + ", getAtlas=" + DescribeDiagnosticObject(atlas);
            }));
        }

        private static string DescribeSpineUpdateMethods(SkeletonAnimation skeleton)
        {
            var methods = skeleton.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            return string.Join(", ", methods
                .Where(method => method.Name.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(method => method.Name + "(" + string.Join("/", method.GetParameters().Select(parameter => parameter.ParameterType.Name)) + ")")
                .Distinct()
                .Take(12));
        }

        private static int HashMeshVertices(Mesh mesh)
        {
            if (mesh == null)
            {
                return 0;
            }

            unchecked
            {
                var hash = 17;
                var vertices = mesh.vertices;
                for (var i = 0; i < vertices.Length; i++)
                {
                    hash = hash * 31 + Mathf.RoundToInt(vertices[i].x * 10000f);
                    hash = hash * 31 + Mathf.RoundToInt(vertices[i].y * 10000f);
                    hash = hash * 31 + Mathf.RoundToInt(vertices[i].z * 10000f);
                }
                return hash;
            }
        }

        private static bool HasMaterial(Renderer renderer)
        {
            var materials = renderer.sharedMaterials;
            for (var i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasUsableMaterial(Renderer renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            var materials = renderer.sharedMaterials;
            for (var i = 0; i < materials.Length; i++)
            {
                var material = materials[i];
                if (material != null && material.shader != null && material.shader.name != "Hidden/InternalErrorShader")
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsRecoveredVehicleBodyRenderer(Renderer renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            var path = HierarchyPath(renderer.transform).ToLowerInvariant();
            return !path.Contains("exhaust")
                && !path.Contains("collide")
                && !path.Contains("blindrefresh")
                && !path.Contains("recoveredeffect")
                && !path.Contains("recoveredboardingexhausteffect");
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

        private static bool HasObjectColorPropertyBlock(Renderer renderer)
        {
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            var color = block.GetColor("_ObjectColor");
            return color.a > 0.01f || color.r > 0.01f || color.g > 0.01f || color.b > 0.01f;
        }

        private static void ValidateLoadedLevel(int level)
        {
            var sceneAnchor = FindSceneObject("SceneAnchor_OriginalFlow");
            Require(sceneAnchor != null, "SceneAnchor_OriginalFlow was not instantiated for level " + level + ".");

            var vehicleRoot = sceneAnchor.transform.Find("Vehicle/Root");
            var roleRoot = sceneAnchor.transform.Find("Role/Root");
            Require(vehicleRoot != null, "SceneAnchor Vehicle/Root is missing for level " + level + ".");
            Require(roleRoot != null, "SceneAnchor Role/Root is missing for level " + level + ".");

            var vehicles = vehicleRoot.GetComponentsInChildren<BusGoRecoveredVehicleEntity>(true);
            var roles = roleRoot.GetComponentsInChildren<BusGoRecoveredRoleEntity>(true);
            Require(vehicles.Length > 0, "OriginalFlow level " + level + " did not instantiate recovered vehicles.");
            Require(roles.Length > 0, "OriginalFlow level " + level + " did not instantiate visible queue roles.");

            var vehicleRenderers = vehicles.SelectMany(v => v.GetComponentsInChildren<Renderer>(true)).Where(IsRecoveredVehicleBodyRenderer).ToArray();
            Require(vehicleRenderers.Length > 0, "OriginalFlow level " + level + " vehicle renderers are missing.");
            RequireVehicleBindings(vehicles, "Level " + level);
            RequireRendererShaders(vehicleRenderers, "Level " + level + " vehicles");
            Require(vehicleRenderers.Count(HasObjectColorPropertyBlock) > 0, "OriginalFlow level " + level + " vehicle color property blocks are missing.");
            RequireBoardBelowRoadEdge(sceneAnchor.transform, vehicleRenderers, level);
            RequireRecoveredVehicleExitAnchors(sceneAnchor.transform, level);
            RequireRecoveredSceneDetails(sceneAnchor.transform, level);
            RequireRecoveredSpecialModeChains(sceneAnchor.transform, level);

            var game = FindSceneObject("UIGame_OriginalFlow");
            Require(game != null && game.activeInHierarchy, "UIGame_OriginalFlow is not active for level " + level + ".");
            RequireVisibleUi(game, "UIGame level " + level, true);

            var activeEventSystems = UnityEngine.Object.FindObjectsOfType<EventSystem>(true).Count(e => e != null && e.gameObject.activeInHierarchy);
            var activeAudioListeners = UnityEngine.Object.FindObjectsOfType<AudioListener>(true).Count(a => a != null && a.enabled && a.gameObject.activeInHierarchy);
            Require(activeEventSystems == 1, "Expected exactly one active EventSystem on level " + level + ", found " + activeEventSystems + ".");
            Require(activeAudioListeners == 1, "Expected exactly one active AudioListener on level " + level + ", found " + activeAudioListeners + ".");

            Debug.Log("Validated OriginalFlow level " + level + ". Vehicles=" + vehicles.Length + ", Roles=" + roles.Length + ", Renderers=" + vehicleRenderers.Length + ".");
        }

        private static void RequireRecoveredSpecialModeChains(Transform sceneAnchor, int level)
        {
            var data = LoadLevelData(level);
            if (data == null)
            {
                return;
            }

            if (data.conveyors.Count > 0)
            {
                RequireRecoveredConveyorChain(sceneAnchor, data, level);
            }
            if (data.garages.Count > 0)
            {
                RequireRecoveredGarageChain(sceneAnchor, data, level);
            }
            if (HasBlindVehicle(data))
            {
                RequireRecoveredBlindVehicleChain(sceneAnchor, level);
            }
        }

        private static void RequireRecoveredSceneDetails(Transform sceneAnchor, int level)
        {
            Require(HasDescendant(sceneAnchor, "Sign"),
                "OriginalFlow level " + level + " is missing the recovered Scene/Prefab/Sign detail under SceneAnchor.");
        }

        private static void RequireRecoveredGarageChain(Transform sceneAnchor, BusGoLevelData data, int level)
        {
            var garageRoots = sceneAnchor.GetComponentsInChildren<Transform>(true)
                .Where(t => t != null && t.name.StartsWith("Garage_", StringComparison.Ordinal))
                .ToArray();
            Require(garageRoots.Length >= data.garages.Count,
                "OriginalFlow level " + level + " has " + data.garages.Count + " GarageData entries but only " + garageRoots.Length + " recovered Garage runtime objects.");

            for (var i = 0; i < garageRoots.Length; i++)
            {
                var root = garageRoots[i];
                Require(HasDescendant(root, "Born"),
                    "OriginalFlow level " + level + " recovered " + root.name + " is missing original Born spawn anchor.");
                Require(HasDescendant(root, "Exit"),
                    "OriginalFlow level " + level + " recovered " + root.name + " is missing original Exit anchor.");
                Require(HasDescendant(root, "cheku_gan"),
                    "OriginalFlow level " + level + " recovered " + root.name + " is missing original cheku_gan gate transform.");
                Require(root.GetComponentsInChildren<TMP_Text>(true).Any(text => text != null),
                    "OriginalFlow level " + level + " recovered " + root.name + " has no TMP counter binding.");
            }

            if (level == 6)
            {
                var controller = UnityEngine.Object.FindObjectOfType<BusGoOriginalFlowController>();
                var expectedPending = data.garages.Sum(garage => garage.vehicles.Count);
                Require(controller != null, "Level 6 garage validation requires BusGoOriginalFlowController.");
                Require(controller.ActiveGarageVehicleCount == 0,
                    "Level 6 garage should keep GarageData vehicles in the recovered GarageEntity queue at load; active garage vehicles=" + controller.ActiveGarageVehicleCount + ".");
                Require(controller.PendingVehicleCount >= expectedPending,
                    "Level 6 garage did not preserve the original queued car count. Expected at least " + expectedPending + ", pending=" + controller.PendingVehicleCount + ".");
            }
        }

        private static void RequireRecoveredBlindVehicleChain(Transform sceneAnchor, int level)
        {
            var blindVehicles = sceneAnchor.GetComponentsInChildren<BusGoRecoveredVehicleEntity>(true)
                .Where(v => v != null && v.Data != null && v.Data.usage == 1)
                .ToArray();
            Require(blindVehicles.Length > 0,
                "OriginalFlow level " + level + " has blind vehicle data but no blind recovered vehicle entity.");

            for (var i = 0; i < blindVehicles.Length; i++)
            {
                var vehicle = blindVehicles[i];
                Require(HasActiveDescendant(vehicle.transform, "wenhao"),
                    "OriginalFlow level " + level + " blind vehicle " + vehicle.Data.id + " does not have an active recovered question-mark roof visual.");
                Require(HasDescendant(vehicle.transform, "RecoveredBlindRefreshEffect"),
                    "OriginalFlow level " + level + " blind vehicle " + vehicle.Data.id + " has no recovered BlindRefresh effect instance.");

                var colorRenderers = vehicle.GetComponentsInChildren<Renderer>(true)
                    .Where(IsRecoveredVehicleColorRenderer)
                    .ToArray();
                Require(colorRenderers.Length > 0,
                    "OriginalFlow level " + level + " blind vehicle " + vehicle.Data.id + " has no recovered color renderers.");
                Require(colorRenderers.All(HasBlindMaskPropertyBlock),
                    "OriginalFlow level " + level + " blind vehicle " + vehicle.Data.id + " is not using the recovered dark blind material override.");
            }
        }

        private static void RequireRecoveredConveyorChain(Transform sceneAnchor, BusGoLevelData data, int level)
        {
            var conveyorRoots = sceneAnchor.GetComponentsInChildren<Transform>(true)
                .Where(t => t != null && t.name.StartsWith("Conveyor_", StringComparison.Ordinal))
                .ToArray();
            Require(conveyorRoots.Length >= data.conveyors.Count,
                "OriginalFlow level " + level + " has " + data.conveyors.Count + " ConveyorBeltData entries but only " + conveyorRoots.Length + " recovered conveyor roots.");

            var totalConveyorVehicles = data.conveyors.Sum(c => c.vehicles.Count);
            var conveyorVehicleCount = conveyorRoots.Sum(root => root.GetComponentsInChildren<BusGoRecoveredVehicleEntity>(true).Length);
            Require(conveyorVehicleCount >= totalConveyorVehicles,
                "OriginalFlow level " + level + " conveyor vehicles are not fully registered. Expected at least " + totalConveyorVehicles + ", found " + conveyorVehicleCount + ".");

            Require(conveyorRoots.Any(root => root.GetComponentsInChildren<Transform>(true).Any(t => t != null && t.name.StartsWith("RecoveredBeltItem_", StringComparison.Ordinal))),
                "OriginalFlow level " + level + " conveyor has no recovered belt item runtime instances.");
            Require(conveyorRoots.Any(root => root.GetComponentsInChildren<Transform>(true).Any(t => t != null && t.name.StartsWith("RecoveredPallet_", StringComparison.Ordinal))),
                "OriginalFlow level " + level + " conveyor has no recovered pallet runtime instances.");

            var signs = conveyorRoots.SelectMany(root => root.GetComponentsInChildren<TMP_Text>(true)).ToArray();
            Require(signs.Any(text => text != null && !string.IsNullOrEmpty(text.text) && text.text.IndexOf("sprite", StringComparison.OrdinalIgnoreCase) >= 0),
                "OriginalFlow level " + level + " conveyor sign was not refreshed with recovered TMP sprite digits.");

            if (level == 7)
            {
                var guide = FindSceneObject("UIGuideConvey_OriginalFlow");
                Require(guide != null && guide.activeInHierarchy, "Level 7 should open the recovered UIGuideConvey guide popup.");
                var controller = UnityEngine.Object.FindObjectOfType<BusGoOriginalFlowController>();
                Require(controller != null, "Level 7 conveyor validation requires BusGoOriginalFlowController.");
                Require(controller.DebugBindNextRecoveredConveyorVehicle(),
                    "Level 7 conveyor queue could not bind a recovered vehicle to an original pallet.");
                Require(controller.ActiveConveyorVehicleCount > 0,
                    "Level 7 conveyor bound no active recovered vehicle after forcing one pallet cycle.");
                Require(controller.DebugValidateRecoveredConveyorDirection(),
                    "Level 7 conveyor world motion does not match recovered m_ConveyDirection.");
                Require(controller.DebugValidateRecoveredConveyorBlockedExit(),
                    "Level 7 conveyor blocked-exit feedback detached the vehicle from its moving pallet.");
                RequireFirstConveyorVehicleConstraints(sceneAnchor, data, level);
            }
        }

        private static void ValidateRecoveredSortPassengerResetChain(BusGoOriginalFlowController controller)
        {
            Require(controller != null, "SortPassenger reset validation requires BusGoOriginalFlowController.");
            controller.LoadLevel(6);
            var before = controller.GetRecoveredPassengerQueueColorSnapshot();
            Require(before.Length > 0, "SortPassenger reset validation found an empty passenger queue.");
            var expected = controller.DebugBuildRecoveredSortPassengerExpectedFront(24);
            Require(expected.Length > 0, "SortPassenger reset expected front window was empty.");
            Require(controller.DebugApplyRecoveredSortPassengerImmediate(),
                "SortPassenger reset debug path could not apply the recovered initial-order refresh.");
            var after = controller.GetRecoveredPassengerQueueColorSnapshot();
            Require(after.Length == before.Length,
                "SortPassenger reset should reorder the queue without changing passenger count. Before=" + before.Length + ", after=" + after.Length + ".");
            for (var i = 0; i < expected.Length && i < after.Length; i++)
            {
                Require(after[i] == expected[i],
                    "SortPassenger reset front color mismatch at " + i + ". Expected " + expected[i] + ", got " + after[i] + ".");
            }
        }

        private static void RequireFirstConveyorVehicleConstraints(Transform sceneAnchor, BusGoLevelData data, int level)
        {
            if (data.conveyorBlockGroups.Count == 0 || data.conveyors.Count == 0 || data.conveyors[0].vehicles.Count == 0)
            {
                return;
            }

            var firstId = data.conveyors[0].vehicles[0].id;
            var expected = data.conveyorBlockGroups[0].blockItemIds;
            var vehicle = sceneAnchor.GetComponentsInChildren<BusGoRecoveredVehicleEntity>(true)
                .FirstOrDefault(v => v != null && v.Data != null && v.Data.id == firstId);
            Require(vehicle != null, "Level " + level + " first conveyor vehicle " + firstId + " was not instantiated.");
            for (var i = 0; i < expected.Count; i++)
            {
                Require(vehicle.Data.constraints.Contains(expected[i]),
                    "Level " + level + " first conveyor vehicle is missing recovered ConveyorBeltBlockGroup constraint " + expected[i] + ".");
            }
        }

        private static BusGoLevelData LoadLevelData(int level)
        {
            var path = Path.Combine(Application.dataPath, "1_Res/Addr/Level/Data/" + level.ToString() + ".asset");
            return File.Exists(path) ? BusGoLevelYamlParser.Parse(File.ReadAllText(path)) : null;
        }

        private static bool HasBlindVehicle(BusGoLevelData data)
        {
            return HasBlindVehicle(data.vehicles)
                || data.garages.Any(garage => HasBlindVehicle(garage.vehicles))
                || data.conveyors.Any(conveyor => HasBlindVehicle(conveyor.vehicles));
        }

        private static bool HasBlindVehicle(System.Collections.Generic.IEnumerable<BusGoVehicleData> vehicles)
        {
            return vehicles != null && vehicles.Any(vehicle => vehicle != null && vehicle.usage == 1);
        }

        private static bool IsRecoveredVehicleColorRenderer(Renderer renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            var path = HierarchyPath(renderer.transform).ToLowerInvariant();
            if (path.Contains("shadow")
                || path.Contains("exhaust")
                || path.Contains("collide")
                || path.Contains("blindrefresh")
                || path.Contains("wenhao")
                || path.Contains("jiantou")
                || path.Contains("recoveredeffect")
                || path.Contains("recoveredboardingexhausteffect"))
            {
                return false;
            }

            var name = renderer.transform.name.ToLowerInvariant();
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

        private static bool HasBlindMaskPropertyBlock(Renderer renderer)
        {
            if (renderer == null)
            {
                return false;
            }

            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            var color = block.GetColor("_ObjectColor");
            return color.a > 0.01f && Mathf.Max(color.r, color.g, color.b) <= 0.26f;
        }

        private static bool HasActiveDescendant(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name))
            {
                return false;
            }

            var descendants = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < descendants.Length; i++)
            {
                var descendant = descendants[i];
                if (descendant != null && descendant.gameObject.activeInHierarchy && string.Equals(descendant.name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasDescendant(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name))
            {
                return false;
            }

            var descendants = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < descendants.Length; i++)
            {
                var descendant = descendants[i];
                if (descendant != null && string.Equals(descendant.name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static void RequireBoardBelowRoadEdge(Transform sceneAnchor, Renderer[] vehicleRenderers, int level)
        {
            if (sceneAnchor == null || vehicleRenderers == null || vehicleRenderers.Length == 0)
            {
                return;
            }

            var roadEdge = sceneAnchor.Find("UI/UIRoadEdgeAnchor");
            if (roadEdge == null)
            {
                return;
            }

            var maxVehicleZ = float.NegativeInfinity;
            for (var i = 0; i < vehicleRenderers.Length; i++)
            {
                var renderer = vehicleRenderers[i];
                if (renderer == null)
                {
                    continue;
                }

                var localMax = sceneAnchor.InverseTransformPoint(renderer.bounds.max).z;
                maxVehicleZ = Mathf.Max(maxVehicleZ, localMax);
            }

            if (float.IsNegativeInfinity(maxVehicleZ))
            {
                return;
            }

            Require(maxVehicleZ <= roadEdge.localPosition.z + 0.1f, "OriginalFlow level " + level + " board overlaps the road edge. maxVehicleZ=" + maxVehicleZ.ToString("F3") + ", roadEdgeZ=" + roadEdge.localPosition.z.ToString("F3") + ".");
        }

        private static void RequireRecoveredVehicleExitAnchors(Transform sceneAnchor, int level)
        {
            if (sceneAnchor == null)
            {
                return;
            }

            var roadMid = sceneAnchor.Find("Adapt/MiddleOfRoad");
            var left = sceneAnchor.Find("Vehicle/Border/Left");
            var right = sceneAnchor.Find("Vehicle/Border/Right");
            Require(roadMid != null, "OriginalFlow level " + level + " is missing Adapt/MiddleOfRoad for recovered VehicleManager.GetExitPath.");
            Require(left != null && right != null, "OriginalFlow level " + level + " is missing Vehicle/Border left/right anchors for recovered road exit.");
            Require(Mathf.Abs(right.position.x - left.position.x) > 0.5f, "OriginalFlow level " + level + " has collapsed vehicle border width, so recovered road exit cannot be computed.");
        }

        private static void RequireVehicleBindings(BusGoRecoveredVehicleEntity[] vehicles, string label)
        {
            for (var i = 0; i < vehicles.Length; i++)
            {
                var vehicle = vehicles[i];
                if (vehicle == null || vehicle.Data == null)
                {
                    continue;
                }

                var expectedSeats = vehicle.Data.Capacity;
                Require(vehicle.RecoveredColorRendererCount > 0, label + " vehicle " + vehicle.name + " has no recovered color renderer binding.");
                Require(vehicle.RecoveredSeatAnchorCount >= expectedSeats, label + " vehicle " + vehicle.name + " has only " + vehicle.RecoveredSeatAnchorCount + " seat anchors for capacity " + expectedSeats + ".");
                Require(vehicle.RecoveredSeatVisualCount >= expectedSeats, label + " vehicle " + vehicle.name + " has only " + vehicle.RecoveredSeatVisualCount + " seat visuals for capacity " + expectedSeats + ".");
                Require(vehicle.RecoveredRoleAnchorCount >= expectedSeats, label + " vehicle " + vehicle.name + " has only " + vehicle.RecoveredRoleAnchorCount + " role anchors for capacity " + expectedSeats + ".");
                Require(vehicle.HasRecoveredDoor, label + " vehicle " + vehicle.name + " has no recovered door transform.");
                Require(vehicle.HasRecoveredRootAnimation, label + " vehicle " + vehicle.name + " has no recovered root legacy Animation.");
                Require(vehicle.HasRecoveredRoofAnimation, label + " vehicle " + vehicle.name + " has no recovered roof legacy Animation.");
                Require(vehicle.HasRecoveredProxyCollider, label + " vehicle " + vehicle.name + " has no recovered proxy collider.");
            }

            Debug.Log(label + " vehicle bindings validated for " + vehicles.Length + " vehicles.");
        }

        private static void RequireRendererShaders(Renderer[] renderers, string label)
        {
            var shaders = renderers
                .Where(r => r != null)
                .SelectMany(r => r.sharedMaterials)
                .Where(m => m != null && m.shader != null)
                .Select(m => m.shader)
                .Distinct()
                .ToArray();
            Require(shaders.Length > 0, label + " have no material shaders.");

            for (var i = 0; i < shaders.Length; i++)
            {
                var shaderPath = AssetDatabase.GetAssetPath(shaders[i]);
                if (string.IsNullOrEmpty(shaderPath) || !File.Exists(shaderPath))
                {
                    continue;
                }

                var source = File.ReadAllText(shaderPath);
                Require(source.IndexOf("DummyShaderTextExporter", StringComparison.OrdinalIgnoreCase) < 0,
                    label + " still use AssetRipper dummy shader at " + shaderPath + ".");
            }

            Debug.Log(label + " renderer shader chains: " + string.Join(", ", shaders.Select(s => s.name).Distinct().Take(8)) + ".");
        }

        private static GameObject FindSceneObject(string objectName)
        {
            return Resources.FindObjectsOfTypeAll<GameObject>()
                .FirstOrDefault(go => go != null && go.name == objectName && !EditorUtility.IsPersistent(go));
        }

        private static void RequireHomePlayButton(GameObject login, int level, int hardType)
        {
            Require(login != null, "Cannot validate the recovered home play button under a missing UILogin root.");

            var playButton = FindDescendant(login.transform, "playBtn");
            Require(playButton != null, "UILogin playBtn was not found.");
            var content = FindDirectChild(playButton, "Content") ?? playButton;
            var simple = FindDirectChild(content, "simple");
            var hard = FindDirectChild(content, "hard");
            Require(simple != null, "UILogin playBtn simple branch was not recovered.");
            Require(hard != null, "UILogin playBtn hard branch was not recovered.");

            var expectHard = hardType >= 3;
            Require(simple.gameObject.activeSelf == !expectHard,
                "UILogin simple play button active state does not match LevelData.m_LevelHardType=" + hardType + ".");
            Require(hard.gameObject.activeSelf == expectHard,
                "UILogin hard play button active state does not match LevelData.m_LevelHardType=" + hardType + ".");

            var activeBranch = expectHard ? hard : simple;
            var levelText = FindDirectChild(activeBranch, "level")?.GetComponentInChildren<TMP_Text>(true);
            Require(levelText != null && levelText.text == "Level " + level.ToString(),
                "UILogin playBtn level text was not refreshed from LevelData. Actual=" + (levelText == null ? "(null)" : levelText.text) + ".");
            if (expectHard)
            {
                var diffText = FindDirectChild(hard, "diff")?.GetComponentInChildren<TMP_Text>(true);
                var expectedDiff = hardType >= 4 ? "Super Hard" : "Hard";
                Require(diffText != null && diffText.text == expectedDiff,
                    "UILogin playBtn difficulty text was not refreshed from LevelData. Actual=" + (diffText == null ? "(null)" : diffText.text) + ".");
            }
        }

        private static void RequireScreenSpaceCameraAssignments(GameObject root)
        {
            Require(root != null, "Cannot validate UI camera assignment under a missing UIRoot.");
            var cameraCanvases = root.GetComponentsInChildren<Canvas>(true)
                .Where(canvas => canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera)
                .ToArray();
            for (var i = 0; i < cameraCanvases.Length; i++)
            {
                Require(cameraCanvases[i].worldCamera != null,
                    "Recovered ScreenSpaceCamera canvas '" + cameraCanvases[i].name + "' has no UI Camera assignment.");
            }
        }

        private static void RequireClockPointerRecovered(Transform root, string label)
        {
            Require(root != null, "Cannot validate a clock pointer under a missing " + label + " root.");
            var clocks = root.GetComponentsInChildren<Transform>(true)
                .Where(t => t != null && (t.name == "ClockIdle" || t.name == "Prf_ClockIdle"))
                .ToArray();
            Require(clocks.Length > 0, label + " is missing the recovered ClockIdle/Prf_ClockIdle timer node.");

            for (var i = 0; i < clocks.Length; i++)
            {
                var clock = clocks[i];
                var pointer = FindDirectChild(clock, "Image");
                Require(pointer != null, label + " clock '" + clock.name + "' is missing the original pointer Image child.");

                var rect = pointer as RectTransform;
                Require(rect != null, label + " clock pointer Image is not a RectTransform.");
                Require(Mathf.Abs(rect.sizeDelta.x - BusGoOriginalFlowController.RecoveredClockPointerWidth) <= 0.5f
                        && Mathf.Abs(rect.sizeDelta.y - BusGoOriginalFlowController.RecoveredClockPointerHeight) <= 0.5f,
                    label + " clock pointer should use the recovered native sprite size "
                    + BusGoOriginalFlowController.RecoveredClockPointerWidth.ToString("0.#") + "x"
                    + BusGoOriginalFlowController.RecoveredClockPointerHeight.ToString("0.#")
                    + ", actual=" + rect.sizeDelta + ".");
                Require(Mathf.Abs(rect.pivot.x - 0.5f) <= 0.01f && Mathf.Abs(rect.pivot.y - 0.234f) <= 0.01f,
                    label + " clock pointer pivot should be restored to the original sprite rotation pivot.");
                Require(Mathf.Abs(rect.localScale.x - 1f) <= 0.01f && Mathf.Abs(rect.localScale.y - 1f) <= 0.01f,
                    label + " clock pointer should not be enlarged through localScale.");

                var image = pointer.GetComponent<Image>();
                Require(image != null && image.sprite != null, label + " clock pointer has no sprite-backed Image.");
                Require(image.preserveAspect, label + " clock pointer Image should preserve the original sprite aspect ratio.");
            }
        }

        private static void RequireDailyBonusPopupRecovered(GameObject root)
        {
            Require(root != null, "Cannot validate a missing UIDailyBonus popup.");
            RequireHomeFeatureButton(root, BusGoRecoveredHomeFeatureAction.DailyBonusClaim, 0);
            RequireHomeFeatureButton(root, BusGoRecoveredHomeFeatureAction.DailyBonusAdClaim, 0);

            var expectedCounts = new[] { "\u00D720", "\u00D71", "\u00D730", "\u00D71", "\u00D780", "\u00D71", "\u00D7135" };
            for (var i = 0; i < expectedCounts.Length; i++)
            {
                var dayName = "Day" + (i + 1).ToString();
                var day = FindDescendant(root.transform, dayName);
                Require(day != null, "UIDailyBonus is missing original day node " + dayName + ".");

                if (i < 6)
                {
                    var expectedTitle = "Day " + (i + 1).ToString();
                    var titleY = FindDirectChild(day, "TitleY")?.GetComponentInChildren<TMP_Text>(true);
                    var titleB = FindDirectChild(day, "TitleB")?.GetComponentInChildren<TMP_Text>(true);
                    Require((titleY != null && titleY.text == expectedTitle) || (titleB != null && titleB.text == expectedTitle),
                        "UIDailyBonus " + dayName + " title was not refreshed. Expected=" + expectedTitle + ".");
                }

                var count = (i == 6 ? FindDirectChild(day, "Text") : FindDescendant(day, "Count"))?.GetComponentInChildren<TMP_Text>(true);
                Require(count != null && count.text == expectedCounts[i],
                    "UIDailyBonus " + dayName + " count should match ConfDailyBonus.asset. Expected="
                    + expectedCounts[i] + ", Actual=" + (count == null ? "(null)" : count.text) + ".");

                Require(FindDescendant(day, "Checked") != null, "UIDailyBonus " + dayName + " is missing original Checked state node.");
                Require(FindDescendant(day, "Mask") != null, "UIDailyBonus " + dayName + " is missing original Mask highlight node.");
            }
        }

        private static void RequireDailyTaskPopupRecovered(GameObject root)
        {
            Require(root != null, "Cannot validate a missing UIDailyTask popup.");
            Require(FindPath(root.transform, "Panel/DailyItems/Daily/1/Gift") != null,
                "UIDailyTask daily reward slot should be recovered from DailyItems/Daily/1/Gift.");
            Require(FindPath(root.transform, "Panel/WeeklyItems/Weekly/1/Gift") != null,
                "UIDailyTask weekly reward slot should be recovered from WeeklyItems/Weekly/1/Gift.");
            RequireRewardSlot(root, "Panel/DailyItems/Daily/1/Gift", "30", BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim, 0);
            RequireRewardSlot(root, "Panel/DailyItems/Daily/2/Gift", "60", BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim, 1);
            RequireRewardSlot(root, "Panel/DailyItems/Daily/3/Gift", "100", BusGoRecoveredHomeFeatureAction.DailyTaskRewardClaim, 2);
            RequireRewardSlot(root, "Panel/WeeklyItems/Weekly/1/Gift", "150", BusGoRecoveredHomeFeatureAction.WeeklyTaskRewardClaim, 0);
            RequireRewardSlot(root, "Panel/WeeklyItems/Weekly/2/Gift", "300", BusGoRecoveredHomeFeatureAction.WeeklyTaskRewardClaim, 1);
            RequireRewardSlot(root, "Panel/WeeklyItems/Weekly/3/Gift", "500", BusGoRecoveredHomeFeatureAction.WeeklyTaskRewardClaim, 2);
            RequireTaskItem(root, "Panel/DailyItems", "Item2", BusGoRecoveredHomeFeatureAction.DailyTaskClaim, 1, "5", "5", true, false);
            RequireTaskItem(root, "Panel/DailyItems", "Item4", BusGoRecoveredHomeFeatureAction.DailyTaskClaim, 2, "0", "5", false, true);
            RequireDailyTaskScrollRecovered(root, "Panel/DailyItems/ScrollView");
            RequireDailyTaskScrollRecovered(root, "Panel/WeeklyItems/ScrollView");
            var bubbles = root.GetComponentsInChildren<Transform>(true)
                .Where(t => t != null && t.name == "bubble")
                .ToArray();
            Require(bubbles.Length >= 6, "UIDailyTask should preserve original reward bubble nodes for daily and weekly chests.");
            Require(bubbles.All(t => !t.gameObject.activeSelf),
                "UIDailyTask reward bubbles should be hidden by default; original TaskRewardBubble.anim only reveals them transiently.");
            RequireDailyTaskTab(root, false);
        }

        private static void RequireDailyTaskScrollRecovered(GameObject root, string scrollPath)
        {
            var scrollView = FindPath(root.transform, scrollPath);
            Require(scrollView != null, "UIDailyTask is missing original scroll view " + scrollPath + ".");
            var viewport = FindDirectChild(scrollView, "Viewport");
            var content = viewport == null ? null : FindDirectChild(viewport, "Content");
            Require(viewport != null && content != null, "UIDailyTask " + scrollPath + " is missing Viewport/Content.");
            Require(viewport.GetComponent<RectMask2D>() != null,
                "UIDailyTask " + scrollPath + " viewport should have recovered clipping so task rows do not render under the tab buttons.");
            var scrollRect = scrollView.GetComponent<ScrollRect>();
            var viewportRect = viewport as RectTransform;
            var contentRect = content as RectTransform;
            Require(scrollRect != null && scrollRect.viewport == viewportRect && scrollRect.content == contentRect,
                "UIDailyTask " + scrollPath + " should have a recovered ScrollRect bound to its original Viewport/Content.");
        }

        private static void RequireRewardSettlementPopupRecovered(GameObject root, bool chest, int minItems, string expectedSourcePrefix)
        {
            Require(root != null && root.activeInHierarchy,
                "Expected recovered " + (chest ? "UIRewardChest" : "UIReward") + " settlement popup for " + expectedSourcePrefix + ".");
            Require(root.GetComponentsInChildren<BusGoOriginalUiButton>(true)
                    .Any(button => button != null && button.Action == BusGoOriginalUiAction.CloseRewardPopup),
                root.name + " is not bound to the recovered reward-popup close action.");

            var state = root.GetComponent<BusGoRecoveredRewardSettlementState>();
            Require(state != null, root.name + " is missing recovered reward settlement state.");
            Require(state.Count >= minItems, root.name + " should display at least " + minItems + " reward item(s). Actual=" + (state == null ? -1 : state.Count) + ".");
            Require(state.Source != null && state.Source.StartsWith(expectedSourcePrefix, StringComparison.Ordinal),
                root.name + " source should start with " + expectedSourcePrefix + ". Actual=" + (state == null ? "(null)" : state.Source) + ".");

            var expectedOpenClip = chest ? "UIChestPopIn" : "ManyProp_Open";
            var openAnimations = root.GetComponentsInChildren<Animation>(true)
                .Where(animation => animation != null && animation[expectedOpenClip] != null)
                .ToArray();
            Require(openAnimations.Length > 0,
                root.name + " should preserve and play the original legacy open animation '" + expectedOpenClip + "'.");
            Require(openAnimations.Any(animation => animation.clip != null && animation.clip.name == expectedOpenClip),
                root.name + " did not assign the original open animation as the active legacy clip.");

            var flyProps = root.GetComponentsInChildren<Transform>(true)
                .Where(t => t != null && t.name == "FlyProp" && t.gameObject.activeInHierarchy)
                .ToArray();
            Require(flyProps.Length >= minItems,
                root.name + " should instantiate recovered FlyProp reward item visuals. Expected at least " + minItems + ", actual=" + flyProps.Length + ".");
            for (var i = 0; i < flyProps.Length; i++)
            {
                var text = FindDescendant(flyProps[i], "num")?.GetComponentInChildren<TMP_Text>(true);
                Require(text != null && !string.IsNullOrWhiteSpace(text.text),
                    root.name + " FlyProp item " + i + " has no visible reward amount text.");
                var icon = FindDescendant(flyProps[i], "Image")?.GetComponent<Image>()
                    ?? FindDescendant(flyProps[i], "Icon")?.GetComponent<Image>();
                Require(icon != null && icon.sprite != null,
                    root.name + " FlyProp item " + i + " has no sprite-backed reward icon.");
            }

            if (chest)
            {
                var open = FindDescendant(root.transform, "Open");
                var fxOpen = FindDescendant(root.transform, "FX_Open");
                Require(open != null && open.gameObject.activeSelf, "UIRewardChest should show the recovered opened chest node.");
                Require(fxOpen != null && fxOpen.gameObject.activeSelf, "UIRewardChest should activate recovered FX_Open during settlement.");
            }
        }

        private static void RequirePrizeWheelPopupRecovered(GameObject root, bool adReady)
        {
            Require(root != null, "Cannot validate a missing UIPrizeWheel popup.");
            RequireClockPointerRecovered(root.transform, "UIPrizeWheel");

            var dial = FindDescendant(root.transform, "dial");
            Require(dial != null, "UIPrizeWheel is missing the original wheel/dial transform.");

            var expectedCounts = new[] { "15", "1", "125", "1", "60", "1" };
            for (var i = 0; i < expectedCounts.Length; i++)
            {
                var textNode = FindDescendant(root.transform, "Text" + (i + 1).ToString());
                var text = textNode == null ? null : textNode.GetComponentInChildren<TMP_Text>(true);
                Require(text != null && text.text == expectedCounts[i],
                    "UIPrizeWheel reward Text" + (i + 1).ToString() + " should match ConfPrizeWheel.asset. Expected="
                    + expectedCounts[i] + ", Actual=" + (text == null ? "(null)" : text.text) + ".");
            }

            var spin = FindDescendant(root.transform, "spin");
            Require(spin != null, "UIPrizeWheel is missing the recovered spin group.");
            Require(FindDescendant(spin, "green") != null && FindDescendant(spin, "gray") != null,
                "UIPrizeWheel spin button is missing its original green/gray state nodes.");
            RequireHomeFeatureButton(root, BusGoRecoveredHomeFeatureAction.PrizeWheelSpin, 0);

            var adSpin = FindDescendant(root.transform, "adSpin");
            var adSpinGray = FindDescendant(root.transform, "adSpinGray");
            Require(adSpin != null && adSpinGray != null, "UIPrizeWheel is missing adSpin/adSpinGray state groups.");
            Require(adSpin.gameObject.activeSelf == adReady,
                "UIPrizeWheel adSpin active state should follow AdsManager.IsRewardedAdReady. Expected=" + adReady + ".");
            Require(adSpinGray.gameObject.activeSelf == !adReady,
                "UIPrizeWheel adSpinGray active state should be the inverse of adSpin. Expected=" + (!adReady) + ".");
            RequireHomeFeatureButton(root, BusGoRecoveredHomeFeatureAction.PrizeWheelAdSpin, 0);

            var countdown = FindDescendant(root.transform, "countdownTxt")?.GetComponentInChildren<TMP_Text>(true);
            Require(countdown != null && !string.IsNullOrWhiteSpace(countdown.text), "UIPrizeWheel countdownTxt was not refreshed.");
            if (!adReady)
            {
                Require(countdown.text == "No Ad", "UIPrizeWheel should show No Ad while the recovered null ad SDK is not ready.");
            }
        }

        private static void RequireRewardSlot(GameObject root, string path, string expectedRequirement, BusGoRecoveredHomeFeatureAction action, int index)
        {
            var gift = FindPath(root.transform, path);
            Require(gift != null, "UIDailyTask reward slot missing at " + path + ".");
            var threshold = FindDirectChild(gift, "Text")?.GetComponentInChildren<TMP_Text>(true);
            Require(threshold != null && threshold.text == expectedRequirement,
                "UIDailyTask reward threshold at " + path + " should be " + expectedRequirement + " from ConfDailyTask.asset. Actual=" + (threshold == null ? "(null)" : threshold.text) + ".");
            Require(gift.GetComponentsInChildren<BusGoRecoveredHomeFeatureButton>(true)
                    .Any(button => button != null && button.Action == action && button.Index == index),
                "UIDailyTask reward slot at " + path + " is not bound to " + action + "[" + index + "].");
        }

        private static void RequireTaskItem(
            GameObject root,
            string sectionPath,
            string itemName,
            BusGoRecoveredHomeFeatureAction action,
            int index,
            string expectedCur,
            string expectedTarget,
            bool expectClaimable,
            bool expectLocked)
        {
            var section = FindPath(root.transform, sectionPath);
            Require(section != null, "UIDailyTask is missing section " + sectionPath + ".");
            var item = FindDescendant(section, itemName);
            Require(item != null, "UIDailyTask is missing original task slot " + sectionPath + "/" + itemName + ".");
            Require(item.GetComponentsInChildren<BusGoRecoveredHomeFeatureButton>(true)
                    .Any(button => button != null && button.Action == action && button.Index == index),
                "UIDailyTask " + itemName + " is not bound to " + action + "[" + index + "].");

            var cur = FindDescendant(item, "cur")?.GetComponentInChildren<TMP_Text>(true);
            var target = FindDescendant(item, "target1")?.GetComponentInChildren<TMP_Text>(true);
            Require(cur != null && cur.text == expectedCur,
                "UIDailyTask " + itemName + " current progress should be " + expectedCur + ". Actual=" + (cur == null ? "(null)" : cur.text) + ".");
            Require(target != null && target.text == expectedTarget,
                "UIDailyTask " + itemName + " target should be " + expectedTarget + ". Actual=" + (target == null ? "(null)" : target.text) + ".");

            var btn = FindDescendant(item, "Btn");
            var group = btn == null ? null : btn.GetComponent<CanvasGroup>();
            Require(group != null && group.interactable == expectClaimable && group.blocksRaycasts == expectClaimable,
                "UIDailyTask " + itemName + " button interactable state does not match claimable=" + expectClaimable + ".");

            var lockRoot = FindDescendant(item, "lock");
            Require(lockRoot != null && lockRoot.gameObject.activeSelf == expectLocked,
                "UIDailyTask " + itemName + " lock state does not match the recovered unlock level. ExpectedLocked=" + expectLocked + ".");
        }

        private static void ClickDailyTaskTab(GameObject root, string tabName)
        {
            Require(root != null, "Cannot click a daily task tab under a missing UIDailyTask root.");
            var tab = FindDescendant(root.transform, tabName);
            Require(tab != null, "UIDailyTask tab '" + tabName + "' was not found.");
            Require(tab.GetComponent<BusGoRecoveredDailyTaskTabButton>() != null,
                "UIDailyTask tab '" + tabName + "' is not bound to recovered tab routing.");
            var originalButton = tab.GetComponent<BusGoOriginalUiButton>();
            Require(originalButton == null || !originalButton.enabled,
                "UIDailyTask tab '" + tabName + "' is still routed as a generic DailyTask popup button.");

            var eventSystem = EventSystem.current ?? UnityEngine.Object.FindObjectOfType<EventSystem>();
            Require(eventSystem != null && eventSystem.gameObject.activeInHierarchy, "No active EventSystem is available for daily task tab routing.");
            var eventData = new PointerEventData(eventSystem);
            var executed = ExecuteEvents.Execute(tab.gameObject, eventData, ExecuteEvents.pointerClickHandler);
            Require(executed, "UIDailyTask tab '" + tabName + "' did not execute an IPointerClickHandler.");
        }

        private static void RequireDailyTaskTab(GameObject root, bool weekly)
        {
            var dailyItems = FindPath(root.transform, "Panel/DailyItems");
            var weeklyItems = FindPath(root.transform, "Panel/WeeklyItems");
            Require(dailyItems != null && weeklyItems != null, "UIDailyTask is missing DailyItems or WeeklyItems roots.");
            Require(dailyItems.gameObject.activeSelf == !weekly, "UIDailyTask DailyItems active state is wrong after tab switch.");
            Require(weeklyItems.gameObject.activeSelf == weekly, "UIDailyTask WeeklyItems active state is wrong after tab switch.");
            RequireCanvasGroupState(dailyItems, !weekly, "UIDailyTask DailyItems");
            RequireCanvasGroupState(weeklyItems, weekly, "UIDailyTask WeeklyItems");
            Require(FindSceneObject("UIDailyTask_OriginalFlow") == root,
                "UIDailyTask tab click reopened or replaced the popup instead of switching the existing tab.");
        }

        private static void RequireCanvasGroupState(Transform root, bool visible, string label)
        {
            var group = root.GetComponent<CanvasGroup>();
            Require(group != null, label + " should have a CanvasGroup after recovered tab binding.");
            Require(Mathf.Abs(group.alpha - (visible ? 1f : 0f)) <= 0.01f,
                label + " CanvasGroup alpha mismatch for visible=" + visible + ".");
            Require(group.interactable == visible && group.blocksRaycasts == visible,
                label + " CanvasGroup input state mismatch for visible=" + visible + ".");
        }

        private static int ReadLevelHardType(int level)
        {
            var path = "Assets/1_Res/Addr/Level/Data/" + level.ToString() + ".asset";
            if (!File.Exists(path))
            {
                return 0;
            }

            foreach (var line in File.ReadLines(path))
            {
                var trimmed = line.Trim();
                if (!trimmed.StartsWith("m_LevelHardType:", StringComparison.Ordinal))
                {
                    continue;
                }

                int value;
                return int.TryParse(trimmed.Substring("m_LevelHardType:".Length).Trim(), out value) ? value : 0;
            }
            return 0;
        }

        private static Transform FindDescendant(Transform root, string name)
        {
            return root == null ? null : root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == name);
        }

        private static Transform FindDirectChild(Transform root, string name)
        {
            if (root == null)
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

        private static void RequireBoundButton(GameObject root, string buttonName)
        {
            var match = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == buttonName);
            Require(match != null, "UIGame button '" + buttonName + "' was not found.");
            Require(match.gameObject.activeInHierarchy, "UIGame button '" + buttonName + "' is not active.");
            Require(match.GetComponent<BusGoOriginalUiButton>() != null, "UIGame button '" + buttonName + "' is not bound to OriginalFlow input.");
            var hasRaycastTarget = match.GetComponentsInChildren<Graphic>(true).Any(g => g != null && g.raycastTarget);
            Require(hasRaycastTarget, "UIGame button '" + buttonName + "' has no raycast target.");
        }

        private static void RequirePurchaseButton(GameObject root, BusGoRecoveredPurchaseProductType expected, params string[] buttonNames)
        {
            Require(root != null, "Cannot validate a purchase button under a missing UI root.");

            Transform match = null;
            for (var i = 0; i < buttonNames.Length && match == null; i++)
            {
                var buttonName = buttonNames[i];
                match = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == buttonName);
            }

            Require(match != null, "No requested purchase button was found under " + root.name + ": " + string.Join(", ", buttonNames) + ".");
            Require(match.gameObject.activeInHierarchy, "Purchase button '" + match.name + "' under " + root.name + " is not active.");
            var routed = match.GetComponent<BusGoOriginalPurchaseButton>();
            Require(routed != null, "Purchase button '" + match.name + "' under " + root.name + " is not bound to the recovered purchase service.");
            Require(routed.ProductType == expected, "Purchase button '" + match.name + "' under " + root.name + " routes to " + routed.ProductType + " but expected " + expected + ".");
            Require(match.GetComponentsInChildren<Graphic>(true).Any(g => g != null && g.raycastTarget), "Purchase button '" + match.name + "' under " + root.name + " has no raycast target.");
        }

        private static void RequirePropAcquireButton(GameObject root, BusGoRecoveredPropType expectedProp, BusGoRecoveredPropUseChannel expectedChannel, params string[] buttonNames)
        {
            Require(root != null, "Cannot validate a prop acquire button under a missing UI root.");

            Transform match = null;
            for (var i = 0; i < buttonNames.Length && match == null; i++)
            {
                var buttonName = buttonNames[i];
                match = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == buttonName);
            }

            Require(match != null, "No requested prop acquire button was found under " + root.name + ": " + string.Join(", ", buttonNames) + ".");
            Require(match.gameObject.activeInHierarchy, "Prop acquire button '" + match.name + "' under " + root.name + " is not active.");
            var routed = match.GetComponent<BusGoOriginalPropAcquireButton>();
            Require(routed != null, "Prop acquire button '" + match.name + "' under " + root.name + " is not bound to recovered UIProp routing.");
            Require(routed.PropType == expectedProp,
                "Prop acquire button '" + match.name + "' routes to " + routed.PropType + " but expected " + expectedProp + ".");
            Require(routed.Channel == expectedChannel,
                "Prop acquire button '" + match.name + "' uses channel " + routed.Channel + " but expected " + expectedChannel + ".");
            Require(match.GetComponentsInChildren<Graphic>(true).Any(g => g != null && g.raycastTarget), "Prop acquire button '" + match.name + "' under " + root.name + " has no raycast target.");
        }

        private static void RequireHomeFeatureButton(GameObject root, BusGoRecoveredHomeFeatureAction expectedAction, int expectedIndex)
        {
            Require(root != null, "Cannot validate a home feature button under a missing UI root.");
            var routed = root.GetComponentsInChildren<BusGoRecoveredHomeFeatureButton>(true)
                .FirstOrDefault(button => button != null && button.Action == expectedAction && button.Index == expectedIndex);
            Require(routed != null, "No recovered home feature button " + expectedAction + "[" + expectedIndex + "] was found under " + root.name + ".");
            Require(routed.GetComponentsInChildren<Graphic>(true).Any(g => g != null && g.raycastTarget),
                "Recovered home feature button " + expectedAction + "[" + expectedIndex + "] under " + root.name + " has no raycast target.");
        }

        private static void RequireButtonAction(GameObject root, string buttonName, BusGoOriginalUiAction expected)
        {
            var match = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == buttonName);
            Require(match != null, "Button '" + buttonName + "' was not found under " + root.name + ".");
            var routed = match.GetComponent<BusGoOriginalUiButton>();
            Require(routed != null, "Button '" + buttonName + "' under " + root.name + " is not routed to OriginalFlow input.");
            Require(routed.Action == expected, "Button '" + buttonName + "' under " + root.name + " routes to " + routed.Action + " but expected " + expected + ".");
        }

        private static void RequirePropCounter(GameObject root, string buttonName, int expected)
        {
            var button = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == buttonName);
            Require(button != null, "Prop button '" + buttonName + "' was not found under " + root.name + ".");
            var redPoint = button.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == "redPoint");
            Require(redPoint != null, "Prop button '" + buttonName + "' has no redPoint node.");
            Require(redPoint.gameObject.activeInHierarchy == (expected > 0), "Prop button '" + buttonName + "' redPoint active state does not match stock " + expected + ".");
            if (expected > 0)
            {
                var text = redPoint.GetComponentInChildren<TMP_Text>(true);
                Require(text != null && text.text == expected.ToString(), "Prop button '" + buttonName + "' redPoint text is not " + expected + ".");
            }
            var free = button.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == "free");
            Require(free == null || !free.gameObject.activeInHierarchy, "Prop button '" + buttonName + "' shows free/ad state while recovered stock is used.");
        }

        private static void RequirePropReceiveAnimation(GameObject root, string buttonName)
        {
            var button = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == buttonName);
            Require(button != null, "Prop button '" + buttonName + "' was not found under " + root.name + ".");
            var content = button.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == "Content");
            Require(content != null, "Prop button '" + buttonName + "' has no original Content animation node.");
            var animation = content.GetComponent<Animation>();
            Require(animation != null, "Prop button '" + buttonName + "' has no original legacy Animation component on Content.");
            var receive = animation["Receive"] ?? (animation.clip == null ? null : animation[animation.clip.name]);
            Require(receive != null, "Prop button '" + buttonName + "' legacy Animation does not contain the recovered Receive clip.");
            Require(animation.isPlaying || receive.enabled, "Prop button '" + buttonName + "' did not start its recovered Receive animation.");
            var fx = content.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == "FX");
            Require(fx != null, "Prop button '" + buttonName + "' has no recovered FX child controlled by Receive.anim.");
        }

        private static void ClickButton(GameObject root, params string[] buttonNames)
        {
            Require(root != null, "Cannot click a button under a missing UI root.");

            Transform match = null;
            for (var i = 0; i < buttonNames.Length && match == null; i++)
            {
                var buttonName = buttonNames[i];
                match = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t != null && t.name == buttonName);
            }

            Require(match != null, "No requested button was found under " + root.name + ": " + string.Join(", ", buttonNames) + ".");
            Require(match.gameObject.activeInHierarchy, "Button '" + match.name + "' under " + root.name + " is not active.");
            Require(match.GetComponent<BusGoOriginalUiButton>() != null, "Button '" + match.name + "' under " + root.name + " is not routed to OriginalFlow input.");
            Require(match.GetComponentsInChildren<Graphic>(true).Any(g => g != null && g.raycastTarget), "Button '" + match.name + "' under " + root.name + " has no raycast target.");

            var eventSystem = EventSystem.current ?? UnityEngine.Object.FindObjectOfType<EventSystem>();
            Require(eventSystem != null && eventSystem.gameObject.activeInHierarchy, "No active EventSystem is available for button click routing.");
            var rootName = root.name;
            var matchName = match.name;
            var eventData = new PointerEventData(eventSystem);
            var executed = ExecuteEvents.Execute(match.gameObject, eventData, ExecuteEvents.pointerClickHandler);
            Require(executed, "Button '" + matchName + "' under " + rootName + " did not execute an IPointerClickHandler.");
        }

        private static void ClickHomeFeatureButton(GameObject root, BusGoRecoveredHomeFeatureAction action, int index)
        {
            Require(root != null, "Cannot click a home feature button under a missing UI root.");
            var candidates = root.GetComponentsInChildren<BusGoRecoveredHomeFeatureButton>(true)
                .Where(candidate => candidate != null && candidate.Action == action && candidate.Index == index)
                .ToArray();
            var button = candidates.FirstOrDefault(candidate => candidate.gameObject.activeInHierarchy) ?? candidates.FirstOrDefault();
            Require(button != null, "No recovered home feature button " + action + "[" + index + "] was found under " + root.name + ".");
            Require(button.gameObject.activeInHierarchy, "Recovered home feature button " + action + "[" + index + "] under " + root.name + " is not active.");

            var eventSystem = EventSystem.current ?? UnityEngine.Object.FindObjectOfType<EventSystem>();
            Require(eventSystem != null && eventSystem.gameObject.activeInHierarchy, "No active EventSystem is available for home feature click routing.");
            var eventData = new PointerEventData(eventSystem);
            var executed = ExecuteEvents.Execute(button.gameObject, eventData, ExecuteEvents.pointerClickHandler);
            Require(executed, "Recovered home feature button " + action + "[" + index + "] under " + root.name + " did not execute an IPointerClickHandler.");
        }

        private static void RequirePopup(string objectName, string sourceLabel)
        {
            var popup = FindSceneObject(objectName);
            Require(popup != null && popup.activeInHierarchy, "Expected " + objectName + " to open from " + sourceLabel + ".");
            RequireVisibleUi(popup, objectName, false);
        }

        private static TMP_Text[] RequireVisibleUi(GameObject root, string label, bool requireText)
        {
            var texts = root.GetComponentsInChildren<TMP_Text>(true);
            if (requireText)
            {
                Require(texts.Any(t => t != null && !string.IsNullOrWhiteSpace(t.text)), label + " has no non-empty TMP text.");
            }
            var visibleTexts = texts
                .Where(t => t != null && t.gameObject.activeInHierarchy && t.enabled && IsVisibleThroughCanvasGroups(t.transform) && !string.IsNullOrWhiteSpace(t.text))
                .ToArray();
            if (requireText)
            {
                Require(visibleTexts.Length > 0, label + " has no active visible TMP text.");
            }
            RequireTmpRenderChains(visibleTexts, label);

            var graphics = root.GetComponentsInChildren<Graphic>(true);
            Require(graphics.Length > 0, label + " has no recovered UI graphics.");
            Require(graphics.Count(g => g != null && g.raycastTarget) > 0, label + " has no UI raycast targets.");
            var visibleSpriteImages = root.GetComponentsInChildren<Image>(true)
                .Where(i => i != null && i.gameObject.activeInHierarchy && i.enabled && i.sprite != null && i.color.a > 0.01f && IsVisibleThroughCanvasGroups(i.transform))
                .ToArray();
            Require(visibleSpriteImages.Length > 0, label + " has no active visible sprite images; UI prefab sprites are not being displayed.");
            Debug.Log(label + " visible UI: texts=" + visibleTexts.Length + ", spriteImages=" + visibleSpriteImages.Length + ".");
            return texts;
        }

        private static void RequireTmpRenderChains(TMP_Text[] visibleTexts, string label)
        {
            for (var i = 0; i < visibleTexts.Length; i++)
            {
                var text = visibleTexts[i];
                if (text == null)
                {
                    continue;
                }

                Require(text.font != null, label + " TMP text '" + text.name + "' has no font asset.");
                Require(text.font.atlasTexture != null, label + " TMP text '" + text.name + "' has no font atlas texture.");
                Require(text.fontSharedMaterial != null, label + " TMP text '" + text.name + "' has no shared material.");
                Require(text.fontSharedMaterial.shader != null, label + " TMP text '" + text.name + "' has no material shader.");
                Require(text.fontSharedMaterial.shader.name.IndexOf("TextMeshPro", StringComparison.OrdinalIgnoreCase) >= 0,
                    label + " TMP text '" + text.name + "' uses non-TMP shader '" + text.fontSharedMaterial.shader.name + "'.");

                var shaderPath = AssetDatabase.GetAssetPath(text.fontSharedMaterial.shader);
                if (!string.IsNullOrEmpty(shaderPath) && File.Exists(shaderPath))
                {
                    var shaderSource = File.ReadAllText(shaderPath);
                    Require(shaderSource.IndexOf("DummyShaderTextExporter", StringComparison.OrdinalIgnoreCase) < 0,
                        label + " TMP text '" + text.name + "' still uses AssetRipper dummy shader at " + shaderPath + ".");
                    Require(shaderSource.IndexOf("Blend One OneMinusSrcAlpha", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            shaderSource.IndexOf("Blend SrcAlpha OneMinusSrcAlpha", StringComparison.OrdinalIgnoreCase) >= 0,
                        label + " TMP text '" + text.name + "' shader is not configured for transparent UI text: " + shaderPath + ".");
                }

                text.ForceMeshUpdate(true, true);
                Require(text.textInfo != null && text.textInfo.characterCount > 0,
                    label + " TMP text '" + text.name + "' did not generate visible character geometry.");
            }

            if (visibleTexts.Length > 0)
            {
                var materialSummary = string.Join(", ", visibleTexts
                    .Where(t => t != null && t.font != null && t.fontSharedMaterial != null && t.fontSharedMaterial.shader != null)
                    .Select(t => t.font.name + "/" + t.fontSharedMaterial.shader.name)
                    .Distinct()
                    .Take(8));
                Debug.Log(label + " TMP render chains: " + materialSummary + ".");
            }
        }

        private static bool IsVisibleThroughCanvasGroups(Transform transform)
        {
            var current = transform;
            while (current != null)
            {
                var group = current.GetComponent<CanvasGroup>();
                if (group != null && group.alpha <= 0.01f)
                {
                    return false;
                }
                current = current.parent;
            }
            return true;
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }
    }
}
