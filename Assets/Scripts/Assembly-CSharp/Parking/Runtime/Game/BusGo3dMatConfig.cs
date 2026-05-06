using System;
using UnityEngine;

namespace Parking.Runtime.Game
{
	[Serializable]
	public class BusGo3dMatConfig
	{
		private static readonly int objectColor;

		private static readonly int hsvShift;

		private static readonly int emissionColor;

		private static readonly int emissionStrength;

		[JFAECFBPFKE("车身颜色", null, 0.5f)]
		[SerializeField]
		private Color m_MainColor;

		[Header("HSV 偏移量")]
		[SerializeField]
		private Vector4 m_HsvOffset;

		[JFAECFBPFKE("自发光颜色", null, 0.5f)]
		[SerializeField]
		private Color m_EmissionColor;

		[JFAECFBPFKE("自发光强度", null, 0.5f)]
		[Range(0f, 5f)]
		[SerializeField]
		private float m_EmissionStrength;

		private MaterialPropertyBlock propertyBlock;

		public MaterialPropertyBlock EJEIGNEMOHM()
		{
			return null;
		}
	}
}
