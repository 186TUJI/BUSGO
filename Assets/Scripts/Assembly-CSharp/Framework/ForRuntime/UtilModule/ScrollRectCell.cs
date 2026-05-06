using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.ForRuntime.UtilModule
{
	public abstract class ScrollRectCell<TItemData, TContext> : MonoBehaviour where TContext : class, new()
	{
		[CompilerGenerated]
		private int _003CMDBGNNKHNOI_003Ek__BackingField;

		[CompilerGenerated]
		private TContext _003CKMPCODDOKAL_003Ek__BackingField;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public virtual bool IsVisible => false;

		protected TContext IBIKIIOECCC
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public virtual void SetContext(TContext PIPBBFNNANO)
		{
		}

		public abstract void UpdatePosition(float JFEOKHEAFBG);

		public virtual void Initialize()
		{
		}

		public virtual void SetVisible(bool KOMKGFHAMDM)
		{
		}

		public abstract void UpdateContent(TItemData BKLNDAOEBMG);
	}
	public abstract class ScrollRectCell<TItemData> : ScrollRectCell<TItemData, MOFKLAIDPNH>
	{
		public sealed override void SetContext(MOFKLAIDPNH PIPBBFNNANO)
		{
		}
	}
}
