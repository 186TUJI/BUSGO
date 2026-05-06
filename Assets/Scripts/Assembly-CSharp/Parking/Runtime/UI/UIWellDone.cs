using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Framework.ForRuntime.UIModule;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UIWellDone : UIBase
	{
		private sealed class PFLKGBGLMBO : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIWellDone _003C_003E4__this;

			private string[] _003Ctxt_003E5__2;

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
			public PFLKGBGLMBO(int _003C_003E1__state)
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

		private sealed class DFKBIGCIKBC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIWellDone _003C_003E4__this;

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
			public DFKBIGCIKBC(int _003C_003E1__state)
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
		private RectTransform bottom;

		[SerializeField]
		private ButtonCustomized adBtn;

		[SerializeField]
		private ButtonCustomized continueBtn;

		[SerializeField]
		private GameObject coin;

		[SerializeField]
		private RectTransform dialAdapter;

		[SerializeField]
		private TextMeshProUGUI coinTxt;

		[SerializeField]
		private TextMeshProUGUI coinGrayBtn;

		[SerializeField]
		private TextMeshProUGUI continueBtnTxt;

		[SerializeField]
		private TextMeshProUGUI rewardCoinTxt;

		[SerializeField]
		private RectTransform m_PackRect;

		[Header("Cursor")]
		[SerializeField]
		private GameObject dial;

		[SerializeField]
		private Transform cursor;

		[SerializeField]
		private float cursorMovingTime;

		[SerializeField]
		private AnimationCurve cursorMovingCurve;

		[Header("Btn")]
		[SerializeField]
		private float btnMoveTime;

		[SerializeField]
		private Ease btnMoveEase;

		private bool OAHGNJALJHB;

		private bool OHFCDABBEPO;

		private int FBHKDHCOCKF;

		private int[] GOEJPMNEJKK;

		private int[] CPMKIBEPGNJ;

		private int GKPFNLMMMFK;

		private string[] BJGCPNEPKIB;

		private string[] FOHFJFLNKCP;

		private float[] JLDDADLNDJJ;

		private Vector3 DACEKBPAIDH;

		private bool PBJFEIFNKIN;

		private bool GJKAFPNBGCK;

		private int CNMEIPBMHPK;

		private Coroutine EKJKOAFJMMI;

		private Coroutine GELMBMDGBAC;

		private Tween MENJBAEABDG;

		private Transform BEDCAHFELBM;

		private Transform HDCHDOKIDOA;

		private RectTransform ONGNAMHOBAG;

		private bool AIGKMJHHECF;

		private bool KKPJKHNHEAO;

		private bool BCGODFJGPJL;

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		private void HOMDKBKAPKC()
		{
		}

		protected override void ELGPHPCMFDM()
		{
		}

		private void DMBDCDPALLI()
		{
		}

		[CompilerGenerated]
		private void DCKDIDDBCLM()
		{
		}

		protected override void DEKOADBCKLK()
		{
		}

		private void MKNMBHEMILF(int MBPIFHBINIA)
		{
		}

		[IteratorStateMachine(typeof(PFLKGBGLMBO))]
		private IEnumerator BEDPDLGKPCM()
		{
			return null;
		}

		[CompilerGenerated]
		private void JKGCJNBPKAD()
		{
		}

		[IteratorStateMachine(typeof(DFKBIGCIKBC))]
		private IEnumerator NEEOAMEFAAL()
		{
			return null;
		}

		protected override void CIHHHPIIBKK()
		{
		}

		private void IIFJEFLPCPM()
		{
		}

		private void ICIGNJOBFKK()
		{
		}

		private void MNDKOJKDFPE()
		{
		}
	}
}
