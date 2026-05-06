using System;
using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class GarageData
	{
		[SerializeField]
		private int m_Id;

		[SerializeField]
		private Vector3 m_Pos;

		[SerializeField]
		private float m_Rotation;

		[SerializeField]
		private List<VehicleData> m_VehicleList;

		[SerializeField]
		private List<MyList> m_BList;

		[SerializeField]
		private List<MyList> m_CList;

		private int curCar;

		private bool carOut;

		private static global::GKPNNCMFOKM<GarageData> garagePool;

		public int Id => 0;

		public Vector3 Pos => default(Vector3);

		public float Rotation => 0f;

		public List<VehicleData> VehicleList => null;

		public List<MyList> BList => null;

		public List<MyList> CList => null;

		public int CurCar
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool CarOut
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void LENKJGNDKDO()
		{
		}

		private static GarageData OOLMHMPINIK()
		{
			return null;
		}

		public GarageData OBEFLNCCCOD()
		{
			return null;
		}
	}
}
