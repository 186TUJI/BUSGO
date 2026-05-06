using System;

namespace Parking.Runtime.Config
{
	[Serializable]
	public class DailyTaskInfo
	{
		public int id;

		public int target;

		public PDABAPHNPLK title;

		public BLMAEAOEILK type;

		public int star;

		public int unlock;
	}
}
