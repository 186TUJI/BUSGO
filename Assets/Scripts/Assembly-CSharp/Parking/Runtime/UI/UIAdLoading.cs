using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine;

namespace Parking.Runtime.UI
{
	public class UIAdLoading : MonoSingleton<UIAdLoading>
	{
		private sealed class LFPEBOMHGIJ : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIAdLoading _003C_003E4__this;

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
			public LFPEBOMHGIJ(int _003C_003E1__state)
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

		[SerializeField]
		private GameObject adLoading;

		private bool AMHGOKAOKPA;

		private WaitForSeconds BGJNMIKMKHM;

		private WaitForSeconds DCGALFPAOAC;

		private Coroutine JDNKKIIOLLA;

		[IteratorStateMachine(typeof(LFPEBOMHGIJ))]
		private IEnumerator DODMHMBGANI()
		{
			return null;
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}
	}
}
