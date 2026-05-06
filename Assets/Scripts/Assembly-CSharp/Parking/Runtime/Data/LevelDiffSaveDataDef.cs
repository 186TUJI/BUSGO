using System;

namespace Parking.Runtime.Data
{
	[Serializable]
	public class LevelDiffSaveDataDef
	{
		public int lastLevelTryCount;

		public int curLevelTryCount;

		public int curLevel;

		public int curLevelMoveOut;
	}
}
