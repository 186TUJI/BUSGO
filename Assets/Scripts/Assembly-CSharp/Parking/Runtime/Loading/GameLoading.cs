using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Parking.Runtime.UI;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace Parking.Runtime.Loading
{
	public class GameLoading : MonoBehaviour
	{
		private sealed class IJKLBNBFHFK : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameLoading _003C_003E4__this;

			private Camera _003CuiCam_003E5__2;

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
			public IJKLBNBFHFK(int _003C_003E1__state)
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

		private sealed class POCDHHNOPOB : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public bool InStarter;

			private UIGame _003CuiGame_003E5__2;

			private UILogin _003CuiLogin_003E5__3;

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
			public POCDHHNOPOB(int _003C_003E1__state)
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

		private sealed class NFGJJMKBIDJ : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameLoading _003C_003E4__this;

			private AsyncOperationHandle<GameObject> _003CloadAsync_003E5__2;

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
			public NFGJJMKBIDJ(int _003C_003E1__state)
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

		[Header("Bg")]
		[SerializeField]
		private RectTransform m_BgRectTrans;

		[Header("Loading")]
		[SerializeField]
		private CanvasGroup m_LoadingCanvasGr;

		[SerializeField]
		private Slider m_ProgressSlider;

		[SerializeField]
		private float m_LoadingFadeTime;

		[Header("Privacy Policy")]
		[SerializeField]
		private CanvasGroup m_PrivacyPolicyCanvasGr;

		[SerializeField]
		private ButtonCustomized m_PlayBtn;

		[SerializeField]
		private ButtonCustomized privacyBtn;

		[SerializeField]
		private float m_PrivacyPolicyFadeTime;

		[SerializeField]
		private RectTransform buttonRect;

		[CompilerGenerated]
		private static Action IPNMDMLJJIB;

		[CompilerGenerated]
		private static bool _003CNBLNJCDJMFC_003Ek__BackingField;

		[CompilerGenerated]
		private static bool _003CBICHOBPCNHD_003Ek__BackingField;

		[CompilerGenerated]
		private static bool _003CAEIHCAPLHGH_003Ek__BackingField;

		[CompilerGenerated]
		private static bool _003CIBNLBEFCMAC_003Ek__BackingField;

		private const float CDMNLFPBPNM = 4f;

		public static bool FirstLogIn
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

		public static bool AfterPolicy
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

		public static bool GameLoadingModulesFinish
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

		public static bool GameLogicInitComplete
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

		public static event Action OnPolicyUIDisplay
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[IteratorStateMachine(typeof(NFGJJMKBIDJ))]
		private IEnumerator Start()
		{
			return null;
		}

		[CompilerGenerated]
		private void ANEJLIODFJN()
		{
		}

		private void BANELAGBMJJ()
		{
		}

		private void EAPODCKEBHA()
		{
		}

		[CompilerGenerated]
		private void PFAOCGIADOH()
		{
		}

		private void Awake()
		{
		}

		private void PCAFNPEHJBD()
		{
		}

		[IteratorStateMachine(typeof(IJKLBNBFHFK))]
		private IEnumerator KLDAPGHGKNC()
		{
			return null;
		}

		private void BINLLBIBGIM()
		{
		}

		[IteratorStateMachine(typeof(POCDHHNOPOB))]
		private IEnumerator GHPHPGIDJAF(bool GILNDOMGOJF)
		{
			return null;
		}
	}
}
