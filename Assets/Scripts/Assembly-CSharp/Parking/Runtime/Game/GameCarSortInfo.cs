using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class GameCarSortInfo
	{
		[FormerlySerializedAs("hardTypeList")]
		[SerializeField]
		private List<FEANIJIDILJ> hardTypeList;

		[FormerlySerializedAs("sortIds")]
		[SerializeField]
		private List<int> sortIds;

		public List<FEANIJIDILJ> HardTypeList => null;

		public List<int> SortIdList => null;
	}
}
