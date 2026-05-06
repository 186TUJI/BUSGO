using System;

namespace Parking.Runtime.Data
{
	[Serializable]
	public class PrizeWheelSaveDataDef
	{
		public DateTime lastAdSpinTime;

		public int progress;

		public bool firstSpin;
	}
}
