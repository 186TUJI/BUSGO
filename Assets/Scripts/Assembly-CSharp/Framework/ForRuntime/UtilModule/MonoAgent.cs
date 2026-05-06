using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine;

namespace Framework.ForRuntime.UtilModule
{
	public class MonoAgent : MonoSingleton<MonoAgent>
	{
		private sealed class MFNAFLPNCHN : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float InTime;

			public GameObject InGameObj;

			public bool InNeedGc;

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
			public MFNAFLPNCHN(int _003C_003E1__state)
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

		private sealed class MOKNBCLDEHA : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MonoAgent _003C_003E4__this;

			public bool InNeedGc;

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
			public MOKNBCLDEHA(int _003C_003E1__state)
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

		private const float FHJHHKOJPHB = 60f;

		private float MLENMNPAMDI;

		[IteratorStateMachine(typeof(MOKNBCLDEHA))]
		private IEnumerator PLLPNAJJFFD(bool POIBKJDIENJ)
		{
			return null;
		}

		public void Stop(Coroutine BMAPJJEOEFE)
		{
		}

		public void ReqUnloadUnusedAndGc(bool POIBKJDIENJ = true)
		{
		}

		[IteratorStateMachine(typeof(MFNAFLPNCHN))]
		private IEnumerator AJMGFLLPDCO(GameObject AOAPEBMIJPL, float DLNJGENLBKL, bool POIBKJDIENJ)
		{
			return null;
		}

		public Coroutine Run(IEnumerator JMNGLFCPJHH)
		{
			return null;
		}

		public void ReqDestroyAndGc(GameObject AOAPEBMIJPL, float DLNJGENLBKL = 0f, bool POIBKJDIENJ = true)
		{
		}
	}
}
