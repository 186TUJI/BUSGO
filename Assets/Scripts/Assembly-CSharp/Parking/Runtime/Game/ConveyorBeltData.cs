using System;
using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class ConveyorBeltData
	{
		[SerializeField]
		private int m_Id;

		[SerializeField]
		private Vector3 m_LocalPos;

		[SerializeField]
		private KFLJGEMFDFC m_ConveyDirection;

		[SerializeField]
		private List<VehicleData> m_VehicleList;

		public int Id => 0;

		public Vector3 LocalPos => default(Vector3);

		public KFLJGEMFDFC ConveyDirection => default(KFLJGEMFDFC);

		public List<VehicleData> VehicleList => null;
	}
}
