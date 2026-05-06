using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.ForRuntime.UIModule;
using Parking.Runtime.Game;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UIGame : UIBase, MIOPLCBLJJK, AOJENPHLLMK, POGJLCOGHDH
	{
		private sealed class MNHKNMDFFLP
		{
			public UIGame _003C_003E4__this;

			public UnityAction next;

			internal void HANOONOOEBP()
			{
			}
		}

		private sealed class EJNGGLBONHJ
		{
			public UIGame _003C_003E4__this;

			public UnityAction next;

			internal void PJAHMOOGHOD()
			{
			}
		}

		private sealed class KPCNLGAPNJM : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIGame _003C_003E4__this;

			public UnityAction next;

			private MNHKNMDFFLP _003C_003E8__1;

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
			public KPCNLGAPNJM(int _003C_003E1__state)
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

		private sealed class PNFBOLDMAKF : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIGame _003C_003E4__this;

			private AsyncOperationHandle<GameObject> _003Cctrl_003E5__2;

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
			public PNFBOLDMAKF(int _003C_003E1__state)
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

		private sealed class HEIEDMBHDHD : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIGame _003C_003E4__this;

			public UnityAction next;

			private EJNGGLBONHJ _003C_003E8__1;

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
			public HEIEDMBHDHD(int _003C_003E1__state)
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

		private sealed class CKDFHLCLJKO : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIGame _003C_003E4__this;

			public int tipType;

			public Action endAction;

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
			public CKDFHLCLJKO(int _003C_003E1__state)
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

		private sealed class AAAECAIBOPK : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIGame _003C_003E4__this;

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
			public AAAECAIBOPK(int _003C_003E1__state)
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

		[Header("3D Effect")]
		[SerializeField]
		private GameObject m_RoleEffGameObj;

		[SerializeField]
		private GameObject m_VehicleEffGameObj;

		[Header("Top")]
		[SerializeField]
		private TextMeshProUGUI levelTxt;

		[SerializeField]
		private ButtonCustomized replayBtn;

		[SerializeField]
		private ButtonCustomized settingBtn;

		[SerializeField]
		private ButtonCustomized m_AdBtn;

		[SerializeField]
		private CoinLab coinLab;

		[Header("Bottom")]
		[SerializeField]
		private CanvasGroup m_BottomCanvasGr;

		[SerializeField]
		private PropBtn changeCarBtn;

		[SerializeField]
		private PropBtn sortPassengerBtn;

		[SerializeField]
		private PropBtn vipBtn;

		[Header("Tip")]
		[SerializeField]
		private GameObject tip;

		[SerializeField]
		private GameObject[] tipTxt;

		[SerializeField]
		private TextMeshProUGUI simpleTipTxt;

		[SerializeField]
		private GameObject trafficLight;

		[SerializeField]
		private Animation[] tipAni;

		[SerializeField]
		private Transform m_TrafficLightTrans;

		private Animation PJHJDLIENHF;

		private const string HDOGNBCMPCD = "TrafficLight";

		private int HHCDPGPALJF;

		[SerializeField]
		private Transform m_DiffRisingTrans;

		private Animation OKGCLMHBLHO;

		private const string MIEFDFPIPOF = "DifficultyRising";

		private int NNLDOOFBNEC;

		[Header("Guide")]
		[SerializeField]
		private GameObject guide;

		[SerializeField]
		private Transform guideFinger;

		[Header("HardTip")]
		[SerializeField]
		private GameObject hardTip;

		[SerializeField]
		private GameObject superHardTip;

		[SerializeField]
		private GameObject hardLargeIcon;

		[SerializeField]
		private GameObject superHardLargeIcon;

		[SerializeField]
		private GameObject hardIconRoot;

		[SerializeField]
		private GameObject hardIcon;

		[SerializeField]
		private GameObject superHardIcon;

		[SerializeField]
		private FlyObjectBeizer flyIcon;

		[SerializeField]
		private FlyObjectBeizer superHardFlyIcon;

		[SerializeField]
		private Transform harLargeIconOrigin;

		[SerializeField]
		private Animation iconHitAni;

		[Header("UnlockProp")]
		[SerializeField]
		private GameObject flyPropGo;

		[SerializeField]
		private ButtonCustomized unlockPropContinue;

		[SerializeField]
		private List<Transform> flyCarCtrPoint;

		[SerializeField]
		private List<Transform> flyPersonCtrPoint;

		[SerializeField]
		private List<Transform> flyVipCtrPoint;

		[SerializeField]
		private Animation unlockPropAni;

		[SerializeField]
		private GameObject[] propImg;

		[SerializeField]
		private FlyObjectBeizer flyProp;

		[SerializeField]
		private TextMeshProUGUI propTitle;

		[SerializeField]
		private TextMeshProUGUI propTip;

		[Header("PropGuide")]
		[SerializeField]
		private GameObject propGuide;

		[SerializeField]
		private Transform propGuideArrow;

		private PropBtn ABMKNDNAKJH;

		private UnityAction KNEJDIIFHMN;

		private bool MEOPPONFCEA;

		[Header("Anim Time")]
		[SerializeField]
		private float m_TipsShowTime;

		[Header("World Anchor")]
		[SerializeField]
		private RectTransform m_WorldTopAnchor;

		[SerializeField]
		private RectTransform m_WorldBottomAnchor;

		private AHLGCMDAJNA CANBIGIDFCN;

		private LevelSceneController OKIPOBIFMNL;

		private AsyncOperationHandle<SceneInstance> JGKFKDNDFLD;

		private string EFBMCHCNBJC;

		[CompilerGenerated]
		private bool _003CODAKOEOEBOP_003Ek__BackingField;

		private bool JCFJGINNDGA;

		private WaitForSeconds APCBCNFOKDM;

		private Coroutine PAJJBMHFDGE;

		[CompilerGenerated]
		private Vector3 _003CCHKNNFEFJKC_003Ek__BackingField;

		[CompilerGenerated]
		private Vector3 _003CEKKJAFJEBJG_003Ek__BackingField;

		private int JCOKDGPBAMP;

		private int LDAOIHDHFHE;

		private int LOAHFAACNHI;

		private HBJGGDDIENG.NAAGDAMCMEP CJHAIENALLB;

		private StringBuilder HDKJNKOINBH;

		private PropUseChannel JEJBPHNIFCA;

		private bool FMIFDIHPNKM;

		private int NDJEFEEANHL;

		private WaitForSeconds MILELDFGJJL;

		public bool IsPropGuideShow => false;

		public bool IsLoadingCompleted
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

		public Vector3 WorldTopScreenPos
		{
			[CompilerGenerated]
			get
			{
				return default(Vector3);
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public Vector3 WorldBottomScreenPos
		{
			[CompilerGenerated]
			get
			{
				return default(Vector3);
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		protected override void DEKOADBCKLK()
		{
		}

		public void OnGameLoseSortPassenger()
		{
		}

		private void CABNGOOEJBO(UnityAction GHLPLKPENFF, UnityAction FEPAKJIJHEP)
		{
		}

		private void MAEMJGEHMAG(UnityAction BGEHOBDDCHF, UnityAction FDDKKCNJIOO)
		{
		}

		public void SetBottomActive(bool KPADPNPLLIE)
		{
		}

		private void NAKCMGFNGJE(int JDOMDABLACI, Vector2 LDNFALHHLIE)
		{
		}

		[IteratorStateMachine(typeof(KPCNLGAPNJM))]
		private IEnumerator KDHOMFPEOMA(UnityAction BGEHOBDDCHF)
		{
			return null;
		}

		private void HLBMCLNNFJC(UnityAction GHLPLKPENFF, UnityAction FEPAKJIJHEP)
		{
		}

		private void FNBLMGBOCKF(OKMKGHFNBBG DICHPIOMBGM)
		{
		}

		public void PlayStartAnim(UnityAction FINIJHLEJPE, UnityAction HMGPINKNKBL)
		{
		}

		[CompilerGenerated]
		private void FLKINICLAIC()
		{
		}

		private void PCMOHELIEJM()
		{
		}

		public EFCLMMAJJGP GetGameStatus()
		{
			return default(EFCLMMAJJGP);
		}

		private void KHDBNKMBNEH()
		{
		}

		private bool HPGFEAKAFBA()
		{
			return false;
		}

		public void ShowTip(AACCHFFHHJI PGKILIKGGID, bool ONIKJBCCMMG)
		{
		}

		private void DMBDCDPALLI()
		{
		}

		private void JPOAFLGALCC(bool EIGKKCNMOLM, OKMKGHFNBBG EIHACMECPOF, PropUseChannel BDHKLPKKBBJ)
		{
		}

		[CompilerGenerated]
		private void BGFIMMIBBHJ()
		{
		}

		public void GameEnd()
		{
		}

		public JIBJGPNBBBI GetSortPassenger()
		{
			return null;
		}

		[IteratorStateMachine(typeof(PNFBOLDMAKF))]
		private IEnumerator MGFFECDPGNC()
		{
			return null;
		}

		protected override void FJCCBGNDPOP()
		{
		}

		private void IMJPIKIECJN(OKMKGHFNBBG DICHPIOMBGM)
		{
		}

		protected override void ELGPHPCMFDM()
		{
		}

		private void EFPBFIAPIND(bool EIGKKCNMOLM, OKMKGHFNBBG EIHACMECPOF, PropUseChannel BDHKLPKKBBJ)
		{
		}

		private bool FNHGKCODLCF()
		{
			return false;
		}

		public void RealUsePropVip()
		{
		}

		protected override void BPCBIMEAEKF(UIBase ILOEHJNPCNH)
		{
		}

		private void OGMMJELGIKP()
		{
		}

		private void AEDCACJOFOK(object CJMPBLOHDDN)
		{
		}

		public CoinLab GetCoinLab()
		{
			return null;
		}

		private void HJCGLMFIPCC()
		{
		}

		public string GetLogMsg()
		{
			return null;
		}

		[CompilerGenerated]
		private bool EMGGFBHLJGA()
		{
			return false;
		}

		[Conditional("ENABLE_UI_GAME_LOG")]
		public void ClearLogSb()
		{
		}

		private void HNODBPKPACE(UnityAction FINIJHLEJPE, UnityAction HMGPINKNKBL)
		{
		}

		[IteratorStateMachine(typeof(HEIEDMBHDHD))]
		private IEnumerator DBMFOBGIKOB(UnityAction BGEHOBDDCHF)
		{
			return null;
		}

		private void CHMBJCHHEOE(UnityAction GHLPLKPENFF, UnityAction FEPAKJIJHEP)
		{
		}

		protected override void MPMNLADKHJN(UIBase FDBNNENKIAM)
		{
		}

		[IteratorStateMachine(typeof(CKDFHLCLJKO))]
		private IEnumerator CIDIBCALFMA(int PGKILIKGGID, Action PGEBFICKHCA)
		{
			return null;
		}

		[CompilerGenerated]
		private void PAAMJLCGBGF()
		{
		}

		private void GOPELCMDBNH()
		{
		}

		private void BNIINCBDJDK()
		{
		}

		private void OCKKGKCDHFF()
		{
		}

		public void OnGameLoseAddPark()
		{
		}

		public bool HasPropBtn()
		{
			return false;
		}

		public void ShowHardTipAni(UnityAction BGEHOBDDCHF, UnityAction FDDKKCNJIOO)
		{
		}

		private void NOPGLAIJMFP(UnityAction FINIJHLEJPE, UnityAction HMGPINKNKBL)
		{
		}

		public void ShowTip(AACCHFFHHJI PGKILIKGGID, Action PGEBFICKHCA = null)
		{
		}

		protected override void PDLAFIEBJPI(object CJMPBLOHDDN)
		{
		}

		private void KAJNPOCIGNG(bool ACCEEJJOBPP)
		{
		}

		[CompilerGenerated]
		private void APPGKBGIDFK()
		{
		}

		private void LOPNGIHAHMO()
		{
		}

		[IteratorStateMachine(typeof(AAAECAIBOPK))]
		protected override IEnumerator AGCCAKAANNE()
		{
			return null;
		}

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		[Conditional("ENABLE_UI_GAME_LOG")]
		public void AppendLogSb(string PGGPEIAKNEG)
		{
		}

		private bool EFAAGMJLFJP()
		{
			return false;
		}

		[CompilerGenerated]
		private void OPCIDEJCADK()
		{
		}

		private void AEBOFIKKNEI()
		{
		}

		public JIBJGPNBBBI GetHelicopter()
		{
			return null;
		}

		public JIBJGPNBBBI GetSortCar()
		{
			return null;
		}

		public override void OnLocalizationUpdated(DFKKCPCBEKM LFPENGPPLFI)
		{
		}
	}
}
