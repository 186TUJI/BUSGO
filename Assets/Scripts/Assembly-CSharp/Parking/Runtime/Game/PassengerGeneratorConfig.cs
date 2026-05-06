using System;
using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Game
{
	[Serializable]
	[CreateAssetMenu(fileName = "PassengerGeneratorConfig", menuName = "ScriptableObject/PassengerGeneratorConfig", order = 1)]
	public class PassengerGeneratorConfig : ScriptableObject
	{
		public int RoleCount;

		public int MaxMixColorCount;

		public List<int> SuperEasyStepWeight;

		public List<int> EasyStepWeight;

		public List<int> NormalStepWeight;

		public List<int> HardStepWeight;

		public List<int> SuperHardStepWeight;

		public List<int> SuperEasyList;

		public List<int> EasyList;

		public List<int> NormalList;

		public List<int> HardList;

		public List<int> SuperHardList;
	}
}
