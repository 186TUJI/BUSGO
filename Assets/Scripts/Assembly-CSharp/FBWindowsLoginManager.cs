using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

public class FBWindowsLoginManager : MonoBehaviour
{
	private sealed class PCFKGLMIPFP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public RawImage itemImage;

		private Texture2D _003CUserPicture_003E5__2;

		private WWW _003Cwww_003E5__3;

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
		public PCFKGLMIPFP(int _003C_003E1__state)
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

	public FBWindowsLogsManager Logger;

	public InputField Permissions;

	public RawImage UserImage;

	public Text UserName;

	[CompilerGenerated]
	private void PNFNGFGEFIC(ILocaleResult MPNHIIGBHFH)
	{
	}

	public void LogInPublishButton()
	{
	}

	public void LogOutButton()
	{
	}

	public void LogInReadButton()
	{
	}

	public void GetCurrentProfile()
	{
	}

	private void FFIFLKOFKJA(ILoginResult MPNHIIGBHFH)
	{
	}

	[IteratorStateMachine(typeof(PCFKGLMIPFP))]
	private IEnumerator BPGCKFHCHFF(string BMEAIALPLNG, RawImage ALMBOOCKLMJ)
	{
		return null;
	}

	[CompilerGenerated]
	private void FAPKPIGJCLD(IProfileResult MPNHIIGBHFH)
	{
	}

	public void GetUserLocale()
	{
	}
}
