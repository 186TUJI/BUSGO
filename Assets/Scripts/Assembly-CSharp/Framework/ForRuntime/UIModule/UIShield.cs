using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.ForRuntime.UIModule
{
	public class UIShield : MonoBehaviour, MBDIDKHPMJP
	{
		private sealed class HAKHCJKGLLG : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIShield _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public HAKHCJKGLLG(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private int _003CDAGLAMEOAAG_003Ek__BackingField;

		private CanvasGroup FCEMGBNNALM;

		public int NumOfTimesShown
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

		[IteratorStateMachine(typeof(HAKHCJKGLLG))]
		public IEnumerator Initialize()
		{
			return null;
		}

		public void Hide()
		{
		}

		public void Show()
		{
		}
	}
}
