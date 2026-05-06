using System;
using System.Collections.Generic;

namespace Parking.Runtime.Config
{
	[Serializable]
	public class DailyTaskReward
	{
		public int sort;

		public int require;

		public List<RewardPropItem> rewards;
	}
}
