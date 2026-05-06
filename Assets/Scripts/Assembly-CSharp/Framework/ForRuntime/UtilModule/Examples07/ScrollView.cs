using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.ForRuntime.UtilModule.Examples07
{
	public class ScrollView : ScrollRect<EINAKILPGKC, MDDOAPLMLFO>
	{
		[SerializeField]
		private float cellSize;

		[SerializeField]
		private GameObject cellPrefab;

		protected override float OAKBDKPCEDF => 0f;

		protected override GameObject KJLKNAGMMCE => null;

		public int DataCount => 0;

		public float PaddingTop
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float PaddingBottom
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Spacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void ScrollTo(int OEIJNIANOGE, float JHPELLOPNPH, HIBCHPEFBPH HFNEEEPGBHA, DKHNEHAFGNJ PIOPJHCFBKJ = DKHNEHAFGNJ.Middle)
		{
		}

		private float KJEEFLKKDBC(DKHNEHAFGNJ PIOPJHCFBKJ)
		{
			return 0f;
		}

		public void UpdateData(IList<EINAKILPGKC> BOIHACAIHBN)
		{
		}

		private void HEOAPIKDGHE(int OEIJNIANOGE)
		{
		}

		public void OnCellClicked(Action<int> OGPNJJIPJNP)
		{
		}

		public void JumpTo(int OEIJNIANOGE, DKHNEHAFGNJ PIOPJHCFBKJ = DKHNEHAFGNJ.Middle)
		{
		}
	}
}
