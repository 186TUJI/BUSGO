using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using UnityEngine.Networking;

public static class CJEGKFKEELC
{
	private sealed class FHIPEHIDIIP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string InUrl;

		public Action<string> InOnSuccess;

		public Action<long, string> InOnFail;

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
		public FHIPEHIDIIP(int _003C_003E1__state)
		{
		}

		private void NJPCFAHOIAC()
		{
		}
	}

	private sealed class ODKLGBOCHGF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string InUrl;

		public string InData;

		public Action<string> InOnSuccess;

		public Action<long, string> InOnFail;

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
		public ODKLGBOCHGF(int _003C_003E1__state)
		{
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
	}

	private sealed class MKCFJBDOOJP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string InContent;

		public string InFileName;

		public string InUrl;

		public Action<string> InOnSuccess;

		public Action<long, string> InOnFail;

		private UnityWebRequest _003Crequest_003E5__2;

		private UploadHandlerRaw _003Cuploader_003E5__3;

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
		public MKCFJBDOOJP(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		private void JJPJFELOPFF()
		{
		}

		private void NJPCFAHOIAC()
		{
		}
	}

	public static void KHIHDMCPBFP(string CMMDHMPGAGI, string ANBFOCFJCGP, string NEDHODNOPCG, Action<string> IBPDPJIJJHE = null, Action<long, string> LDDAEJBBKPF = null)
	{
	}

	[IteratorStateMachine(typeof(FHIPEHIDIIP))]
	private static IEnumerator CMOKBODMOBL(string CMMDHMPGAGI, Action<string> IBPDPJIJJHE, Action<long, string> LDDAEJBBKPF)
	{
		return null;
	}

	private static bool GDPACMKEPBN(object APJGEAJIHOJ, X509Certificate EJKBHEDLHDD, X509Chain AIKHLDIGPBH, SslPolicyErrors KELMPAOIOPM)
	{
		return false;
	}

	[IteratorStateMachine(typeof(ODKLGBOCHGF))]
	private static IEnumerator OJBIBLFJMBO(string CMMDHMPGAGI, string NBLFMONCEJN, Action<string> IBPDPJIJJHE, Action<long, string> LDDAEJBBKPF)
	{
		return null;
	}

	[IteratorStateMachine(typeof(MKCFJBDOOJP))]
	private static IEnumerator AHLOIKOONIE(string CMMDHMPGAGI, string ANBFOCFJCGP, string NEDHODNOPCG, Action<string> IBPDPJIJJHE, Action<long, string> LDDAEJBBKPF)
	{
		return null;
	}

	public static void AFOPLEHPPJN(string CMMDHMPGAGI, Action<string> IBPDPJIJJHE, Action<long, string> LDDAEJBBKPF = null)
	{
	}

	public static void NBAJAPDNEHG(string CMMDHMPGAGI, string NBLFMONCEJN, Action<string> IBPDPJIJJHE = null, Action<long, string> LDDAEJBBKPF = null)
	{
	}
}
