using System.Collections.Generic;
using UnityEngine;

namespace CarJam.Data.Config
{
	[CreateAssetMenu(fileName = "ThreeForOneReward", menuName = "ScriptableObject/Config/ThreeForOneReward")]
	public class ConfThreeForOne : ScriptableObject
	{
		[SerializeField]
		private List<int> m_RewardsWeight;

		[SerializeField]
		private List<ThreeForOneReward> m_Rewards;

		public List<int> RewardsWeight => null;

		public List<ThreeForOneReward> Rewards => null;
	}
}
