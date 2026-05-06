using System;

namespace Parking.Runtime.Data
{
	[Serializable]
	public class PlayerSaveDataDef
	{
		public bool unlockRearrangeCar;

		public bool unlockSortPassenger;

		public bool unlockVip;

		public bool isVip;

		public bool fastSale;

		public bool buyStarter;

		public int todayAdCoin;

		public DateTime lastDailySignData;

		public DateTime lastFreeCoinTime;

		public DateTime lastRewardFreeCoinTime;

		public bool isTodaySign;

		public int dailySignNum;

		public bool dailyTodayPop;

		public int dailyReward;
	}
}
