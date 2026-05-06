using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class MyList
	{
		[FormerlySerializedAs("list")]
		[SerializeField]
		private List<int> m_List;

		public List<int> List => null;
	}
}
