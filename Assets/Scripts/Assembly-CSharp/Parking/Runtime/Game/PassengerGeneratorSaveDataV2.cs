using System;
using System.Collections.Generic;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class PassengerGeneratorSaveDataV2
	{
		public List<int> carGroupList;

		public List<int> carGroupListA;

		public List<int> passengerList;

		public List<ListForRearrangeCarSaveData> listForRearrangeCarSaveDatas;

		public string carGraphSaveData;

		public int seed;

		public List<int> removeCarList;

		public List<int> insertedStage;

		public List<int> curTypeArray;

		public List<int> curStepWeight;

		public int curRemainColorGroupColor;

		public int curRemainColorGroupCount;

		public int progressCount;

		public int blockLimitedStepCount;

		public PasserGeneratorColorMgrSaveData passerGeneratorColorMgrSaveData;

		public PassengerGeneratorSaveDataV2(LinkedList<int> DLIDPDNOCPG, int JNGEBDFKMDG, HashSet<int> JOEIPPFDNJA, HashSet<int> AFDKLBBGAHH, List<int> NPGMCKPAINO, List<int> EGEHDJEKIFI, int CFPNJHHCGKD, int BPIKGOKAFHP, int PMKALPCMOBH, int AGMCCBKGNPK)
		{
		}
	}
}
