using System;
using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Config
{
	[Serializable]
	public class ConfDailyTask : ScriptableObject
	{
		public int maxDailyStar;

		public int maxWeeklyStar;

		public List<DailyTaskInfo> dailyTaskInfos;

		public List<DailyTaskInfo> weeklyTaskInfos;

		public List<DailyTaskReward> dailyTaskRewards;

		public List<DailyTaskReward> weeklyTaskRewards;
	}
}
