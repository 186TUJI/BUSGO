using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace Parking.Runtime.Game
{
	public class RoleEntity : MoveEntity
	{
		private enum MLLJADFLPOH
		{
			Born = 0,
			Run = 1,
			Idle = 2,
			Sit = 3
		}

		private sealed class DFPMNILJGBM : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RoleEntity _003C_003E4__this;

			public int InTrigger;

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
			public DFPMNILJGBM(int _003C_003E1__state)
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

		private MLLJADFLPOH CJFGCMFECIE;

		private static readonly int PJHLPALOJEO;

		private static readonly int LPOLBJPOPMA;

		private static readonly int[] NEKEKDOFDOE;

		private static readonly int KPJLHMLDHMK;

		private static readonly int GIBCHLEEJGK;

		private static readonly int[] CAAFCOPLJJE;

		[SerializeField]
		private Animator m_Anim;

		[SerializeField]
		private GameObject m_ShadowGameObj;

		[SerializeField]
		private Transform m_EmojiTrans;

		[SerializeField]
		private Transform m_RoleEffTrans;

		private SkinnedMeshRenderer NNDENLIHKNC;

		private RoleManager EGIKCNBENPP;

		private SceneAnimData PLHJMPDOMME;

		private Camera LHGCLBMKAEK;

		private FAKNMEKIOLA ADPBHEKDABK;

		private Transform LDHHNBLLEOE;

		private UnityAction KFILCOCGEMC;

		private UnityAction OKMGAIDLLJA;

		private float OMPMFEEJINN;

		private float KPDPKJMGMPH;

		private EmojiEntity NGCDADBAHHG;

		private GameEffectPoolItem AAIEFMPAFAA;

		[CompilerGenerated]
		private int _003CKBNCKDEMJAN_003Ek__BackingField;

		private bool MMBCLLMIMCK;

		private int EJAOFFGNMPI;

		private Coroutine GFLICFBAPAF;

		public Vector3 BoardingPos => default(Vector3);

		public Vector3 BoardingPos2 => default(Vector3);

		public int ColorIndex
		{
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public void StartMove(Transform PAGKBHIHCJO, UnityAction CANKOKMGGEA = null, UnityAction MCPLEILKAHH = null)
		{
		}

		protected override void LIHGNEGOOCJ(float OBNCOIHFOKM)
		{
		}

		private void EFNINLFAJBA()
		{
		}

		private void MDJICDFLMGP(int GBKINNBNBAD)
		{
		}

		public void PlayBornAnim()
		{
		}

		protected override void CFLBIDLANMA(int CHBKGAADGBO, int MCOANMJICAE)
		{
		}

		protected override void Update()
		{
		}

		public void RestoreBoarded(Transform PAGKBHIHCJO)
		{
		}

		public void Initialize(RoleManager MCDLCLDPHGI, int FBELNCODOOC, SceneAnimData BOAECMPDGPN)
		{
		}

		public void StartMoveOnQueue()
		{
		}

		public void ShowSeatEmoji(UnityAction MCPLEILKAHH)
		{
		}

		private void LDEBKPLIIDL()
		{
		}

		public void PlayRefreshColorAnim(int FBELNCODOOC)
		{
		}

		private void FFHHJOBGOLH(MLLJADFLPOH HGMHFJFFEJF)
		{
		}

		protected override void KBHHOGGBECO()
		{
		}

		[IteratorStateMachine(typeof(DFPMNILJGBM))]
		private IEnumerator COPODKJJKLH(int GBKINNBNBAD)
		{
			return null;
		}

		protected override void OKBDMEOCOLC()
		{
		}

		public void SetColor(int FBELNCODOOC)
		{
		}

		protected override void EHDKPDIICEA(float HIDJPEINKJB)
		{
		}

		public void ShowQueueEmoji(UnityAction MCPLEILKAHH)
		{
		}

		protected override void EJABDIBPNDF()
		{
		}
	}
}
