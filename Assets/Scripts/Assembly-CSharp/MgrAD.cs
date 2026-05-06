using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine.Events;

public class MgrAD : MonoSingleton<MgrAD>
{
	private sealed class DKCMIALCPJF
	{
		public Action endAction;

		internal void CLJACJOJHFM()
		{
		}
	}

	private sealed class CAHOFLIFHNC
	{
		public UnityAction closeAction;

		internal void CEOMFIKDGCI()
		{
		}
	}

	private sealed class DEDFODHMHGF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action action;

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
		public DEDFODHMHGF(int _003C_003E1__state)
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

	public const int PLAY_IAD_COUNT = 2;

	private const int MFILLGAKDPG = 1;

	[CompilerGenerated]
	private bool _003CPIEHEKNCHBD_003Ek__BackingField;

	private DateTime JGLLKJOBEFG;

	public bool hasAdVideo => false;

	public bool hasIAD => false;

	public bool ShowColdStartIAD
	{
		[CompilerGenerated]
		get
		{
			return false;
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public void StartWaitTestGroupToInvoke(Action IGHMIICGHDH)
	{
	}

	public void SetShowColdStartIAD()
	{
	}

	private void KLOOFHDBMDL()
	{
	}

	public void CheckHideBanner()
	{
	}

	public void RegisterVideoDismissedEvent(Action IGHMIICGHDH)
	{
	}

	public void CheckShowBanner()
	{
	}

	private void NHAHKOPGHLF()
	{
	}

	public bool ShowADVideo(string LDNFALHHLIE, Action IDFPJEDKLMN = null, UnityAction GGOALIFDAKB = null, Action LGOMKLDMFBO = null)
	{
		return false;
	}

	private bool LFJEIECEEHA()
	{
		return false;
	}

	public void PushADInterstitialPaidEvent(Action<string> IGHMIICGHDH)
	{
	}

	public void DestroyBanner()
	{
	}

	public void CheckToRequestIAD()
	{
	}

	private void DBCFMHCELPE()
	{
	}

	[CompilerGenerated]
	private void BFILDNENGDI()
	{
	}

	public void PushADVideoRewardEvent(Action<string> IGHMIICGHDH)
	{
	}

	public void CheckRequestIadAndBanner()
	{
	}

	private void EHELHJFNKID()
	{
	}

	[IteratorStateMachine(typeof(DEDFODHMHGF))]
	private IEnumerator AKMDBNLBKDP(Action IGHMIICGHDH)
	{
		return null;
	}

	private void CPNAIMKPMNE()
	{
	}

	public void RegisterInterstitialDismissedEvent(Action IGHMIICGHDH)
	{
	}

	public void BeginRequestBanner()
	{
	}

	public bool ShowInterstitialAD(string JNFNAIBJDBA, Action PGEBFICKHCA = null)
	{
		return false;
	}

	public bool CheckGameWinCount_Banner()
	{
		return false;
	}

	public void ShowBannerAD(bool ACCEEJJOBPP, bool LKKDPNJGJMH = false)
	{
	}

	private bool DLEOONJIDOM()
	{
		return false;
	}

	public void Init()
	{
	}

	public bool CheckGameWinCount_IAD()
	{
		return false;
	}

	public void StopLoadIAD()
	{
	}

	[CompilerGenerated]
	private void GJNDBCCEGHG()
	{
	}
}
