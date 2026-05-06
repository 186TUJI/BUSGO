using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine.Networking;

namespace Framework.ForRuntime.NetworkModule
{
	public class RequestUtil : MonoSingleton<RequestUtil>
	{
		private sealed class BFMMFDLADJC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string InUrl;

			public Action<bool, string> InCallback;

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
			void IDisposable.Dispose()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			private void NJPCFAHOIAC()
			{
			}

			[DebuggerHidden]
			public BFMMFDLADJC(int _003C_003E1__state)
			{
			}
		}

		private sealed class CPMGCPLKFCK : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string InUrl;

			public string InJsonData;

			public Action<bool, string> InCallback;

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

			[DebuggerHidden]
			public CPMGCPLKFCK(int _003C_003E1__state)
			{
			}

			private void NJPCFAHOIAC()
			{
			}
		}

		private static readonly byte[] JMIMPELMFBP;

		[IteratorStateMachine(typeof(BFMMFDLADJC))]
		private IEnumerator LMKOGBJLNCK(string CMMDHMPGAGI, Action<bool, string> OKDPHBGNEMD)
		{
			return null;
		}

		public void Post(string CMMDHMPGAGI, string FCJHGKDADJN, Action<bool, string> OKDPHBGNEMD = null)
		{
		}

		public void Get(string CMMDHMPGAGI, Action<bool, string> OKDPHBGNEMD = null)
		{
		}

		[IteratorStateMachine(typeof(CPMGCPLKFCK))]
		private IEnumerator IGBLOAKPONI(string CMMDHMPGAGI, string FCJHGKDADJN, Action<bool, string> OKDPHBGNEMD)
		{
			return null;
		}
	}
}
