using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Parking.Runtime.Game
{
	public class RoleManager : MonoBehaviour
	{
		private sealed class BGMKKHFLDEK : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public int InTarget;

			public int InOrigin;

			public float InChangeTime;

			public RoleManager _003C_003E4__this;

			private float _003Cdelta_003E5__2;

			private float _003Ctime_003E5__3;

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
			public BGMKKHFLDEK(int _003C_003E1__state)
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

		private sealed class GJPLGFOAJJB : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RoleManager _003C_003E4__this;

			private int _003Ccount_003E5__2;

			private WaitForSeconds _003Cwait_003E5__3;

			private int _003Ci_003E5__4;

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
			public GJPLGFOAJJB(int _003C_003E1__state)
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

		private sealed class BCJEIJIGNKH : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RoleManager _003C_003E4__this;

			public UnityAction InCompletedAction;

			private WaitForSeconds _003Cwait_003E5__2;

			private int _003Ccount_003E5__3;

			private List<int> _003Clist_003E5__4;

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
			public BCJEIJIGNKH(int _003C_003E1__state)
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
		private TextMeshPro m_CountText;

		[SerializeField]
		private Transform m_BornTrans;

		[SerializeField]
		private Transform[] m_QueueTransArr;

		[SerializeField]
		private Transform m_BoardingTrans;

		[SerializeField]
		private Transform m_BoardingTrans2;

		[SerializeField]
		private Transform m_RootTrans;

		[Header("Logic Time")]
		[SerializeField]
		private float m_PollingInterval;

		[CompilerGenerated]
		private Camera _003COBGEKKLJHJP_003Ek__BackingField;

		private float OJEIEIPFMIL;

		private Vector3 MPICKEBCNLN;

		private Vector3 HJGKJPLENDC;

		private List<Vector3> KNBOHOMEMDE;

		[CompilerGenerated]
		private Vector3 _003CNEOCJKKIIPC_003Ek__BackingField;

		[CompilerGenerated]
		private Vector3 _003CNNDNBIDHACH_003Ek__BackingField;

		private int APLNPDODPAG;

		private int KOMFLLABOHO;

		private global::EAANFKPMNNP<RoleEntity> FBKCLOAJBEH;

		private RoleEntity ICJOKMPIKJE;

		private SceneAnimData PLHJMPDOMME;

		private LevelSceneController OJNGFEAFPEJ;

		private Coroutine FPNMBJMDGIL;

		private int AMNFJKNKBBL;

		private Coroutine CJHKKLHJCOF;

		private int HAIDGGBOLGN;

		private const float ADEOBKAKLJA = 21f;

		private static readonly StringBuilder PBDDNLLFOGJ;

		public Camera SceneCam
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

		public Vector3 BoardingPos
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

		public Vector3 BoardingPos2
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

		public void CusStart(LevelSceneController AOIDNBKHMBE, SceneAnimData BOAECMPDGPN, GameObject EGNHLKCNCLM)
		{
		}

		public void RequestBoardingVip(VehicleEntity AJJLCIHBEBO)
		{
		}

		[CompilerGenerated]
		private void DDDENDENEPE()
		{
		}

		private RoleEntity JKNGGMFIPMO(int NJCPFAICHOL)
		{
			return null;
		}

		public RoleEntity RestoreBoarded(Transform PAGKBHIHCJO, int NJCPFAICHOL)
		{
			return null;
		}

		[IteratorStateMachine(typeof(BCJEIJIGNKH))]
		public IEnumerator RefreshColor(UnityAction MCPLEILKAHH)
		{
			return null;
		}

		private void PLDKMLBDFLK(int JPIGFHMMGIO, int LMILFLBCNGK, float JOBGAJKCCMJ)
		{
		}

		private void LHJEFMCJKLF()
		{
		}

		private void KLAPLKPJPJI()
		{
		}

		public void Polling()
		{
		}

		private RoleEntity JDBJEALKDAF(int NJCPFAICHOL)
		{
			return null;
		}

		private void CLGOBJIFCFO()
		{
		}

		public void GameOver()
		{
		}

		public void Initialize(int EONHKOFJMFL, int IFEBFIDFNGA)
		{
		}

		[CompilerGenerated]
		private void LMFKJHIDNKI()
		{
		}

		[IteratorStateMachine(typeof(GJPLGFOAJJB))]
		public IEnumerator PlayStartAnim()
		{
			return null;
		}

		public void ShowQueueEmoji(UnityAction MCPLEILKAHH)
		{
		}

		[IteratorStateMachine(typeof(BGMKKHFLDEK))]
		private IEnumerator CLCCFOJECIK(int JPIGFHMMGIO, int LMILFLBCNGK, float JOBGAJKCCMJ)
		{
			return null;
		}

		public void SomeoneBoardCar()
		{
		}
	}
}
