using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.ForRuntime.UtilModule
{
	public abstract class ScrollViewCustomized<TItemData, TContext> : MonoBehaviour where TContext : class, new()
	{
		[SerializeField]
		[Range(0.01f, 1f)]
		protected float m_CellInterval;

		[SerializeField]
		[Range(0f, 1f)]
		protected float m_ScrollOffset;

		[SerializeField]
		protected bool m_Loop;

		[SerializeField]
		protected Transform m_CellContent;

		private readonly IList<ScrollRectCell<TItemData, TContext>> JCDKALKNJGE;

		protected bool KBIPBDNKNBH;

		protected float NPMIENEAIKD;

		[CompilerGenerated]
		private IList<TItemData> _003CMMNAMELMJCA_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TContext _003CKMPCODDOKAL_003Ek__BackingField;

		protected abstract GameObject KJLKNAGMMCE { get; }

		protected IList<TItemData> HCEKDHMHIFN
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		protected TContext IBIKIIOECCC
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		private void IOGGEHHHPEN(float DJLEPLJBHJN, int OINKCMIHPOH, bool DEJEFAHJAEN)
		{
		}

		protected virtual void UpdateContents(IList<TItemData> CBEAMICHPFD)
		{
		}

		private void EGNBMMPKKIL(float JFEOKHEAFBG, bool DEJEFAHJAEN)
		{
		}

		protected virtual void MCMEBPEEBMB()
		{
		}

		protected virtual void HJFMNBCFPFF()
		{
		}

		protected virtual void EGNBMMPKKIL(float JFEOKHEAFBG)
		{
		}

		protected virtual void AEDCACJOFOK()
		{
		}

		private void KENCMKHEMDC(float DJLEPLJBHJN)
		{
		}
	}
	public abstract class ScrollViewCustomized<TItemData> : ScrollViewCustomized<TItemData, MOFKLAIDPNH>
	{
	}
}
