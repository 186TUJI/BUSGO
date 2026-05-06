using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Config
{
	public class ConfPrizeWheel : ScriptableObject
	{
		public List<RewardPropItem> rewards;

		public List<int> weights;

		public int firstSpin;

		public int spin;

		public int cd;
	}
}
