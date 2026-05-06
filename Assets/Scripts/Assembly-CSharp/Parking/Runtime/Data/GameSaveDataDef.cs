using System;

namespace Parking.Runtime.Data
{
	[Serializable]
	public class GameSaveDataDef
	{
		public int level;

		public int curLevelEnter;

		public int saveRandomLevel;

		public bool unlockGarage;

		public bool unlockBlind;

		public bool unlockConvey;
	}
}
