using System.Collections.Generic;

namespace UnityEngine.UI
{
	[AddComponentMenu("UI/Effects/Gradient Image")]
	public class GradientImage : BaseMeshEffect
	{
		public enum POIPBDLIJIH
		{
			Vertical = 0,
			Horizontal = 1
		}

		public POIPBDLIJIH GradientType;

		[Range(-1f, 1f)]
		public float Offset;

		public Gradient Gradient;

		private readonly List<UIVertex> BCNJNGGOJBO;

		public override void ModifyMesh(VertexHelper BGCLJFMJCOK)
		{
		}
	}
}
