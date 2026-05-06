using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.ForRuntime.UIModule
{
	[RequireComponent(typeof(GraphicRaycaster))]
	[RequireComponent(typeof(CanvasGroup))]
	[RequireComponent(typeof(Canvas))]
	public abstract class UIBase : MonoBehaviour, DGNHNBODFOO, IOEJGIPGOKJ
	{
		[Serializable]
		private class TextMapping
		{
			public TextMeshProUGUI text;

			public PDABAPHNPLK localizationId;
		}

		private sealed class NJKFLCJGOII : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

			public bool InNeedHideSelf;

			public bool InNeedPlayCloseAnim;

			public UIBase InCoveredUIBase;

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
			public NJKFLCJGOII(int _003C_003E1__state)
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

		private sealed class ILBJGPMPHCE : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

			public bool InNeedShowSelf;

			public bool InNeedPlayOpenAnim;

			public UIBase InRemovedUIBase;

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
			public ILBJGPMPHCE(int _003C_003E1__state)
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

		private sealed class NDEGIEBENMK : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

			public bool InNeePlayAnim;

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
			public NDEGIEBENMK(int _003C_003E1__state)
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

		private sealed class JFJHNKCDBEC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

			public object InParam;

			public bool InNeedPlayAnim;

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
			public JFJHNKCDBEC(int _003C_003E1__state)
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

		private sealed class LFGAMMOILDH : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public bool InNeePlayAnim;

			public UIBase _003C_003E4__this;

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
			public LFGAMMOILDH(int _003C_003E1__state)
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

		private sealed class BKCNKKIPPKA : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public bool InNeedPlayAnim;

			public UIBase _003C_003E4__this;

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
			public BKCNKKIPPKA(int _003C_003E1__state)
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

		private sealed class PMPLLLLEPEM : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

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
			public PMPLLLLEPEM(int _003C_003E1__state)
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

		private sealed class LJCONNKIFLC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

			public bool InNeedPlayAnim;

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
			public LJCONNKIFLC(int _003C_003E1__state)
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

		private sealed class MMACACCFADI : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

			public bool InNeedPlayAnim;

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
			public MMACACCFADI(int _003C_003E1__state)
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

		private sealed class LBFPPNOGMNG : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBase _003C_003E4__this;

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
			public LBFPPNOGMNG(int _003C_003E1__state)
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

		private sealed class HIMDAEJGDKJ : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public HIMDAEJGDKJ(int _003C_003E1__state)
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
		private RectTransform m_RectTrans;

		[SerializeField]
		private CanvasGroup m_CanvasGr;

		[SerializeField]
		private Image m_MaskImg;

		[SerializeField]
		private ButtonCustomized m_MaskBtn;

		private Color HIGAEDHMBOD;

		[SerializeField]
		private RectTransform m_PanelRectTrans;

		[SerializeField]
		private KGEADEMHKNM m_Layer;

		[SerializeField]
		private bool m_CanBack;

		[SerializeField]
		private bool m_NeedHideObscuredUI;

		[SerializeField]
		private bool m_NeedHideMainWhenCoveringOther;

		[SerializeField]
		private bool m_NeedPlayAnimOfObscuredUI;

		[SerializeField]
		private bool[] m_MainItemSwitch;

		[SerializeField]
		private float m_MaskAlpha;

		[SerializeField]
		private bool m_NeedAdaptNotch;

		[SerializeField]
		private bool m_NeedAdaptBanner;

		[SerializeField]
		private bool m_NeedCache;

		[SerializeField]
		private bool m_NeedWaitPrevAnimCompleted;

		[SerializeField]
		private float m_AnimIntervalTime;

		[CompilerGenerated]
		private UIManager _003CDAAPEOMGJJI_003Ek__BackingField;

		[CompilerGenerated]
		private string _003CEMMJPAIMCMD_003Ek__BackingField;

		[CompilerGenerated]
		private GameObject _003CNAMILCJOPGB_003Ek__BackingField;

		private bool CPGKDFKBLDN;

		[SerializeField]
		private LPPEHKGGGCM m_UIStatus;

		private bool IMCBJBKGPHC;

		[CompilerGenerated]
		private Animation _003CBCEGGKJNPFK_003Ek__BackingField;

		[CompilerGenerated]
		private string _003COFGDKJNHKEE_003Ek__BackingField;

		private WaitForSeconds NNJHPGDBILL;

		[CompilerGenerated]
		private string _003CJHCDOFBEIKK_003Ek__BackingField;

		private WaitForSeconds OOKDNIPJMFJ;

		[NonSerialized]
		public string OpenFrom;

		[CompilerGenerated]
		private BHAGNIIKLCO _003CIOEDGABHKBN_003Ek__BackingField;

		[SerializeField]
		[Header("Localization")]
		private List<TextMapping> textMappings;

		[CompilerGenerated]
		private string _003CEKGGHILBHNO_003Ek__BackingField;

		public RectTransform RectTrans => null;

		public CanvasGroup CanvasGr => null;

		public Image MaskImg => null;

		public ButtonCustomized MaskBtn => null;

		public RectTransform PanelRectTrans => null;

		public KGEADEMHKNM Layer => default(KGEADEMHKNM);

		public bool CanBack => false;

		public bool NeedHideObscuredUI => false;

		public bool NeedHideMainWhenCoveringOther => false;

		public bool NeedPlayAnimOfObscuredUI => false;

		public bool NeedCache => false;

		public bool NeedWaitPrevAnimCompleted => false;

		public float AnimIntervalTime => 0f;

		protected UIManager OLEGAHPBMKH
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public GameObject GameObj
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public LPPEHKGGGCM Status => default(LPPEHKGGGCM);

		protected virtual Animation LDFOFJNDOEM
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		protected virtual string POAAJHEILDI
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		protected virtual string FOGBCCAOOCI
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public BHAGNIIKLCO Language
		{
			[CompilerGenerated]
			get
			{
				return default(BHAGNIIKLCO);
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public string Skin
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		protected virtual void JNNKFABHBLN()
		{
		}

		protected virtual void BPCBIMEAEKF(UIBase ILOEHJNPCNH)
		{
		}

		protected virtual void MKOLAEKGMBM(UIBase ILOEHJNPCNH)
		{
		}

		[IteratorStateMachine(typeof(LJCONNKIFLC))]
		protected virtual IEnumerator HLDPCAINNOH(bool KPGDBLFBAJD)
		{
			return null;
		}

		[IteratorStateMachine(typeof(LBFPPNOGMNG))]
		protected virtual IEnumerator AGCCAKAANNE()
		{
			return null;
		}

		[IteratorStateMachine(typeof(LFGAMMOILDH))]
		private IEnumerator IBNDIMDJCGI(bool DNKIBIHAIBA)
		{
			return null;
		}

		protected virtual void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		protected virtual void EKCJGCMMDMM()
		{
		}

		protected virtual void HMMBHLHCLBP()
		{
		}

		[IteratorStateMachine(typeof(BKCNKKIPPKA))]
		private IEnumerator KOGGMBDPKAK(bool KPGDBLFBAJD)
		{
			return null;
		}

		protected void LDLHEGILNAA()
		{
		}

		[IteratorStateMachine(typeof(NDEGIEBENMK))]
		public IEnumerator CallDisableByMgrAsync(bool DNKIBIHAIBA, bool OFEOFIIKNCB)
		{
			return null;
		}

		[IteratorStateMachine(typeof(NJKFLCJGOII))]
		public IEnumerator CallCoveredByOtherUIByMgr(UIBase ILOEHJNPCNH, bool PGECBDFHCBD = false, bool NNPNNLEGMGH = false)
		{
			return null;
		}

		protected virtual void CIHHHPIIBKK()
		{
		}

		public virtual void OnEscapeKeyCodeUp()
		{
		}

		protected virtual void DEKOADBCKLK()
		{
		}

		public void CallInitializeByMgr(UIManager HHMGOOMDEBF, string LCNEENJIIDA)
		{
		}

		protected virtual void FJCCBGNDPOP()
		{
		}

		protected void BEJDFJEPLJI()
		{
		}

		[IteratorStateMachine(typeof(HIMDAEJGDKJ))]
		protected virtual IEnumerator LAJFMKCDEHM(object CJMPBLOHDDN)
		{
			return null;
		}

		[IteratorStateMachine(typeof(JFJHNKCDBEC))]
		public IEnumerator CallEnableByMgrAsync(object CJMPBLOHDDN, bool KPGDBLFBAJD, bool OFEOFIIKNCB)
		{
			return null;
		}

		protected virtual void PDLAFIEBJPI(object CJMPBLOHDDN)
		{
		}

		protected virtual void ELGPHPCMFDM()
		{
		}

		[IteratorStateMachine(typeof(ILBJGPMPHCE))]
		public IEnumerator CallCoveredUIWasRemovedByMgr(UIBase FDBNNENKIAM, bool ECMPIGDKJFH = false, bool FEIHOENBGID = false)
		{
			return null;
		}

		public void CallRefreshByMgr(object CJMPBLOHDDN)
		{
		}

		private void OnDestroy()
		{
		}

		public void Refresh(object CJMPBLOHDDN = null)
		{
		}

		[IteratorStateMachine(typeof(PMPLLLLEPEM))]
		protected virtual IEnumerator PCEDOOKFIKJ()
		{
			return null;
		}

		[IteratorStateMachine(typeof(MMACACCFADI))]
		protected virtual IEnumerator JAIPMPEMJIF(bool KPGDBLFBAJD)
		{
			return null;
		}

		protected virtual void MPMNLADKHJN(UIBase FDBNNENKIAM)
		{
		}

		public virtual void OnLocalizationUpdated(DFKKCPCBEKM LFPENGPPLFI)
		{
		}

		public virtual void OnSkinUpdated(NAALFHPEFND OLJFCIGKLLF)
		{
		}
	}
}
