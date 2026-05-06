using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace BusGo.Runtime
{
    public enum BusGoRecoveredDailyTaskType
    {
        Passenger = 0,
        Win = 1,
        Parking = 2,
        SortCar = 3,
        SortPassenger = 4,
        Helicopter = 5,
        Revival = 6
    }

    public enum BusGoRecoveredHomeFeatureAction
    {
        DailyBonusClaim,
        DailyBonusAdClaim,
        DailyRewardClaim,
        DailyRewardAdClaim,
        DailyTaskClaim,
        WeeklyTaskClaim,
        DailyTaskRewardClaim,
        WeeklyTaskRewardClaim,
        PrizeWheelSpin,
        PrizeWheelAdSpin
    }

    internal sealed class BusGoRecoveredRewardItem
    {
        public int Prop;
        public int Num;

        public BusGoRecoveredRewardItem CloneWithMultiplier(int multiplier)
        {
            return new BusGoRecoveredRewardItem
            {
                Prop = Prop,
                Num = Mathf.Max(0, Num * Mathf.Max(1, multiplier))
            };
        }

        public string Describe()
        {
            switch ((BusGoRecoveredRewardProp)Prop)
            {
                case BusGoRecoveredRewardProp.Coins:
                    return Num.ToString(CultureInfo.InvariantCulture) + " coins";
                case BusGoRecoveredRewardProp.Rearrange:
                    return Num.ToString(CultureInfo.InvariantCulture) + " rearrange";
                case BusGoRecoveredRewardProp.Sort:
                    return Num.ToString(CultureInfo.InvariantCulture) + " sort";
                case BusGoRecoveredRewardProp.Vip:
                    return Num.ToString(CultureInfo.InvariantCulture) + " vip";
                default:
                    return "prop " + Prop.ToString(CultureInfo.InvariantCulture) + " x" + Num.ToString(CultureInfo.InvariantCulture);
            }
        }
    }

    internal sealed class BusGoRecoveredRewardBundle
    {
        public readonly List<BusGoRecoveredRewardItem> Rewards = new List<BusGoRecoveredRewardItem>();

        public string Describe()
        {
            if (Rewards.Count == 0)
            {
                return "empty reward";
            }

            var parts = new string[Rewards.Count];
            for (var i = 0; i < Rewards.Count; i++)
            {
                parts[i] = Rewards[i] == null ? "empty" : Rewards[i].Describe();
            }
            return string.Join(", ", parts);
        }
    }

    internal sealed class BusGoRecoveredDailyTaskInfo
    {
        public int Id;
        public int Target;
        public int Title;
        public BusGoRecoveredDailyTaskType Type;
        public int Star;
        public int UnlockLevel;

        public string GetRecoveredTitle()
        {
            var value = Mathf.Max(0, Target).ToString(CultureInfo.InvariantCulture);
            switch (Title)
            {
                case 116:
                    return "Sort " + value + " passengers";
                case 117:
                    return "Pass " + value + " levels";
                case 118:
                    return "Unlock " + value + " slots";
                case 119:
                    return "Use Shuffle " + value + " times";
                case 120:
                    return "Use Sort " + value + " times";
                case 121:
                    return "Use Vip " + value + " times";
                case 122:
                    return "Use Revival " + value + " times";
                default:
                    return Type + " " + value;
            }
        }
    }

    internal sealed class BusGoRecoveredDailyTaskReward
    {
        public int Sort;
        public int Require;
        public readonly List<BusGoRecoveredRewardItem> Rewards = new List<BusGoRecoveredRewardItem>();

        public string Describe()
        {
            if (Rewards.Count == 0)
            {
                return Require.ToString(CultureInfo.InvariantCulture) + " stars";
            }

            var bundle = new BusGoRecoveredRewardBundle();
            for (var i = 0; i < Rewards.Count; i++)
            {
                bundle.Rewards.Add(Rewards[i]);
            }
            return Require.ToString(CultureInfo.InvariantCulture) + " stars: " + bundle.Describe();
        }
    }

    internal sealed class BusGoRecoveredHomeFeatureConfig
    {
        public readonly List<BusGoRecoveredRewardBundle> DailyBonusRewards = new List<BusGoRecoveredRewardBundle>();
        public readonly List<int> DailyRewardCoins = new List<int> { 5, 15, 60, 25, 100 };
        public readonly List<BusGoRecoveredRewardItem> PrizeWheelRewards = new List<BusGoRecoveredRewardItem>();
        public readonly List<int> PrizeWheelWeights = new List<int>();
        public readonly List<BusGoRecoveredDailyTaskInfo> DailyTasks = new List<BusGoRecoveredDailyTaskInfo>();
        public readonly List<BusGoRecoveredDailyTaskInfo> WeeklyTasks = new List<BusGoRecoveredDailyTaskInfo>();
        public readonly List<BusGoRecoveredDailyTaskReward> DailyTaskRewards = new List<BusGoRecoveredDailyTaskReward>();
        public readonly List<BusGoRecoveredDailyTaskReward> WeeklyTaskRewards = new List<BusGoRecoveredDailyTaskReward>();
        public int MaxDailyStar;
        public int MaxWeeklyStar;
        public int PrizeWheelFirstSpinTarget;
        public int PrizeWheelSpinTarget;
        public int PrizeWheelCooldownSeconds;

        public static BusGoRecoveredHomeFeatureConfig LoadFromProject()
        {
            var config = new BusGoRecoveredHomeFeatureConfig();
            var dataPath = Application.dataPath;
            config.LoadDailyBonus(Path.Combine(dataPath, "1_Res/Addr/Config/ConfDailyBonus.asset"));
            config.LoadPrizeWheel(Path.Combine(dataPath, "1_Res/Addr/Config/ConfPrizeWheel.asset"));
            config.LoadDailyTask(Path.Combine(dataPath, "1_Res/Addr/Config/ConfDailyTask.asset"));
            config.Normalize();
            return config;
        }

        private void LoadDailyBonus(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            BusGoRecoveredRewardBundle current = null;
            BusGoRecoveredRewardItem pending = null;
            using (var reader = new StringReader(File.ReadAllText(path)))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var trimmed = line.Trim();
                    if (trimmed == "- rewards:")
                    {
                        current = new BusGoRecoveredRewardBundle();
                        DailyBonusRewards.Add(current);
                        pending = null;
                    }
                    else if (trimmed.StartsWith("- prop:", StringComparison.Ordinal))
                    {
                        pending = new BusGoRecoveredRewardItem { Prop = ReadIntValue(trimmed, "- prop:") };
                    }
                    else if (pending != null && trimmed.StartsWith("num:", StringComparison.Ordinal))
                    {
                        pending.Num = ReadIntValue(trimmed, "num:");
                        if (current != null)
                        {
                            current.Rewards.Add(pending);
                        }
                        pending = null;
                    }
                }
            }
        }

        private void LoadPrizeWheel(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            var inRewards = false;
            BusGoRecoveredRewardItem pending = null;
            using (var reader = new StringReader(File.ReadAllText(path)))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var trimmed = line.Trim();
                    if (trimmed == "rewards:")
                    {
                        inRewards = true;
                        continue;
                    }
                    if (trimmed.StartsWith("weights:", StringComparison.Ordinal))
                    {
                        inRewards = false;
                        PrizeWheelWeights.Clear();
                        PrizeWheelWeights.AddRange(ParseLittleEndianIntHex(ReadStringValue(trimmed, "weights:")));
                        continue;
                    }

                    if (inRewards && trimmed.StartsWith("- prop:", StringComparison.Ordinal))
                    {
                        pending = new BusGoRecoveredRewardItem { Prop = ReadIntValue(trimmed, "- prop:") };
                    }
                    else if (inRewards && pending != null && trimmed.StartsWith("num:", StringComparison.Ordinal))
                    {
                        pending.Num = ReadIntValue(trimmed, "num:");
                        PrizeWheelRewards.Add(pending);
                        pending = null;
                    }
                    else if (trimmed.StartsWith("firstSpin:", StringComparison.Ordinal))
                    {
                        PrizeWheelFirstSpinTarget = ReadIntValue(trimmed, "firstSpin:");
                    }
                    else if (trimmed.StartsWith("spin:", StringComparison.Ordinal))
                    {
                        PrizeWheelSpinTarget = ReadIntValue(trimmed, "spin:");
                    }
                    else if (trimmed.StartsWith("cd:", StringComparison.Ordinal))
                    {
                        PrizeWheelCooldownSeconds = ReadIntValue(trimmed, "cd:");
                    }
                }
            }
        }

        private void LoadDailyTask(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            var section = string.Empty;
            BusGoRecoveredDailyTaskInfo currentTask = null;
            BusGoRecoveredDailyTaskReward currentReward = null;
            BusGoRecoveredRewardItem pendingReward = null;
            using (var reader = new StringReader(File.ReadAllText(path)))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var trimmed = line.Trim();
                    if (trimmed.StartsWith("maxDailyStar:", StringComparison.Ordinal))
                    {
                        MaxDailyStar = ReadIntValue(trimmed, "maxDailyStar:");
                        continue;
                    }
                    if (trimmed.StartsWith("maxWeeklyStar:", StringComparison.Ordinal))
                    {
                        MaxWeeklyStar = ReadIntValue(trimmed, "maxWeeklyStar:");
                        continue;
                    }
                    if (trimmed == "dailyTaskInfos:" || trimmed == "weeklyTaskInfos:" || trimmed == "dailyTaskRewards:" || trimmed == "weeklyTaskRewards:")
                    {
                        section = trimmed.TrimEnd(':');
                        currentTask = null;
                        currentReward = null;
                        pendingReward = null;
                        continue;
                    }

                    if (section == "dailyTaskInfos" || section == "weeklyTaskInfos")
                    {
                        if (trimmed.StartsWith("- id:", StringComparison.Ordinal))
                        {
                            currentTask = new BusGoRecoveredDailyTaskInfo { Id = ReadIntValue(trimmed, "- id:") };
                            (section == "dailyTaskInfos" ? DailyTasks : WeeklyTasks).Add(currentTask);
                        }
                        else if (currentTask != null && trimmed.StartsWith("target:", StringComparison.Ordinal))
                        {
                            currentTask.Target = ReadIntValue(trimmed, "target:");
                        }
                        else if (currentTask != null && trimmed.StartsWith("title:", StringComparison.Ordinal))
                        {
                            currentTask.Title = ReadIntValue(trimmed, "title:");
                        }
                        else if (currentTask != null && trimmed.StartsWith("type:", StringComparison.Ordinal))
                        {
                            currentTask.Type = (BusGoRecoveredDailyTaskType)Mathf.Clamp(ReadIntValue(trimmed, "type:"), 0, 6);
                        }
                        else if (currentTask != null && trimmed.StartsWith("star:", StringComparison.Ordinal))
                        {
                            currentTask.Star = ReadIntValue(trimmed, "star:");
                        }
                        else if (currentTask != null && trimmed.StartsWith("unlock:", StringComparison.Ordinal))
                        {
                            currentTask.UnlockLevel = ReadIntValue(trimmed, "unlock:");
                        }
                    }
                    else if (section == "dailyTaskRewards" || section == "weeklyTaskRewards")
                    {
                        if (trimmed.StartsWith("- sort:", StringComparison.Ordinal))
                        {
                            currentReward = new BusGoRecoveredDailyTaskReward { Sort = ReadIntValue(trimmed, "- sort:") };
                            (section == "dailyTaskRewards" ? DailyTaskRewards : WeeklyTaskRewards).Add(currentReward);
                            pendingReward = null;
                        }
                        else if (currentReward != null && trimmed.StartsWith("require:", StringComparison.Ordinal))
                        {
                            currentReward.Require = ReadIntValue(trimmed, "require:");
                        }
                        else if (currentReward != null && trimmed.StartsWith("- prop:", StringComparison.Ordinal))
                        {
                            pendingReward = new BusGoRecoveredRewardItem { Prop = ReadIntValue(trimmed, "- prop:") };
                        }
                        else if (currentReward != null && pendingReward != null && trimmed.StartsWith("num:", StringComparison.Ordinal))
                        {
                            pendingReward.Num = ReadIntValue(trimmed, "num:");
                            currentReward.Rewards.Add(pendingReward);
                            pendingReward = null;
                        }
                    }
                }
            }
        }

        private void Normalize()
        {
            if (PrizeWheelWeights.Count != PrizeWheelRewards.Count)
            {
                PrizeWheelWeights.Clear();
                for (var i = 0; i < PrizeWheelRewards.Count; i++)
                {
                    PrizeWheelWeights.Add(1);
                }
            }
            PrizeWheelFirstSpinTarget = Mathf.Max(1, PrizeWheelFirstSpinTarget);
            PrizeWheelSpinTarget = Mathf.Max(1, PrizeWheelSpinTarget);
            PrizeWheelCooldownSeconds = Mathf.Max(0, PrizeWheelCooldownSeconds);
            MaxDailyStar = Mathf.Max(MaxDailyStar, SumStars(DailyTasks));
            MaxWeeklyStar = Mathf.Max(MaxWeeklyStar, SumStars(WeeklyTasks));
        }

        private static int SumStars(List<BusGoRecoveredDailyTaskInfo> tasks)
        {
            var total = 0;
            for (var i = 0; i < tasks.Count; i++)
            {
                if (tasks[i] != null)
                {
                    total += Mathf.Max(0, tasks[i].Star);
                }
            }
            return total;
        }

        private static List<int> ParseLittleEndianIntHex(string hex)
        {
            var values = new List<int>();
            if (string.IsNullOrEmpty(hex))
            {
                return values;
            }

            hex = hex.Trim();
            for (var i = 0; i + 7 < hex.Length; i += 8)
            {
                var chunk = hex.Substring(i, 8);
                try
                {
                    var b0 = int.Parse(chunk.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    var b1 = int.Parse(chunk.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    var b2 = int.Parse(chunk.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    var b3 = int.Parse(chunk.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    values.Add(b0 | (b1 << 8) | (b2 << 16) | (b3 << 24));
                }
                catch (FormatException)
                {
                    values.Clear();
                    return values;
                }
            }
            return values;
        }

        private static int ReadIntValue(string line, string key)
        {
            int value;
            return int.TryParse(ReadStringValue(line, key), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : 0;
        }

        private static string ReadStringValue(string line, string key)
        {
            if (string.IsNullOrEmpty(line) || string.IsNullOrEmpty(key) || line.Length < key.Length)
            {
                return string.Empty;
            }
            return line.Substring(key.Length).Trim().Trim('"');
        }
    }

    internal sealed class BusGoRecoveredHomeFeatureState
    {
        private const string Prefix = "BusGo.OriginalFlow.HomeFeatures.";
        private readonly Dictionary<BusGoRecoveredDailyTaskType, int> dailyProgress = new Dictionary<BusGoRecoveredDailyTaskType, int>();
        private readonly Dictionary<BusGoRecoveredDailyTaskType, int> weeklyProgress = new Dictionary<BusGoRecoveredDailyTaskType, int>();
        private readonly HashSet<int> dailyClaimedTasks = new HashSet<int>();
        private readonly HashSet<int> weeklyClaimedTasks = new HashSet<int>();
        private string dailyTaskDate;
        private string weeklyTaskDate;
        public int DailyBonusClaimCount;
        public string LastDailyBonusDate;
        public string DailyRewardDate;
        public int DailyRewardMask;
        public int PrizeWheelProgress;
        public bool PrizeWheelFirstSpinUsed;
        public string LastPrizeWheelAdSpinTicks;
        public int DailyTaskStar;
        public int WeeklyTaskStar;
        public int DailyTaskRewardMask;
        public int WeeklyTaskRewardMask;

        public static BusGoRecoveredHomeFeatureState Load()
        {
            var state = new BusGoRecoveredHomeFeatureState();
            state.DailyBonusClaimCount = PlayerPrefs.GetInt(Key("DailyBonusClaimCount"), 0);
            state.LastDailyBonusDate = PlayerPrefs.GetString(Key("LastDailyBonusDate"), string.Empty);
            state.DailyRewardDate = PlayerPrefs.GetString(Key("DailyRewardDate"), string.Empty);
            state.DailyRewardMask = PlayerPrefs.GetInt(Key("DailyRewardMask"), 0);
            state.PrizeWheelProgress = PlayerPrefs.GetInt(Key("PrizeWheelProgress"), 0);
            state.PrizeWheelFirstSpinUsed = PlayerPrefs.GetInt(Key("PrizeWheelFirstSpinUsed"), 0) != 0;
            state.LastPrizeWheelAdSpinTicks = PlayerPrefs.GetString(Key("LastPrizeWheelAdSpinTicks"), string.Empty);
            state.dailyTaskDate = PlayerPrefs.GetString(Key("DailyTaskDate"), string.Empty);
            state.weeklyTaskDate = PlayerPrefs.GetString(Key("WeeklyTaskDate"), string.Empty);
            state.DailyTaskStar = PlayerPrefs.GetInt(Key("DailyTaskStar"), 0);
            state.WeeklyTaskStar = PlayerPrefs.GetInt(Key("WeeklyTaskStar"), 0);
            state.DailyTaskRewardMask = PlayerPrefs.GetInt(Key("DailyTaskRewardMask"), 0);
            state.WeeklyTaskRewardMask = PlayerPrefs.GetInt(Key("WeeklyTaskRewardMask"), 0);
            state.LoadProgress(state.dailyProgress, "DailyProgress.");
            state.LoadProgress(state.weeklyProgress, "WeeklyProgress.");
            LoadClaimedTasks(state.dailyClaimedTasks, "DailyClaimedTasks");
            LoadClaimedTasks(state.weeklyClaimedTasks, "WeeklyClaimedTasks");
            state.ResetIfNeeded(DateTime.Now);
            return state;
        }

        public static void DeleteSavedState()
        {
            PlayerPrefs.DeleteKey(Key("DailyBonusClaimCount"));
            PlayerPrefs.DeleteKey(Key("LastDailyBonusDate"));
            PlayerPrefs.DeleteKey(Key("DailyRewardDate"));
            PlayerPrefs.DeleteKey(Key("DailyRewardMask"));
            PlayerPrefs.DeleteKey(Key("PrizeWheelProgress"));
            PlayerPrefs.DeleteKey(Key("PrizeWheelFirstSpinUsed"));
            PlayerPrefs.DeleteKey(Key("LastPrizeWheelAdSpinTicks"));
            PlayerPrefs.DeleteKey(Key("DailyTaskDate"));
            PlayerPrefs.DeleteKey(Key("WeeklyTaskDate"));
            PlayerPrefs.DeleteKey(Key("DailyTaskStar"));
            PlayerPrefs.DeleteKey(Key("WeeklyTaskStar"));
            PlayerPrefs.DeleteKey(Key("DailyTaskRewardMask"));
            PlayerPrefs.DeleteKey(Key("WeeklyTaskRewardMask"));
            PlayerPrefs.DeleteKey(Key("DailyClaimedTasks"));
            PlayerPrefs.DeleteKey(Key("WeeklyClaimedTasks"));
            for (var i = 0; i <= (int)BusGoRecoveredDailyTaskType.Revival; i++)
            {
                PlayerPrefs.DeleteKey(Key("DailyProgress." + i.ToString(CultureInfo.InvariantCulture)));
                PlayerPrefs.DeleteKey(Key("WeeklyProgress." + i.ToString(CultureInfo.InvariantCulture)));
            }
            PlayerPrefs.Save();
        }

        public void ResetIfNeeded(DateTime now)
        {
            var today = DateKey(now);
            if (DailyRewardDate != today)
            {
                DailyRewardDate = today;
                DailyRewardMask = 0;
            }

            if (dailyTaskDate != today)
            {
                dailyTaskDate = today;
                dailyProgress.Clear();
                dailyClaimedTasks.Clear();
                DailyTaskStar = 0;
                DailyTaskRewardMask = 0;
            }

            var week = WeekKey(now);
            if (weeklyTaskDate != week)
            {
                weeklyTaskDate = week;
                weeklyProgress.Clear();
                weeklyClaimedTasks.Clear();
                WeeklyTaskStar = 0;
                WeeklyTaskRewardMask = 0;
            }
            Save();
        }

        public bool CanClaimDailyBonus(DateTime now)
        {
            return LastDailyBonusDate != DateKey(now);
        }

        public int GetDailyBonusIndex(int rewardCount)
        {
            if (rewardCount <= 0)
            {
                return -1;
            }
            return Mathf.Abs(DailyBonusClaimCount) % rewardCount;
        }

        public void MarkDailyBonusClaimed(DateTime now)
        {
            LastDailyBonusDate = DateKey(now);
            DailyBonusClaimCount = Mathf.Max(0, DailyBonusClaimCount) + 1;
            Save();
        }

        public bool IsDailyRewardClaimed(int index)
        {
            if (index < 0 || index >= 30)
            {
                return true;
            }
            return (DailyRewardMask & (1 << index)) != 0;
        }

        public void MarkDailyRewardClaimed(int index)
        {
            if (index >= 0 && index < 30)
            {
                DailyRewardMask |= 1 << index;
                Save();
            }
        }

        public int GetNextDailyRewardIndex(int rewardCount)
        {
            for (var i = 0; i < rewardCount; i++)
            {
                if (!IsDailyRewardClaimed(i))
                {
                    return i;
                }
            }
            return -1;
        }

        public int GetPrizeWheelTarget(BusGoRecoveredHomeFeatureConfig config)
        {
            if (config == null)
            {
                return 1;
            }
            return PrizeWheelFirstSpinUsed ? Mathf.Max(1, config.PrizeWheelSpinTarget) : Mathf.Max(1, config.PrizeWheelFirstSpinTarget);
        }

        public bool CanFreeSpin(BusGoRecoveredHomeFeatureConfig config)
        {
            return PrizeWheelProgress >= GetPrizeWheelTarget(config);
        }

        public bool CanAdSpin(BusGoRecoveredHomeFeatureConfig config, DateTime now)
        {
            if (config == null || config.PrizeWheelCooldownSeconds <= 0)
            {
                return true;
            }

            DateTime last;
            if (!TryParseTicks(LastPrizeWheelAdSpinTicks, out last))
            {
                return true;
            }
            return now >= last.AddSeconds(config.PrizeWheelCooldownSeconds);
        }

        public TimeSpan GetPrizeWheelAdRemaining(BusGoRecoveredHomeFeatureConfig config, DateTime now)
        {
            if (CanAdSpin(config, now))
            {
                return TimeSpan.Zero;
            }

            DateTime last;
            return TryParseTicks(LastPrizeWheelAdSpinTicks, out last) ? last.AddSeconds(config.PrizeWheelCooldownSeconds) - now : TimeSpan.Zero;
        }

        public void ConsumeFreeSpin(BusGoRecoveredHomeFeatureConfig config)
        {
            var target = GetPrizeWheelTarget(config);
            PrizeWheelProgress = Mathf.Max(0, PrizeWheelProgress - target);
            PrizeWheelFirstSpinUsed = true;
            Save();
        }

        public void MarkAdSpin(DateTime now)
        {
            LastPrizeWheelAdSpinTicks = now.Ticks.ToString(CultureInfo.InvariantCulture);
            Save();
        }

        public void AddTaskProgress(BusGoRecoveredDailyTaskType type, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            ResetIfNeeded(DateTime.Now);
            dailyProgress[type] = GetDailyProgress(type) + amount;
            weeklyProgress[type] = GetWeeklyProgress(type) + amount;
            Save();
        }

        public int GetDailyProgress(BusGoRecoveredDailyTaskType type)
        {
            int value;
            return dailyProgress.TryGetValue(type, out value) ? value : 0;
        }

        public int GetWeeklyProgress(BusGoRecoveredDailyTaskType type)
        {
            int value;
            return weeklyProgress.TryGetValue(type, out value) ? value : 0;
        }

        public bool IsTaskClaimed(bool weekly, int taskId)
        {
            return (weekly ? weeklyClaimedTasks : dailyClaimedTasks).Contains(taskId);
        }

        public void MarkTaskClaimed(bool weekly, int taskId, int star)
        {
            var set = weekly ? weeklyClaimedTasks : dailyClaimedTasks;
            if (!set.Add(taskId))
            {
                return;
            }

            if (weekly)
            {
                WeeklyTaskStar += Mathf.Max(0, star);
            }
            else
            {
                DailyTaskStar += Mathf.Max(0, star);
            }
            Save();
        }

        public bool IsTaskRewardClaimed(bool weekly, int rewardIndex)
        {
            if (rewardIndex < 0 || rewardIndex >= 30)
            {
                return true;
            }

            var mask = weekly ? WeeklyTaskRewardMask : DailyTaskRewardMask;
            return (mask & (1 << rewardIndex)) != 0;
        }

        public void MarkTaskRewardClaimed(bool weekly, int rewardIndex)
        {
            if (rewardIndex < 0 || rewardIndex >= 30)
            {
                return;
            }

            if (weekly)
            {
                WeeklyTaskRewardMask |= 1 << rewardIndex;
            }
            else
            {
                DailyTaskRewardMask |= 1 << rewardIndex;
            }
            Save();
        }

        public void Save()
        {
            PlayerPrefs.SetInt(Key("DailyBonusClaimCount"), DailyBonusClaimCount);
            PlayerPrefs.SetString(Key("LastDailyBonusDate"), LastDailyBonusDate ?? string.Empty);
            PlayerPrefs.SetString(Key("DailyRewardDate"), DailyRewardDate ?? string.Empty);
            PlayerPrefs.SetInt(Key("DailyRewardMask"), DailyRewardMask);
            PlayerPrefs.SetInt(Key("PrizeWheelProgress"), PrizeWheelProgress);
            PlayerPrefs.SetInt(Key("PrizeWheelFirstSpinUsed"), PrizeWheelFirstSpinUsed ? 1 : 0);
            PlayerPrefs.SetString(Key("LastPrizeWheelAdSpinTicks"), LastPrizeWheelAdSpinTicks ?? string.Empty);
            PlayerPrefs.SetString(Key("DailyTaskDate"), dailyTaskDate ?? string.Empty);
            PlayerPrefs.SetString(Key("WeeklyTaskDate"), weeklyTaskDate ?? string.Empty);
            PlayerPrefs.SetInt(Key("DailyTaskStar"), DailyTaskStar);
            PlayerPrefs.SetInt(Key("WeeklyTaskStar"), WeeklyTaskStar);
            PlayerPrefs.SetInt(Key("DailyTaskRewardMask"), DailyTaskRewardMask);
            PlayerPrefs.SetInt(Key("WeeklyTaskRewardMask"), WeeklyTaskRewardMask);
            SaveProgress(dailyProgress, "DailyProgress.");
            SaveProgress(weeklyProgress, "WeeklyProgress.");
            PlayerPrefs.SetString(Key("DailyClaimedTasks"), JoinIds(dailyClaimedTasks));
            PlayerPrefs.SetString(Key("WeeklyClaimedTasks"), JoinIds(weeklyClaimedTasks));
            PlayerPrefs.Save();
        }

        private void LoadProgress(Dictionary<BusGoRecoveredDailyTaskType, int> target, string keyPrefix)
        {
            for (var i = 0; i <= (int)BusGoRecoveredDailyTaskType.Revival; i++)
            {
                var value = PlayerPrefs.GetInt(Key(keyPrefix + i.ToString(CultureInfo.InvariantCulture)), 0);
                if (value > 0)
                {
                    target[(BusGoRecoveredDailyTaskType)i] = value;
                }
            }
        }

        private static void SaveProgress(Dictionary<BusGoRecoveredDailyTaskType, int> source, string keyPrefix)
        {
            for (var i = 0; i <= (int)BusGoRecoveredDailyTaskType.Revival; i++)
            {
                int value;
                PlayerPrefs.SetInt(Key(keyPrefix + i.ToString(CultureInfo.InvariantCulture)), source.TryGetValue((BusGoRecoveredDailyTaskType)i, out value) ? value : 0);
            }
        }

        private static void LoadClaimedTasks(HashSet<int> target, string key)
        {
            var raw = PlayerPrefs.GetString(Key(key), string.Empty);
            if (string.IsNullOrEmpty(raw))
            {
                return;
            }

            var parts = raw.Split(',');
            for (var i = 0; i < parts.Length; i++)
            {
                int id;
                if (int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
                {
                    target.Add(id);
                }
            }
        }

        private static string JoinIds(HashSet<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return string.Empty;
            }

            var values = new List<int>(ids);
            values.Sort();
            var parts = new string[values.Count];
            for (var i = 0; i < values.Count; i++)
            {
                parts[i] = values[i].ToString(CultureInfo.InvariantCulture);
            }
            return string.Join(",", parts);
        }

        private static string DateKey(DateTime date)
        {
            return date.Date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        private static string WeekKey(DateTime date)
        {
            var offset = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-offset).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        }

        private static bool TryParseTicks(string raw, out DateTime value)
        {
            long ticks;
            if (long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out ticks) && ticks > 0)
            {
                value = new DateTime(ticks);
                return true;
            }
            value = default(DateTime);
            return false;
        }

        private static string Key(string suffix)
        {
            return Prefix + suffix;
        }
    }

    internal interface IBusGoRecoveredAdSdk
    {
        bool IsRewardedAdReady(string placement);
        void ShowRewardedAd(string placement, Action<bool, string> completed);
    }

    internal sealed class BusGoRecoveredNullAdSdk : IBusGoRecoveredAdSdk
    {
        public bool IsRewardedAdReady(string placement)
        {
            return false;
        }

        public void ShowRewardedAd(string placement, Action<bool, string> completed)
        {
            if (completed != null)
            {
                completed(false, "Rewarded ad SDK is not connected; placement was skipped: " + (string.IsNullOrEmpty(placement) ? "unknown" : placement) + ".");
            }
        }
    }

    internal sealed class BusGoRecoveredAdService
    {
        private readonly IBusGoRecoveredAdSdk sdk;

        public BusGoRecoveredAdService(IBusGoRecoveredAdSdk recoveredSdk)
        {
            sdk = recoveredSdk;
        }

        public bool IsRewardedAdReady(string placement)
        {
            return sdk != null && sdk.IsRewardedAdReady(placement);
        }

        public void ShowRewardedAd(string placement, Action<bool, string> completed)
        {
            if (sdk == null)
            {
                if (completed != null)
                {
                    completed(false, "Rewarded ad SDK reference is empty; placement was skipped: " + placement + ".");
                }
                return;
            }

            if (!sdk.IsRewardedAdReady(placement))
            {
                if (completed != null)
                {
                    completed(false, "Rewarded ad is not ready: " + placement + ".");
                }
                return;
            }

            sdk.ShowRewardedAd(placement, completed);
        }
    }
}
