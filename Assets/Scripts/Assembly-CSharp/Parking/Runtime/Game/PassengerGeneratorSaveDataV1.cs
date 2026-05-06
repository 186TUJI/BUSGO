using System;
using System.Collections.Generic;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class PassengerGeneratorSaveDataV1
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

		public int curRemainColorGroupColor;

		public int curRemainColorGroupCount;

		public int[] excludePassengerColors;

		public int[] remainPassengerColors;

		public int progressCount;

		public int blockLimitedStepCount;

		public PassengerGeneratorSaveDataV1(LinkedList<int> DLIDPDNOCPG, int JNGEBDFKMDG, HashSet<int> JOEIPPFDNJA, HashSet<int> AFDKLBBGAHH, List<int> NPGMCKPAINO, int CFPNJHHCGKD, int BPIKGOKAFHP, int[] BINPGLHIMJK, int[] DAOOFAGFCEI, int PMKALPCMOBH, int AGMCCBKGNPK)
		{
		}
	}
}
