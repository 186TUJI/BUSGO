using System;
using UnityEngine;

namespace Framework.ForRuntime.ABTestModule
{
	[Serializable]
	public class ABTestExperimentConfig
	{
		[EKALEAPHEFO]
		[SerializeField]
		private string m_LayerName;

		[EKALEAPHEFO]
		[SerializeField]
		private string m_ExperimentName;

		[EKALEAPHEFO]
		[SerializeField]
		private bool m_HasProcess;

		[EKALEAPHEFO]
		[SerializeField]
		private int m_MinProcess;

		[EKALEAPHEFO]
		[SerializeField]
		private int m_MaxProcess;

		[EKALEAPHEFO]
		[SerializeField]
		private int m_NumOfGroup;

		[EKALEAPHEFO]
		[SerializeField]
		private bool m_IsSync;

		public string LayerName => null;

		public string ExperimentName => null;

		public bool HasProcess => false;

		public int MinProcess => 0;

		public int MaxProcess => 0;

		public int NumOfGroup => 0;

		public bool IsSync => false;
	}
}
