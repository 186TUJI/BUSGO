using System;

namespace Parking.Runtime.Data
{
	[Serializable]
	public class SubscriptionSaveData
	{
		public bool isSubscribed;

		public DateTime endTime;

		public DateTime rewardTime;
	}
}
