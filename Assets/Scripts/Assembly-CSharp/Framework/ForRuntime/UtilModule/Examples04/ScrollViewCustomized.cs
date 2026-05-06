using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Framework.ForRuntime.UtilModule.Examples04
{
	internal class ScrollViewCustomized : ScrollViewCustomized<EMAMNOCJKJK, GFLJFAFHBLB>
	{
		[FormerlySerializedAs("scroller")]
		[SerializeField]
		[FormerlySerializedAs("m_ScrollRectCustomed")]
		private ScrollRectCustomized m_ScrollRectCustomized;

		[SerializeField]
		private GameObject cellPrefab;

		private Action<int> BCPGAAKJNMJ;

		protected override GameObject KJLKNAGMMCE => null;

		public int CellInstanceCount => 0;

		public Vector4[] GetCellState()
		{
			return null;
		}

		public void SelectCell(int OEIJNIANOGE)
		{
		}

		public void JumpTo(int OEIJNIANOGE)
		{
		}

		public void UpdateSelection(int OEIJNIANOGE)
		{
		}

		protected override void AEDCACJOFOK()
		{
		}

		public void ScrollTo(float HNNAFFNJKGE, float JHPELLOPNPH, HIBCHPEFBPH HFNEEEPGBHA, Action DAOKHNFEEBH = null)
		{
		}

		public void UpdateData(IList<EMAMNOCJKJK> BOIHACAIHBN)
		{
		}

		public void SelectPrevCell()
		{
		}

		public void SetCellState(int AKLJHJGKJCI, int CLPDGAKECDE, float JNJILGMGDKB, float MCFCMFJDIJK, float DKDCPFBIHDP)
		{
		}

		public void OnSelectionChanged(Action<int> OGPNJJIPJNP)
		{
		}

		public void SelectNextCell()
		{
		}
	}
}
