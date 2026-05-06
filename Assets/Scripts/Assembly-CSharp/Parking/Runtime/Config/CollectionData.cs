using System;
using UnityEngine;

namespace Parking.Runtime.Config
{
	[Serializable]
	public class CollectionData
	{
		[SerializeField]
		private int m_Target;

		[SerializeField]
		private RewardPropItem[] m_Rewards;

		public int Target => 0;

		public RewardPropItem[] Rewards => null;
	}
}
