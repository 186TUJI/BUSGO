using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine.Networking;

namespace CarJam.Util
{
	public class MgrRes : MonoSingleton<MgrRes>
	{
		private sealed class PNOGHCIJCFC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string path;

			public Action<string> endAction;

			private UnityWebRequest _003Crequest_003E5__2;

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
			public PNOGHCIJCFC(int _003C_003E1__state)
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

		private sealed class GIMGHDLOMHC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string path;

			public Action<byte[]> endAction;

			private UnityWebRequest _003Crequest_003E5__2;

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
			public GIMGHDLOMHC(int _003C_003E1__state)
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

		public void LoadPackageResource(string NNNACEMIMDA, Action<string> PGEBFICKHCA)
		{
		}

		public void LoadPackageResource(string NNNACEMIMDA, Action<byte[]> PGEBFICKHCA)
		{
		}

		[IteratorStateMachine(typeof(GIMGHDLOMHC))]
		private IEnumerator AHHCNJGDDLB(string NNNACEMIMDA, Action<byte[]> PGEBFICKHCA)
		{
			return null;
		}

		[IteratorStateMachine(typeof(PNOGHCIJCFC))]
		private IEnumerator AHHCNJGDDLB(string NNNACEMIMDA, Action<string> PGEBFICKHCA)
		{
			return null;
		}
	}
}
