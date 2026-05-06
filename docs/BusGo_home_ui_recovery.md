# Bus Go 主界面功能还原说明

## 逆向证据

- 主界面入口来自 `Assets/1_Res/Addr/UI/Login/UILogin.prefab`，按钮包括 `DailyBonusBtn`、`DailyRewardBtn`、`DailyTaskBtn`、`PrizeWheelBtn`、`Collection`、`AdRemoveBtn`、`AdPackBtn`、`SaleBtn`、`CheerPackBtn`。
- 原始 Addressables 名字来自 IL2CPP dump 的 `MGECLCGBKBJ`，包含 `UIDailyBonus`、`UIDailyTask`、`UIDailyReward`、`UIPrizeWheel`、`UIReward`、`UIRewardChest`。
- 奖励枚举来自原包 `HIOHBFIPBMA`：`Coins=0`、`Rearrange=1`、`Sort=2`、`Vip=3`。恢复层把 `prop=0` 按金币处理，不按道具处理。
- 任务枚举来自原包 `BLMAEAOEILK`：`Passenger=0`、`Win=1`、`Parking=2`、`SortCar=3`、`SortPassenger=4`、`Helicopter=5`、`Revival=6`。
- 转盘配置来自 `Assets/1_Res/Addr/Config/ConfPrizeWheel.asset`：6 个奖励分别为金币 15、Sort 1、金币 125、Rearrange 1、金币 60、Vip 1；`firstSpin=5`、`spin=10`、`cd=43200`。
- 任务配置来自 `Assets/1_Res/Addr/Config/ConfDailyTask.asset`：每日/每周任务、星数和宝箱奖励。每日宝箱阈值是 `30/60/100`，每周宝箱阈值是 `150/300/500`。
- 签到配置来自 `Assets/1_Res/Addr/Config/ConfDailyBonus.asset`：Day1..Day7 奖励为金币 20、Rearrange 1、金币 30、Vip 1、金币 80、Sort 1、金币 135。
- 奖励结算入口来自 `JPACHLAAKFL.NLCCOFIFEPG(List<RewardPropItem>, string, int, Action)`，原始弹窗常量是 `MGECLCGBKBJ.JNNDJEDKJBO = "UIReward"` 和 `MGECLCGBKBJ.LPLFHIAJGEH = "UIRewardChest"`。
- 奖励结算 prefab 和素材来自 `Assets/1_Res/Addr/UI/DailyBonus/UIReward.prefab`、`Assets/1_Res/Addr/UI/DailyBonus/UIRewardChest.prefab`、`Assets/GameObject/FlyProp.prefab`、`Assets/AnimationClip/Reward.anim`、`Assets/AnimationClip/UIChestPopIn.anim`。
- `UIReward.prefab` 和 `UIRewardChest.prefab` 的 legacy `Animation` 组件在 AssetRipper 导出后 `m_Animation`/默认 `clip` 为空，但 `m_Animations` 列表仍保留原版打开动画：普通奖励是 `ManyProp_Open`，宝箱奖励是 `UIChestPopIn`。运行时需要从 animation state 列表恢复 active clip 后再播放。
- `UIDailyTask.prefab` 保留了 `Panel/DailyItems/ScrollView/Viewport/Content` 和周任务对应层级；`TaskRewardBubble.anim` 证明 `bubble` 是领取宝箱时短暂显示的动画节点，不应该默认常驻覆盖任务行。
- 关卡开始按钮字段来自 `HomePlayBtn`：`simpleBtn`、`hardBtn`、`levelTxtSimple`、`levelTxtHard`、`diffTxt`。难度取 `Assets/1_Res/Addr/Level/Data/{level}.asset` 的 `m_LevelHardType`，例如 `456.asset` 是 `0`，所以应走 simple 分支，prefab 残留的 `Hard` 文本不是运行时真值。
- 主界面中心车辆来自 `Assets/1_Res/Addr/UI/Festival/Normal/Bg0.prefab` 的 `car` 子节点，使用 `SkeletonAnimation` 和 `MeshRenderer`，需要把 `ScreenSpaceCamera` Canvas 重新绑定到场景 `UI Camera`。
- 原始 UI 根来自 `Assets/1_Res/Addr/UI/Root/UIRoot.prefab`：`Bg` canvas sorting order 为 `0`，`Main` 为 `200`，`Middle` 为 `300`，`Shield` 原本是透明且不拦截 raycast。登录主菜单需要把 `Bg0` 挂回 `UIRoot/Bg`，把 `UILogin` 放在 `UIRoot/Main`，并补一个透明全屏 UI raycast blocker，避免空白区域点击穿透到 3D 车辆。
- 时间图标来自 `ClockIdle/Prf_ClockIdle`：父时钟 sprite `sxy_icon_zb` 约 `80x84`，子指针 sprite `sxy_icon_zz` 约 `16x30`，pivot y 约 `0.234`。当前巨大指针的原因是 AssetRipper prefab 把子 `Image` 也保成了 `80x84`，把小指针拉成了整块时钟大小。

## 原始链路边界

- `UIDailyTask.cs.meta`、`UIPrizeWheel.cs.meta`、`UIReward.cs.meta`、`UIRewardChest.cs.meta` 的脚本 GUID 没有挂回对应 prefab，prefab 上只剩 Unity UI、`ButtonCustomized` 等组件。也就是说弹窗驱动 MonoBehaviour 的序列化字段丢失了。
- 已准确恢复：配置数值、prefab 节点路径、按钮分组、奖励发放、广告回调入口、任务/宝箱阈值、签到奖励、结算弹窗 Addressables 路由、关卡按钮分支、时钟指针 sprite 尺寸。
- 等价重接：`UIReward` / `UIRewardChest` 的原 MonoBehaviour 丢失，因此运行时用原 prefab、原 `FlyProp`、原奖励枚举和原弹窗常量重接结算展示及点击关闭；这不是截图补丁，而是基于原路由和原素材的等价驱动。
- 已准确恢复：结算弹窗路由仍走 `UIReward` / `UIRewardChest`，并根据 prefab 内保留的 legacy animation state 恢复打开动画。这个问题不是弹窗接错，而是默认 `clip` 为空时旧播放工具没有从 `m_Animations` 里选择原始打开 clip。
- 等价重接：`UIDailyTask` 的 ScrollView 层级还在，但裁剪/滚动组件在恢复项目里不可用，运行时补回 `RectMask2D` 和 `ScrollRect`，绑定到原 `Viewport/Content`，防止任务行穿到下方 tab 按钮下面。
- 等价推断：转盘旋转动画使用原字段名 `m_NumOfAnimRotate`、`m_RotateAnimTime`、`m_RotateEndWaitTime` 的恢复常量，但具体序列化数值在 AssetRipper prefab 表面不可得，目前用 `3 圈 / 1.2s / 0.15s` 做运行等价动画。
- 不可得：任务星星飞行动画曲线、转盘精确 easing 曲线、原广告 SDK 的第三方初始化参数。后续如果能重新打开 native IDB 或拿到原 APK 的完整符号/热更资源，再把这些从 native 或完整资源里补成精确值。

## 当前实现

- `Assets/BusGoRuntime/Scripts/OriginalFlow/BusGoRecoveredHomeFeatures.cs` 负责解析 YAML 配置、维护恢复层 PlayerPrefs 存档、提供广告/IAP 空 SDK 接口。
- `Assets/BusGoRuntime/Scripts/OriginalFlow/BusGoOriginalFlowController.cs` 负责主界面、签到、每日奖励、任务、转盘、商品、VIP pass、道具和广告回调链路。
- `BusGoRecoveredNullAdSdk` 现在返回“广告未就绪”，不会伪装广告成功，也不会发奖励。这样广告 SDK 没接时 UI 能正常打开和点击，但广告奖励不会凭空发放。
- `UIPrizeWheel` 现在按原分组绑定 `spin`、`adSpin`、`adSpinGray`，广告未就绪时走灰态 `adSpinGray` 并显示 `No Ad` 倒计时文本，免费进度满时才走 `spin`。
- `UIDailyTask` 现在按原路径填充 `Panel/DailyItems/Daily/{1..3}/Gift`、`Panel/WeeklyItems/Weekly/{1..3}/Gift`，任务槽位按原 prefab 的 `Item1`、`Item2`、`Item4`、`Item5`、`Item6`、`Item7` 绑定，不再假设存在 `Item3`。
- 日/周任务切换绑定到同一个弹窗内的 tab 状态，不再重新打开任务弹窗；`DailyItems` 和 `WeeklyItems` 同时控制 active、CanvasGroup alpha、interactable、blocksRaycasts。
- `UIDailyTask` 打开时会隐藏所有默认激活的 `bubble` 节点，并恢复每日/每周 `ScrollView` 的裁剪和滚动绑定，避免奖励气泡和任务行压到 tab 区域。
- 签到、每日奖励、任务宝箱、转盘免费奖励现在都会走结算层：普通奖励弹 `UIReward_OriginalFlow`，任务宝箱弹 `UIRewardChest_OriginalFlow`，结算项使用 `FlyProp` 和 `HIOHBFIPBMA` 奖励枚举映射出来的图标/数量。
- 所有打开的主界面和弹窗都会归一化 `ClockIdle/Prf_ClockIdle` 的子指针：尺寸 `16x30`，pivot `(0.5, 0.234)`，`preserveAspect=true`，避免指针被拉成大圆片。
- 主菜单显示时会启用 `RecoveredHomeInputBlocker`，它位于 `UILogin_OriginalFlow` 的首个子节点、透明但 `raycastTarget=true`；具体按钮仍由原 prefab 按钮节点接收点击，空白区域只拦截 UI 输入，不会再打到车辆或停车位代理。

## 广告 SDK 接入方式

保留恢复层接口：

```csharp
internal interface IBusGoRecoveredAdSdk
{
    bool IsRewardedAdReady(string placement);
    void ShowRewardedAd(string placement, Action<bool, string> completed);
}
```

新增真实实现，例如 `BusGoIronSourceAdSdk`。原包广告入口证据：

- `Framework.ForRuntime.AdsModule.AdsManager.ShowRewardedAd(string, UnityAction<bool>)`
- `Framework.ForRuntime.AdsModule.AdsManager.IsRewardedAdReady()`
- `ADVideoMgr.showADVideo(string, Action reward, Action close, Action opening)`
- `ADVideoMgr.hasAdVideo`

然后把控制器里的空实现：

```csharp
private readonly BusGoRecoveredAdService adService = new BusGoRecoveredAdService(new BusGoRecoveredNullAdSdk());
```

替换为真实 SDK：

```csharp
private readonly BusGoRecoveredAdService adService = new BusGoRecoveredAdService(new BusGoIronSourceAdSdk());
```

当前恢复层使用的激励广告 placement：

- `UIProp.SortCar`
- `UIProp.SortPassenger`
- `UIProp.Vip`
- `DailyBonus`
- `DailyReward.{index}`
- `PrizeWheel.AdSpin`

接入原则：`IsRewardedAdReady` 控制按钮灰态；`ShowRewardedAd` 只有在真实看完广告并回调 `completed(true, null)` 后才发奖励。关闭、失败、无填充都必须回调 `false`。

## 验证

- `ValidateOriginalFlowMain` 覆盖主界面、游戏 HUD、场景启动、车辆/乘客基础绑定、关卡开始按钮 simple/hard 分支、ScreenSpaceCamera 绑定、中心 Spine 车辆、时间指针尺寸。
- `ValidateOriginalFlowUiClickRouting` 覆盖设置、商品、签到、每日奖励、任务日/周切换、任务领取、任务宝箱、奖励结算弹窗、转盘广告灰态、转盘免费抽奖、VIP pass、道具广告入口。
- 广告 SDK 未接时，验证器会确认转盘广告点击不发奖励；免费进度满足时才允许免费转盘发放 `ConfPrizeWheel.asset` 中的奖励。
- 2026-05-06 batchmode 已通过：`Logs/unity_validate_original_flow_main_20260506_codex_menu_anim7.log` 和 `Logs/unity_validate_original_flow_ui_click_routing_20260506_codex_menu_anim.log`。验证覆盖 `UIRoot/Bg` 中心车、主菜单输入遮罩、开始后释放世界输入、普通奖励 `ManyProp_Open` 和宝箱奖励 `UIChestPopIn` 的 active clip 恢复。
