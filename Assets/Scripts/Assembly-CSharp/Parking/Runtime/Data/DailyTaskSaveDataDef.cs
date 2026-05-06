using System;
using System.Collections.Generic;

namespace Parking.Runtime.Data
{
	[Serializable]
	public class DailyTaskSaveDataDef
	{
		public int dailyStar;

		public int weeklyStar;

		public int dailyFinish;

		public int weeklyFinish;

		public int dailyReward;

		public int weeklyReward;

		public List<int> dailyProgress;

		public List<int> weeklyProgress;

		public List<DailyTaskItemState> dailyTasks;

		public List<DailyTaskItemState> weeklyTasks;
	}
}
