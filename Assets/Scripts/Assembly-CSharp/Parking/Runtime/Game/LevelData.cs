using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Parking.Runtime.Game
{
	public class LevelData : ScriptableObject
	{
		[SerializeField]
		private int m_Level;

		[SerializeField]
		private int m_Version;

		[SerializeField]
		private string m_LevelHash;

		[SerializeField]
		private MJAPGCGNPHB m_LevelHardType;

		[SerializeField]
		private List<VehicleData> m_VehicleList;

		[SerializeField]
		private List<GarageData> m_GarageList;

		[SerializeField]
		private List<ConveyorBeltData> m_ConveyorBeltList;

		[SerializeField]
		private List<ConveyorBeltBlockGroup> m_ConveyorBeltBlockGroupList;

		[FormerlySerializedAs("m_sum")]
		[SerializeField]
		private int m_Sum;

		[SerializeField]
		private Vector3 m_CenterDelta;

		[FormerlySerializedAs("m_Color")]
		[SerializeField]
		private int m_ColorNum;

		[SerializeField]
		private List<int> m_SortPassengerGuideIds;

		[SerializeField]
		private int m_Group;

		[SerializeField]
		private float m_Scale;

		[FormerlySerializedAs("gameCarSortInfoList")]
		[SerializeField]
		private List<GameCarSortInfo> m_GameCarSortInfoList;

		public int Level => 0;

		public int Version => 0;

		public string LevelHash => null;

		public MJAPGCGNPHB LevelHardType => default(MJAPGCGNPHB);

		public List<VehicleData> VehicleList => null;

		public List<GarageData> GarageList => null;

		public List<ConveyorBeltData> ConveyorBeltList => null;

		public List<ConveyorBeltBlockGroup> ConveyorBeltBlockGroupList => null;

		public int Sum => 0;

		public Vector3 CenterDelta => default(Vector3);

		public int ColorNum => 0;

		public List<int> SortPassengerGuideIds => null;

		public int Group => 0;

		public float Scale => 0f;

		public List<GameCarSortInfo> GameCarSortInfoList => null;
	}
}
