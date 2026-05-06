using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Parking.Runtime.UI
{
	public class UIPurchaseLoading : MonoSingleton<UIPurchaseLoading>
	{
		private sealed class KCAHHIMGMBN : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIPurchaseLoading _003C_003E4__this;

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
			public KCAHHIMGMBN(int _003C_003E1__state)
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
		private GameObject m_PurchaseLoading;

		private bool AMHGOKAOKPA;

		private WaitForSeconds DCGALFPAOAC;

		private Coroutine JDNKKIIOLLA;

		private void KKFEMCPPFAP(string KOKLICMOOKG)
		{
		}

		private void AKDKMKDGCCC(string KOKLICMOOKG)
		{
		}

		public void Init()
		{
		}

		private void AKDKMKDGCCC(string KOKLICMOOKG, Product AEMHAAGIPGB)
		{
		}

		[IteratorStateMachine(typeof(KCAHHIMGMBN))]
		private IEnumerator DODMHMBGANI()
		{
			return null;
		}
	}
}
