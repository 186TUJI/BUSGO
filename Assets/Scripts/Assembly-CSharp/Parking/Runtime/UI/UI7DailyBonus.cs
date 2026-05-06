using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.UIModule;
using Parking.Runtime.Config;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UI7DailyBonus : UIBase
	{
		private class HNNMPPBPFJA
		{
			private readonly GameObject DHMBFMAOLPJ;

			private readonly Animation NCFCMJEHJMA;

			public virtual void IGEAOIJBCJJ()
			{
			}

			public float CCFDJGPOCDC()
			{
				return 0f;
			}

			public virtual void FJHAKGJAKBE(Sprite DPFAMBKAGCH)
			{
			}

			public virtual void ANHHGMMIEGA(string DEALOMPLLFN)
			{
			}

			public virtual void LBPNKKJJOPN()
			{
			}

			public HNNMPPBPFJA(Transform NFNNENBGKFL)
			{
			}

			public virtual void LADLFAAPICM()
			{
			}
		}

		private class AGHNJPCIKLB : HNNMPPBPFJA
		{
			private readonly Image EBEMKLFPOID;

			private readonly TextMeshProUGUI MDOFNEMMCOF;

			private readonly TextMeshProUGUI ANNOCEDAMEA;

			private readonly TextMeshProUGUI DDCFCAOLKNJ;

			protected static readonly Color IFNKCLALNGC;

			protected static readonly Color BMOKPHJBAHO;

			public AGHNJPCIKLB(Transform NFNNENBGKFL)
			{
			}

			public override void LBPNKKJJOPN()
			{
			}

			public override void IGEAOIJBCJJ()
			{
			}

			public override void FJHAKGJAKBE(Sprite DPFAMBKAGCH)
			{
			}

			public override void LADLFAAPICM()
			{
			}

			public override void ANHHGMMIEGA(string DEALOMPLLFN)
			{
			}
		}

		private sealed class FMBOIFMGCBM
		{
			public bool success;

			public UI7DailyBonus _003C_003E4__this;

			internal void LMAHGBFFKPP()
			{
			}

			internal void CNHGBCIKCNI()
			{
			}
		}

		private sealed class PHGODCIFOKP : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UI7DailyBonus _003C_003E4__this;

			public DailyBonusReward reward;

			public int rate;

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
			public PHGODCIFOKP(int _003C_003E1__state)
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
		private ButtonCustomized closeBtn;

		[SerializeField]
		private ButtonCustomized m_AdBtn;

		[SerializeField]
		private ButtonCustomized m_ClaimBtn;

		[SerializeField]
		private GameObject m_GrayBtn;

		[SerializeField]
		private Transform adapter;

		[Header("Sprites")]
		[SerializeField]
		private Sprite m_YellowBg;

		[SerializeField]
		private Sprite m_BlueBg;

		[Header("Anim")]
		[SerializeField]
		private float m_CloseWaitTime;

		private bool IPLFHFEGFNJ;

		private HNNMPPBPFJA[] DGNNPDMPJLK;

		private int BKDJPHKOELC;

		private UnityAction HDGHJHKPACL;

		[IteratorStateMachine(typeof(PHGODCIFOKP))]
		private IEnumerator IBEDDONPKAN(DailyBonusReward IHGNBAAFPKC, int JFEABNJKIKP)
		{
			return null;
		}

		protected override void DEKOADBCKLK()
		{
		}

		private void PIMFOMPJANF()
		{
		}

		public override void OnLocalizationUpdated(DFKKCPCBEKM LFPENGPPLFI)
		{
		}

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		private void PIJIDLNOAHJ()
		{
		}

		protected override void CIHHHPIIBKK()
		{
		}

		protected override void ELGPHPCMFDM()
		{
		}
	}
}
