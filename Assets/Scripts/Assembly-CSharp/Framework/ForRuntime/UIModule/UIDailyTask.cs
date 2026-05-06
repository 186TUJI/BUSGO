using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Parking.Runtime.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.ForRuntime.UIModule
{
	public class UIDailyTask : UIBase
	{
		private class BMGABPAMJFI
		{
			public readonly Transform BIGMJMNLGHF;

			private readonly Animation PBBECPKLENH;

			private readonly ButtonCustomized PLFBFDMOPGK;

			public readonly DailyTaskReward GJIBNBIHNGN;

			private readonly Action<BMGABPAMJFI> OGPNJJIPJNP;

			private readonly Animation JCKDNJCJCJO;

			private readonly GameObject OAENKEDHOIM;

			public readonly int FGKAJIFMAFM;

			public BMGABPAMJFI(Transform EKEIGHMBHNM, DailyTaskReward JFGIIAINKJE, int OAHNMNCKBMM, Action<BMGABPAMJFI> IGHMIICGHDH)
			{
			}

			private void AGFJIKGNPEN()
			{
			}

			public void HDIOOCMAKOH()
			{
			}

			public void ALDFBOFAJJK(bool FIPCJJPNLGM)
			{
			}

			public void KGECBPHNBNJ()
			{
			}

			public void KNHGFNCFBGC(bool ACCEEJJOBPP)
			{
			}
		}

		private enum JGLOIJEHDMM
		{
			WaitToSubmit = 0,
			NotFinish = 1,
			Submitted = 2
		}

		private class CACACGAHBCM
		{
			public readonly RectTransform ONOALGJANNO;

			private readonly TextMeshProUGUI DKJJBIJBPNA;

			private readonly TextMeshProUGUI JADAKPPJEBL;

			private readonly TextMeshProUGUI BOAJAJELOBP;

			private readonly TextMeshProUGUI DHJLHLLHBED;

			private readonly TextMeshProUGUI MHBMJCPHDBF;

			private readonly Slider MOCPOHFONJE;

			private readonly GameObject LAEGNPLPIMI;

			private readonly CanvasGroup CFEOGJIGCBH;

			private readonly Image PJEDPNNJGKB;

			private readonly Animation HOJLNGKCNHL;

			private readonly Animation KNFJBOIBKNI;

			public readonly Transform LEGIDBEGOMP;

			private readonly float KBCBFPBINND;

			public readonly DailyTaskInfo CNIPOEGCEKH;

			[CompilerGenerated]
			private JGLOIJEHDMM _003CHPEGDCHNHPN_003Ek__BackingField;

			public JGLOIJEHDMM FDKMBJMMJDD
			{
				[CompilerGenerated]
				get
				{
					return default(JGLOIJEHDMM);
				}
				[CompilerGenerated]
				private set
				{
				}
			}

			public void PKJHFJJKFAH(bool EKKJJBEOHHA)
			{
			}

			public void INNPLGILBFJ()
			{
			}

			public void CEGIAJJBKCE()
			{
			}

			public void ANHHGMMIEGA(DFKKCPCBEKM MCDLCLDPHGI)
			{
			}

			public CACACGAHBCM(Transform EKEIGHMBHNM, DailyTaskInfo DKEDHMNKEFM)
			{
			}

			public void BMGNNODBLDB()
			{
			}
		}

		private sealed class BOOHNIALGHL
		{
			public UIDailyTask _003C_003E4__this;

			public float sliderTime;

			internal void LNGJLLFNOCE()
			{
			}
		}

		private sealed class PPIKABJGAID
		{
			public UIDailyTask _003C_003E4__this;

			public float sliderTime;

			internal void DJFMKOFICAF()
			{
			}
		}

		private sealed class HIJLLEOGGEE
		{
			public GameObject starGameObj;

			public UIDailyTask _003C_003E4__this;

			internal void GMHKJBHBJNG()
			{
			}
		}

		private sealed class ONLDEFHHICA : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIDailyTask _003C_003E4__this;

			private int _003Clength_003E5__2;

			private int _003CmaxDailyStar_003E5__3;

			private int _003Cbefore_003E5__4;

			private int _003Ci_003E5__5;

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
			public ONLDEFHHICA(int _003C_003E1__state)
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

		private sealed class PODIACAJDAL : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIDailyTask _003C_003E4__this;

			private int _003Clength_003E5__2;

			private int _003CmaxWeeklyStar_003E5__3;

			private int _003Cbefore_003E5__4;

			private int _003Ci_003E5__5;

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
			public PODIACAJDAL(int _003C_003E1__state)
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

		private sealed class ODAFKJPJCGJ : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIDailyTask _003C_003E4__this;

			public bool daily;

			public CACACGAHBCM item;

			private HIJLLEOGGEE _003C_003E8__1;

			public bool advance;

			private CACACGAHBCM[] _003Citems_003E5__2;

			private Transform _003CstarTrans_003E5__3;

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
			public ODAFKJPJCGJ(int _003C_003E1__state)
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
		private ButtonCustomized dailyBtn;

		[SerializeField]
		private ButtonCustomized weeklyBtn;

		[SerializeField]
		private Slider slider;

		[SerializeField]
		private GameObject dailyGreenBtn;

		[SerializeField]
		private GameObject dailyBlueBtn;

		[SerializeField]
		private GameObject weeklyGreenBtn;

		[SerializeField]
		private GameObject weeklyBlueBtn;

		[SerializeField]
		private GameObject dailyRedPoint;

		[SerializeField]
		private GameObject weeklyRedPoint;

		[SerializeField]
		private CanvasGroup m_DailyCanvasGroup;

		[SerializeField]
		private CanvasGroup m_WeeklyCanvasGroup;

		[SerializeField]
		private Transform[] m_DailyGiftTransArr;

		[SerializeField]
		private Transform[] m_DailyTaskTransArr;

		[SerializeField]
		private Transform[] m_WeeklyGiftTransArr;

		[SerializeField]
		private Transform[] m_WeeklyTaskTransArr;

		[SerializeField]
		private RectTransform m_DailyContent;

		[SerializeField]
		private RectTransform m_WeeklyContent;

		[SerializeField]
		private TextMeshProUGUI dailyRemainTimeTxt;

		[SerializeField]
		private TextMeshProUGUI weeklyRemainTimeTxt;

		[SerializeField]
		private Transform m_AnimTrans;

		[SerializeField]
		private Transform m_StarTargetTrans;

		[SerializeField]
		private Animation m_StarAnim;

		[SerializeField]
		private GameObject m_StarPrefab;

		[SerializeField]
		private float taskItemHeight;

		private Stack<GameObject> BNGIBMGKOPN;

		private int IPAFJNFMJAD;

		private IAAJNLPJLHM GJHNHALKBGB;

		private bool PAPEPAODFGP;

		private BEAMHJGOOJH GNKFBJLBAPD;

		private BEAMHJGOOJH NHKKNCIDCCO;

		private int ILLJHPILDBO;

		private int EHPOHMLMNLG;

		private int KOGGJBGCGEJ;

		private int IPECEICOLJK;

		private int EGLLBAABDOP;

		private int DIBPJIPKMLI;

		private BMGABPAMJFI[] OCJMKIEHHBB;

		private BMGABPAMJFI[] FOBOCHPBFHI;

		private CACACGAHBCM[] GAGGIANKMEF;

		private CACACGAHBCM[] GDJKMNEIGHL;

		private float LHMBHDPCIFK;

		private float BDJIAHEJFAO;

		[JFAECFBPFKE("完成动画开始等待时长", null, 0.5f)]
		[SerializeField]
		[Header("Animation")]
		private float m_CompletedWaitTime;

		[JFAECFBPFKE("同时多个奖励间隔时长, 不能低于2", null, 0.5f)]
		[SerializeField]
		private float m_ItemInterval;

		[JFAECFBPFKE("星星隐藏动画时长", null, 0.5f)]
		[SerializeField]
		private float m_StarAnimTime;

		[JFAECFBPFKE("星星出生动画时长", null, 0.5f)]
		[SerializeField]
		private float m_StarBornAnimTime;

		[JFAECFBPFKE("星星飞行时长", null, 0.5f)]
		[SerializeField]
		private float m_FlyAnimTime;

		[JFAECFBPFKE("星星飞行x轴曲线", null, 0.5f)]
		[SerializeField]
		private AnimationCurve m_XFlyAnimCurve;

		[JFAECFBPFKE("星星飞行y轴曲线", null, 0.5f)]
		[SerializeField]
		private AnimationCurve m_YFlyAnimCurve;

		[JFAECFBPFKE("星星飞行缩放曲线", null, 0.5f)]
		[SerializeField]
		private AnimationCurve m_StarScaleCurve;

		[JFAECFBPFKE("任务动画流程开始等待时间", null, 0.5f)]
		[SerializeField]
		private float m_TaskAnimWaitTime;

		[COBCDDPPODL("前一个任务星星起飞到下一个任务动画开始的间隔", null)]
		[SerializeField]
		private float m_FlyStarInterval;

		[COBCDDPPODL("最后一个星星飞到目标点后进度条走的时间", null)]
		[SerializeField]
		private float m_SliderTime;

		protected override void CIHHHPIIBKK()
		{
		}

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		private void LFHFJHJNOPB(BMGABPAMJFI GBGDEOLMDIH)
		{
		}

		[CompilerGenerated]
		private void JJIOKDIMBIA()
		{
		}

		private void JCDMDCILMHJ(string FLPLJLOHONF)
		{
		}

		private void DHAMGKBACDK(bool OCOEEGKACEL)
		{
		}

		private void MLECICJPJDK(CACACGAHBCM LIJHEJPFKDC)
		{
		}

		private void JHNKFKJEBKB(string FLPLJLOHONF)
		{
		}

		[IteratorStateMachine(typeof(ONLDEFHHICA))]
		private IEnumerator CMAAAFJCFEK()
		{
			return null;
		}

		[CompilerGenerated]
		private void BEJODIEJCHA()
		{
		}

		private void KBNMNIOMBIJ(CACACGAHBCM LIJHEJPFKDC)
		{
		}

		public override void OnLocalizationUpdated(DFKKCPCBEKM LFPENGPPLFI)
		{
		}

		private void HIHKAGIONAM()
		{
		}

		private void JJPECEBDMMO(BMGABPAMJFI GBGDEOLMDIH)
		{
		}

		protected override void ELGPHPCMFDM()
		{
		}

		[IteratorStateMachine(typeof(PODIACAJDAL))]
		private IEnumerator LCLFPGOFLHE()
		{
			return null;
		}

		[IteratorStateMachine(typeof(ODAFKJPJCGJ))]
		private IEnumerator LAEHHADHKBN(bool OCOEEGKACEL, CACACGAHBCM LIJHEJPFKDC, bool EHMNLJMDDBM)
		{
			return null;
		}

		private void ALAJHHPKCPF()
		{
		}
	}
}
