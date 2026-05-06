using System;
using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class VehicleData
	{
		[SerializeField]
		private int m_Id;

		[SerializeField]
		private KPIMBKKFGKB m_Type;

		[SerializeField]
		private DCEOICEIOHI m_Usage;

		[SerializeField]
		private int m_Color;

		[SerializeField]
		private Vector3 m_Pos;

		[SerializeField]
		private float m_Rotation;

		[SerializeField]
		private List<int> m_ConstraintList;

		private static global::GKPNNCMFOKM<VehicleData> vehiclePool;

		public int Id => 0;

		public KPIMBKKFGKB Type => default(KPIMBKKFGKB);

		public DCEOICEIOHI Usage => default(DCEOICEIOHI);

		public int Capacity => 0;

		public int Color
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Vector3 Pos => default(Vector3);

		public float Rotation => 0f;

		public List<int> ConstraintList => null;

		private static VehicleData CEHNGABLDIE()
		{
			return null;
		}

		public VehicleData BAIHDJABCGC()
		{
			return null;
		}

		public void OCPOHMNONPL(int FBELNCODOOC, DCEOICEIOHI FOJJJEGPNJN)
		{
		}

		private VehicleData()
		{
		}

		public VehicleData(int CDKLGHGMJKP, KPIMBKKFGKB EIHACMECPOF, int FBELNCODOOC)
		{
		}

		public void LENKJGNDKDO()
		{
		}

		public void OLJMHLNEIOM(int FBELNCODOOC)
		{
		}
	}
}
