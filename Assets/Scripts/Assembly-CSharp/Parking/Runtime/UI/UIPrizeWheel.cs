using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.UIModule;
using Parking.Runtime.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UIPrizeWheel : UIBase
	{
		private enum FACDCCGCLIF
		{
			Waiting = 0,
			Countdown = 1,
			End = 2
		}

		private sealed class AOOMIGOHIED : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIPrizeWheel _003C_003E4__this;

			public bool ad;

			public int index;

			private int _003Ci_003E5__2;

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
			public AOOMIGOHIED(int _003C_003E1__state)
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

		[Header("Component")]
		[SerializeField]
		private ButtonCustomized m_CloseBtn;

		[SerializeField]
		private Transform m_RouletteTrans;

		[SerializeField]
		private CanvasGroup spinBtnGroup;

		[SerializeField]
		private CanvasGroup adSpinBtnGroup;

		[SerializeField]
		private CanvasGroup adSpinBtnGrayGroup;

		[SerializeField]
		private GameObject spinGreen;

		[SerializeField]
		private GameObject spinGray;

		[SerializeField]
		private ButtonCustomized m_SpinBtn;

		[SerializeField]
		private ButtonCustomized m_AdSpinBtn;

		[SerializeField]
		private ButtonCustomized m_AdSpinGrayBtn;

		[SerializeField]
		private RectTransform progress;

		[SerializeField]
		private TextMeshProUGUI cur;

		[SerializeField]
		private TextMeshProUGUI target;

		[SerializeField]
		private Animation bulbAni;

		[SerializeField]
		private TextMeshProUGUI spinHelp;

		[Header("Timer")]
		[SerializeField]
		private TextMeshProUGUI countDownTxt;

		private int BBABDIDDKID;

		[EECNACDHNBL("Data")]
		[COBCDDPPODL("旋转动画圈数", null)]
		[SerializeField]
		private int m_NumOfAnimRotate;

		[COBCDDPPODL("转盘旋转动画时长", null)]
		[SerializeField]
		private float m_RotateAnimTime;

		[COBCDDPPODL("转盘停下后等待时长", null)]
		[SerializeField]
		private float m_RotateEndWaitTime;

		[COBCDDPPODL("进度条总长度", null)]
		[SerializeField]
		private float m_progressLength;

		private BKBEBDIKLPL CLBIKDFIPAG;

		private ConfPrizeWheel POOIDMDAFND;

		private List<RewardPropItem> AHAECPDPBFP;

		private CoinLab AGDKDPGGBFO;

		private FACDCCGCLIF OMGLBKEEILO;

		private void BEEHEPIEAIK()
		{
		}

		private void FCPGNODGJNH()
		{
		}

		private void KLNLDIIOGNB()
		{
		}

		private void JGAHGAPPCDI(bool MLNPNCHFJHH, bool GCJGNPHIAAO)
		{
		}

		private void INNPPIGNADN(string BKCOFKPGNAK)
		{
		}

		private void MFNBGFKFMJH(bool MLNPNCHFJHH, int PMBODDMOPOP, int ENNHJAFAOMB)
		{
		}

		protected override void FJCCBGNDPOP()
		{
		}

		private void KFAHMPCJNAE(bool KMIKBEBMIAK)
		{
		}

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		public override void OnLocalizationUpdated(DFKKCPCBEKM LFPENGPPLFI)
		{
		}

		private void ICAHLCHPOOJ()
		{
		}

		protected override void CIHHHPIIBKK()
		{
		}

		protected override void ELGPHPCMFDM()
		{
		}

		[IteratorStateMachine(typeof(AOOMIGOHIED))]
		private IEnumerator CIMCCDDGFEB(int OEIJNIANOGE, bool NOLNMMBHLCE)
		{
			return null;
		}

		[CompilerGenerated]
		private void FPLCHKJOION()
		{
		}
	}
}
