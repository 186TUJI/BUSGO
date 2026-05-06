using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CarJam.Data.Config;
using Framework.ForRuntime.UIModule;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UIThreeForOne : UIBase
	{
		private readonly struct IFOOKFCKNDC
		{
			private sealed class PLDPIKHINFP
			{
				public UnityAction<int> InOnClaimBtnClick;

				public int InIndex;

				internal void HEPBHBMAJLK()
				{
				}
			}

			public readonly int PMBEBABIOFC;

			public readonly Image BLNEIHAEODD;

			public readonly TextMeshProUGUI LALADBIJGAK;

			public readonly Image GAGCOMFBCCE;

			public readonly TextMeshProUGUI HDBMCCIPJCO;

			public void MAACMLNBCNK(Sprite CMOGKDNIDMK, string AIOBGONIIDP, Sprite MPHEBFIKEAO, string DMFCPPNKLEJ)
			{
			}

			public IFOOKFCKNDC(int JMBPLOGGMOL, Transform JPAGAPMFBHF, UnityAction<int> HBINPEAFOEF)
			{
				PMBEBABIOFC = 0;
				BLNEIHAEODD = null;
				LALADBIJGAK = null;
				GAGCOMFBCCE = null;
				HDBMCCIPJCO = null;
			}
		}

		private sealed class CEOEKBJPLEE
		{
			public Sprite leftSprite;

			public Sprite rightSprite;

			internal void CDAHNPEBPDC(Sprite InSprite)
			{
			}

			internal void KOABLIEMFPC(Sprite InSprite)
			{
			}
		}

		private sealed class JENFPEOILEG
		{
			public bool success;

			public UIThreeForOne _003C_003E4__this;

			public int InId;

			internal void PCJCHILJPKE()
			{
			}

			internal void DPLLKMOCDDB()
			{
			}
		}

		private sealed class JPNHCJHCDGC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public object InParam;

			public UIThreeForOne _003C_003E4__this;

			private CEOEKBJPLEE _003C_003E8__1;

			private int _003Ci_003E5__2;

			private IFOOKFCKNDC _003Citem_003E5__3;

			private ThreeForOneReward _003Creward_003E5__4;

			private HIOHBFIPBMA _003CpropsKey1_003E5__5;

			private HIOHBFIPBMA _003CpropsKey2_003E5__6;

			private string _003CleftValue_003E5__7;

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
			public JPNHCJHCDGC(int _003C_003E1__state)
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
		private ButtonCustomized m_CloseBtn;

		[SerializeField]
		private Transform[] m_ItemArr;

		private IFOOKFCKNDC[] OPMFLBCHPJL;

		private List<ThreeForOneReward> NMKBDFEMHHL;

		private JGPNAOFMEJI FPCPHGBBPEE;

		private void AOLFAJGCPDF()
		{
		}

		private void OAAGCLAIJAH(int CDKLGHGMJKP)
		{
		}

		[IteratorStateMachine(typeof(JPNHCJHCDGC))]
		protected override IEnumerator LAJFMKCDEHM(object CJMPBLOHDDN)
		{
			return null;
		}

		protected override void ELGPHPCMFDM()
		{
		}
	}
}
