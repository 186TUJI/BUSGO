using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Framework.ForRuntime.UIModule;
using Parking.Runtime.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UICollection : UIBase
	{
		private class EMNKNCJAJLJ
		{
			private class BKBBGKDBAHJ
			{
				private readonly RectTransform ONOALGJANNO;

				private readonly CanvasGroup FCEMGBNNALM;

				private readonly Image EPPGCMMEAKI;

				private readonly TextMeshProUGUI BAKFAKPFNKL;

				public void AEDCACJOFOK(RewardPropItem GEKADFHMONN, Vector2 DFGNGHPBHEF)
				{
				}

				[CompilerGenerated]
				private void NEFIPMHAEHN(Sprite HOIBODGBBKK)
				{
				}

				public BKBBGKDBAHJ(Transform JPAGAPMFBHF)
				{
				}

				public void DPHKLHFCFIH()
				{
				}
			}

			private readonly RectTransform ONOALGJANNO;

			private readonly CanvasGroup FCEMGBNNALM;

			private readonly RectTransform OIFIAMFIKGO;

			private readonly RectTransform JLGPENKBBPD;

			private readonly List<BKBBGKDBAHJ> NMKBDFEMHHL;

			private int JMALLNCNECA;

			private float HKKKPIGGPDB;

			private bool ALDIAFMPJON;

			private TweenerCore<float, float, FloatOptions> ECLFGNPHHIO;

			public void AKDKMKDGCCC()
			{
			}

			public void AAPNNJJIPAJ(RewardPropItem[] OHHFJEEFKCN, Vector3 FBBNALCEKFD, float KLKJKIDANPH, float GAPAPFEBAOG, float AOPHPOGJKNC)
			{
			}

			[CompilerGenerated]
			private void CJCJBEEKJAE()
			{
			}

			private void OOFEDHNAFKE()
			{
			}

			public EMNKNCJAJLJ(RectTransform HBOMAGLJCED)
			{
			}
		}

		private sealed class OGMLEILNEOI : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UICollection _003C_003E4__this;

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
			public OGMLEILNEOI(int _003C_003E1__state)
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
		private TextMeshProUGUI m_TitleText;

		[SerializeField]
		private ButtonCustomized m_CloseBtn;

		[SerializeField]
		private GameObject m_BinderRoot;

		[SerializeField]
		private ScrollRect m_ScrollRect;

		[SerializeField]
		private RectTransform m_ContentRectTrans;

		[SerializeField]
		private GameObject m_ItemPrefab;

		[SerializeField]
		private RectTransform m_BubbleRectTrans;

		[Header("Data")]
		[SerializeField]
		private float m_PaddingTop;

		[SerializeField]
		private float m_PaddingBottom;

		[SerializeField]
		private float m_BubbleFadeInDuration;

		[SerializeField]
		private float m_BubbleShowDuration;

		[SerializeField]
		private float m_BubbleFadeOutDuration;

		private const float MMNEPGOJBIM = 1090f;

		private const float JAMECGGCICE = 250f;

		private OFAIHKBMGHC OJNGFEAFPEJ;

		private int GFBDDDEIDLL;

		private int GIEPAOOOIAC;

		private NIBELAOJDPK LMDABKJONFB;

		private List<UICollectionItem> OHAMFEGEHKO;

		private int PEAIOILCBAB;

		private float GEIMJFIBAJA;

		private float ENGEBHJFKIC;

		private AEGLNADHCOK IFOCDIADGMF;

		private EMNKNCJAJLJ EFJFLGOAPBI;

		private void GNNOLCLNJNC(Vector2 DFGNGHPBHEF)
		{
		}

		private void FFKAENOENDN(int JMBPLOGGMOL)
		{
		}

		[IteratorStateMachine(typeof(OGMLEILNEOI))]
		protected override IEnumerator LAJFMKCDEHM(object CJMPBLOHDDN)
		{
			return null;
		}

		protected override void CIHHHPIIBKK()
		{
		}

		public void JumpTo(int JMBPLOGGMOL)
		{
		}

		protected override void ELGPHPCMFDM()
		{
		}

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}
	}
}
