using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.ForRuntime.UtilModule
{
	public abstract class ScrollRect<TItemData> : ScrollRect<TItemData, NBGKEPGFKCC>
	{
	}
	[RequireComponent(typeof(ScrollRectCustomized))]
	public abstract class ScrollRect<TItemData, TContext> : ScrollViewCustomized<TItemData, TContext> where TContext : class, IGMNCLGFBOF, new()
	{
		[SerializeField]
		protected float m_ReuseCellMarginCount;

		[SerializeField]
		protected float m_PaddingHead;

		[SerializeField]
		protected float m_PaddingTail;

		[SerializeField]
		protected float m_Spacing;

		private ScrollRectCustomized GDEIGHDPHIC;

		protected abstract float OAKBDKPCEDF { get; }

		protected virtual bool EPDLBOPHKAN => false;

		protected ScrollRectCustomized MEMKADOIHCC => null;

		private float ELOLLENLNCH => 0f;

		private float EMPIOABNNJO => 0f;

		private float IEEBIBDPJKF => 0f;

		private float MDKKDGCHBAO => 0f;

		[CompilerGenerated]
		private (float, float) MPCLPJGMHHK()
		{
			return default((float, float));
		}

		protected void ELKKPOAMEHO()
		{
		}

		protected virtual void ScrollTo(int JMBPLOGGMOL, float GFABKJBCONO, float KLKBEOIBKDL = 0.5f, Action LOCICNAEAFA = null)
		{
		}

		protected new void EGNBMMPKKIL(float JFEOKHEAFBG)
		{
		}

		protected float MDGGDFFBHDJ(float JFEOKHEAFBG)
		{
			return 0f;
		}

		private void AOBOFNAACID(float JFEOKHEAFBG)
		{
		}

		protected override void MCMEBPEEBMB()
		{
		}

		protected override void UpdateContents(IList<TItemData> EOCNJILNIFF)
		{
		}

		protected virtual void CAABMEBMEJE(int JMBPLOGGMOL, float GFABKJBCONO, HIBCHPEFBPH AEMMLGBNAKI, float KLKBEOIBKDL = 0.5f, Action LOCICNAEAFA = null)
		{
		}

		protected override void HJFMNBCFPFF()
		{
		}

		protected void PFNENNIBAMO()
		{
		}

		protected virtual void OnValidate()
		{
		}

		protected override void AEDCACJOFOK()
		{
		}

		protected void EEMLFHLBLOO(float NKKLJEGMKPL)
		{
		}

		protected float JDOBDPGMKLC(float JFEOKHEAFBG, float KLKBEOIBKDL)
		{
			return 0f;
		}

		private void LHBPMCIIBJJ(float HJKEPJPDFOA)
		{
		}

		protected float JDOBDPGMKLC(float JFEOKHEAFBG)
		{
			return 0f;
		}

		protected virtual void JumpTo(int FOILGBFCGHM, float KLKBEOIBKDL = 0.5f)
		{
		}
	}
}
