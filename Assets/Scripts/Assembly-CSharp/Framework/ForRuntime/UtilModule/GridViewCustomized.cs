using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.ForRuntime.UtilModule
{
	public abstract class GridViewCustomized<TItemData, TContext> : ScrollRect<TItemData[], TContext> where TContext : class, KMENFCPLHPP, new()
	{
		protected abstract class DefaultCellGroup : ScrollRectCellGroup<TItemData, TContext>
		{
		}

		[SerializeField]
		protected float m_StartAxisSpacing;

		[SerializeField]
		protected int m_StartAxisCellCount;

		[SerializeField]
		protected Vector2 m_CellSize;

		[CompilerGenerated]
		private int _003CODKBLFJAGMI_003Ek__BackingField;

		private GameObject AEICMABAHCG;

		protected sealed override GameObject KJLKNAGMMCE => null;

		protected override float OAKBDKPCEDF => 0f;

		public int DataCount
		{
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		protected override void ScrollTo(int FOILGBFCGHM, float GFABKJBCONO, float KLKBEOIBKDL = 0.5f, Action LOCICNAEAFA = null)
		{
		}

		protected override void JumpTo(int FOILGBFCGHM, float KLKBEOIBKDL = 0.5f)
		{
		}

		[CompilerGenerated]
		private int CLAOKGOFIFK()
		{
			return 0;
		}

		protected override void AEDCACJOFOK()
		{
		}

		public virtual void UpdateContents(IList<TItemData> EOCNJILNIFF)
		{
		}

		[CompilerGenerated]
		private float CFCMCNLBKLH()
		{
			return 0f;
		}

		protected virtual void OLIPCDCPEBO<TGroup>(ScrollRectCell<TItemData, TContext> PGMBLNOOCKJ) where TGroup : ScrollRectCell<TItemData[], TContext>
		{
		}

		protected abstract void NEOEGAPDJID();

		[CompilerGenerated]
		private float FGLIGFFPOKB()
		{
			return 0f;
		}

		protected override void CAABMEBMEJE(int FOILGBFCGHM, float GFABKJBCONO, HIBCHPEFBPH AEMMLGBNAKI, float KLKBEOIBKDL = 0.5f, Action LOCICNAEAFA = null)
		{
		}
	}
	public abstract class GridViewCustomized<TItemData> : GridViewCustomized<TItemData, BKCMHIPPJBL>
	{
	}
}
