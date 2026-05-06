using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Framework.ForRuntime.UIModule
{
	public sealed class UIManager : MonoBehaviour
	{
		private sealed class LNLBOGOHJGH
		{
			public UIManager _003C_003E4__this;

			public string InUIName;

			public string InFrom;

			public object InParam;

			public bool InNeedPlayOpenAnimOfCurUI;

			public bool InNeedPlayCloseAnimOfPrevUI;

			public bool InNeedPlaySound;

			internal void BDLOKKCDCPL(UIBase InUI)
			{
			}
		}

		private sealed class ICDMFJADOJP : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIManager _003C_003E4__this;

			public UIBase InUI;

			public bool InNeedPlayAnim;

			public bool InNeedPlaySound;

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
			public ICDMFJADOJP(int _003C_003E1__state)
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

		private sealed class AHCGINIANFL : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Camera InUICam;

			private AsyncOperationHandle<GameObject> _003Chandle_003E5__2;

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
			public AHCGINIANFL(int _003C_003E1__state)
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

		private sealed class IDHLLPFFLNH : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIManager _003C_003E4__this;

			public Camera InUICam;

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
			public IDHLLPFFLNH(int _003C_003E1__state)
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

		private sealed class OHCMHAHJJIC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Action<UIBase> InCallback;

			public string InUIName;

			public UIManager _003C_003E4__this;

			private AsyncOperationHandle<GameObject> _003Chandle_003E5__2;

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
			public OHCMHAHJJIC(int _003C_003E1__state)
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

		private sealed class MAHFPMLNOFD : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIManager _003C_003E4__this;

			public UIBase InUI;

			public object InParam;

			public bool InNeedPlayOpenAnim;

			public bool InNeedPlaySound;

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
			public MAHFPMLNOFD(int _003C_003E1__state)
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

		private sealed class ENFGLMLNAHL : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIManager _003C_003E4__this;

			public UIBase InUI;

			public bool InNeedPlayAnim;

			public bool InNeedPlaySound;

			private int _003CcloseIndex_003E5__2;

			private int _003Cindex_003E5__3;

			private int _003Ci_003E5__4;

			private UIBase _003Ctop_003E5__5;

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
			public ENFGLMLNAHL(int _003C_003E1__state)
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

		private sealed class IOHOLJHMNFO : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIManager _003C_003E4__this;

			public UIBase InUI;

			public object InParam;

			public bool InNeedPlayCloseAnimOfPrevUI;

			public bool InNeedPlayOpenAnim;

			public bool InNeedPlaySound;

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
			public IOHOLJHMNFO(int _003C_003E1__state)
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

		private sealed class KBDNBJHDPIG : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIManager _003C_003E4__this;

			public IEnumerator InEnumerator;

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
			public KBDNBJHDPIG(int _003C_003E1__state)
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

		private static UIManager FIPDGKENLNN;

		[SerializeField]
		private GameObject[] m_RootGameObjOfEachLayer;

		private HJDBFMNOHEA[] IIOBGMHALNG;

		[CompilerGenerated]
		private LKPOHIMOGKH _003CDBKCPJAGOMB_003Ek__BackingField;

		[CompilerGenerated]
		private DMMACPAGBJC _003CMJGEMDKFDKF_003Ek__BackingField;

		[CompilerGenerated]
		private OEJJNKEDNPE _003CILKGKLIJDEN_003Ek__BackingField;

		[CompilerGenerated]
		private MBDIDKHPMJP _003CKMIBBNFHKKH_003Ek__BackingField;

		private const int CEDKHEBLKEN = 16;

		private readonly Dictionary<string, UIBase> CONLLBPENFA;

		[SerializeField]
		private List<UIBase> m_Histories;

		[SerializeField]
		private List<UIBase> m_ActiveUI;

		[SerializeField]
		private UIBase m_CurrentUI;

		private readonly Queue<IEnumerator> EMGMNODFJNK;

		public static UIManager Instance => null;

		public static bool HasInstance => false;

		public LKPOHIMOGKH Bg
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

		public DMMACPAGBJC Main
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

		public OEJJNKEDNPE Utility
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

		public MBDIDKHPMJP Shield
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

		[IteratorStateMachine(typeof(AHCGINIANFL))]
		public static IEnumerator CreateInstance(Camera MJNJAKGKOEI)
		{
			return null;
		}

		public bool IsShieldShowing()
		{
			return false;
		}

		public void Close(string LCNEENJIIDA, bool KPGDBLFBAJD = true)
		{
		}

		public UIBase GetCurrentUI()
		{
			return null;
		}

		public int GetNumOfTimesShowed()
		{
			return 0;
		}

		[IteratorStateMachine(typeof(OHCMHAHJJIC))]
		private IEnumerator OIIHKAMMINH(string LCNEENJIIDA, Action<UIBase> OKDPHBGNEMD)
		{
			return null;
		}

		public void Close(UIBase ACIILKMJLHN, bool KPGDBLFBAJD = true, bool OFEOFIIKNCB = true)
		{
		}

		[IteratorStateMachine(typeof(IOHOLJHMNFO))]
		private IEnumerator NACIJAHMIFG(UIBase ACIILKMJLHN, object CJMPBLOHDDN, bool FEIHOENBGID, bool IHELJFENHDL, bool OFEOFIIKNCB)
		{
			return null;
		}

		public RectTransform GetLayerRootTrans(KGEADEMHKNM ADPEBJFNNKE)
		{
			return null;
		}

		public void SetBgActive(bool KPADPNPLLIE)
		{
		}

		public bool TryGetCachedUI(string LCNEENJIIDA, out UIBase BNCLHFJALIP)
		{
			BNCLHFJALIP = null;
			return false;
		}

		public void HideShield()
		{
		}

		public UIBase GetRootUI()
		{
			return null;
		}

		public int GetOrderInLayer(KGEADEMHKNM ADPEBJFNNKE)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(KBDNBJHDPIG))]
		private IEnumerator HHEOHPEOIBK(IEnumerator JMNGLFCPJHH)
		{
			return null;
		}

		public int GetCountOfActiveUI()
		{
			return 0;
		}

		[IteratorStateMachine(typeof(MAHFPMLNOFD))]
		private IEnumerator FFPCELADJGM(UIBase ACIILKMJLHN, object CJMPBLOHDDN, bool FEIHOENBGID, bool OFEOFIIKNCB)
		{
			return null;
		}

		[IteratorStateMachine(typeof(IDHLLPFFLNH))]
		private IEnumerator AEDCACJOFOK(Camera MJNJAKGKOEI)
		{
			return null;
		}

		public void SetOrderInLayer(KGEADEMHKNM ADPEBJFNNKE, int AKIHOKKINAC = 0)
		{
		}

		public void Open(string LCNEENJIIDA, string JGEDCFLDCEL, object CJMPBLOHDDN = null, bool KMFGCGLGNLK = true, bool IHELJFENHDL = true, bool OFEOFIIKNCB = true)
		{
		}

		[IteratorStateMachine(typeof(ENFGLMLNAHL))]
		private IEnumerator HNPLPFGEJLE(UIBase ACIILKMJLHN, bool KPGDBLFBAJD, bool OFEOFIIKNCB)
		{
			return null;
		}

		[IteratorStateMachine(typeof(ICDMFJADOJP))]
		private IEnumerator HJIBOEHOJAE(UIBase ACIILKMJLHN, bool KPGDBLFBAJD, bool OFEOFIIKNCB)
		{
			return null;
		}

		public void ShowShield()
		{
		}
	}
}
