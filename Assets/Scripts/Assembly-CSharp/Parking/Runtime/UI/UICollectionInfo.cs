using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Parking.Runtime.Config;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UICollectionInfo : MonoBehaviour
	{
		private sealed class FBHDNIGPNFG : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UICollectionInfo _003C_003E4__this;

			public UnityAction InNextAction;

			private int _003Cprogress_003E5__2;

			private int _003Cstart_003E5__3;

			private int _003Cend_003E5__4;

			private CollectionData _003Cdata_003E5__5;

			private float _003Cdelta1_003E5__6;

			private float _003Cdelta_003E5__7;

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
			public FBHDNIGPNFG(int _003C_003E1__state)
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

		[Header("Collection")]
		[SerializeField]
		private ButtonCustomized m_CollectionBtn;

		[SerializeField]
		private RectTransform m_IconImgRectTrans;

		[SerializeField]
		private Image m_IconImg;

		[SerializeField]
		private Animation m_IconAnim;

		[SerializeField]
		private Slider m_Slider;

		[SerializeField]
		private TextMeshProUGUI m_SliderText;

		[SerializeField]
		private Image m_RewardImg;

		[SerializeField]
		private GameObject m_RewardTextBgGameObj;

		[SerializeField]
		private GameObject m_RewardTextBg1GameObj;

		[SerializeField]
		private TextMeshProUGUI m_RewardText;

		[SerializeField]
		private TextMeshProUGUI m_TimerText;

		[Header("Anim")]
		[SerializeField]
		private float m_SlideAnimTime;

		[SerializeField]
		private float m_IconAnimTime;

		private UILogin AKHGNIHOOOB;

		private OFAIHKBMGHC OJNGFEAFPEJ;

		private int GFBDDDEIDLL;

		private int GIEPAOOOIAC;

		private readonly List<RewardPropItem> NMKBDFEMHHL;

		private PHBOCLCMDMI ICJEBMOJDID;

		private bool FCCMFPLDMBE;

		private const string HENGEAGFGGK = "Receive";

		[CompilerGenerated]
		private void OFGLAAOOGJO(Sprite HOIBODGBBKK)
		{
		}

		public Vector3 GetRewardIconPos()
		{
			return default(Vector3);
		}

		public void OnDisable()
		{
		}

		public void Initialize(UILogin KNNFBCCDJIE, bool OHFJPLOMCCC = false)
		{
		}

		private void LLEDJDMPNAA()
		{
		}

		[IteratorStateMachine(typeof(FBHDNIGPNFG))]
		public IEnumerator OnIconFlyCompleted(UnityAction LDHJOJDPLOA)
		{
			return null;
		}

		public void PopulateData()
		{
		}

		private void JEPIEIOEOKF(RewardPropItem[] KGDKKAGNNAE)
		{
		}

		private void CNLEBPGMNCD()
		{
		}

		private void JNEKHCLJFGL()
		{
		}

		private void CFPHONHDMGM(bool NOOAKKPBABD)
		{
		}

		private void OCPMNNGCPKB(int CBIHEBJIOBG, int GFEFFCCLNKO, UnityAction LDHJOJDPLOA)
		{
		}

		[CompilerGenerated]
		private void ODAFHOEGBLG(Sprite HOIBODGBBKK)
		{
		}
	}
}
