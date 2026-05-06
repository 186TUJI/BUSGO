using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Parking.Runtime.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Parking.Runtime.Game
{
	public class LevelSceneController : MonoBehaviour
	{
		private sealed class FADLCAKKMOF : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelSceneController _003C_003E4__this;

			public int InLevel;

			public HBJGGDDIENG.NAAGDAMCMEP InEntrance;

			private int _003CabGroupValue_003E5__2;

			private AsyncOperationHandle<LevelData> _003ChandleLevel_003E5__3;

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
			public FADLCAKKMOF(int _003C_003E1__state)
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

		private sealed class JDGGKALIKPD : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LevelSceneController _003C_003E4__this;

			public UnityAction InCompleted;

			private float _003CstartTime_003E5__2;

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
			public JDGGKALIKPD(int _003C_003E1__state)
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
		private Transform m_TopMidTrans;

		[Header("UI")]
		[SerializeField]
		private Transform m_UIRoadAnchorTrans;

		[SerializeField]
		private Transform m_UIParkAnchorTrans;

		[SerializeField]
		private Transform m_UIRoadEdgeAnchorTrans;

		[Header("Manager")]
		[SerializeField]
		private RoleManager m_RoleMgr;

		[SerializeField]
		private ParkingManager m_ParkingMgr;

		[SerializeField]
		private VehicleManager m_VehicleMgr;

		[SerializeField]
		private HelicopterManager m_HelicopterMgr;

		[Header("Anim Data")]
		[SerializeField]
		private SceneAnimData m_AnimData;

		[Header("Adapt")]
		[SerializeField]
		private Transform m_TopAnchorTrans;

		[SerializeField]
		private Transform m_RoadMidAnchorTrans;

		[SerializeField]
		private Transform m_RoadBottomAnchorTrans;

		private Camera LHGCLBMKAEK;

		[CompilerGenerated]
		private UIGame _003CPLEHOHHICJA_003Ek__BackingField;

		private bool EBOBHFKMIFC;

		private bool DDLODOBKOPM;

		private bool MNKLLFKMKHA;

		private int JCOKDGPBAMP;

		private UnityAction<VehicleProxy> FGJAMKOKJIC;

		private Coroutine LLPIIPFEENN;

		private int KHBILGFPEMF;

		[CompilerGenerated]
		private EFCLMMAJJGP _003CHOOPAPCPIPA_003Ek__BackingField;

		private bool JJDBKPLGHDB;

		private Vector3 NCELOCONHCB;

		private Vector3 BGGDIILAFEG;

		private Vector3 HNGPHEOKHJM;

		private int KABPHDCGGFA;

		private int KACNEKLJHIP;

		private int MEDFELFNIBN;

		private int ALBMDPHLAKG;

		private int BPFABKKAKLB;

		public UIGame Game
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

		public bool HasGarage => false;

		public bool HasBlind => false;

		public bool HasConvey => false;

		public EFCLMMAJJGP Status
		{
			[CompilerGenerated]
			get
			{
				return default(EFCLMMAJJGP);
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public bool TryGetVehicleEntityById(int CDKLGHGMJKP, out VehicleEntity FEOLMHMKEFF)
		{
			FEOLMHMKEFF = null;
			return false;
		}

		public Vector3 GetParkPos()
		{
			return default(Vector3);
		}

		private void IGOGGAKNOAG(LevelData FPMEEOKOHNM)
		{
		}

		public void RequestUseProp(OKMKGHFNBBG EIHACMECPOF)
		{
		}

		private void EOHCLCAJAKN(LevelData FPMEEOKOHNM)
		{
		}

		public void SetCoveredStatus(bool INOAHIIPGGJ)
		{
		}

		public void ArrangePassenger()
		{
		}

		private void CBCKFHKFIAK()
		{
		}

		private void OGGLNGPLLBC()
		{
		}

		public List<Vector3> GetParkingExitPath(int JMBPLOGGMOL)
		{
			return null;
		}

		public void OnVehicleLeavedVipParking()
		{
		}

		public void CusStart(UIGame OMEBBJONDDA, GameObject NDMKAKCEOGL, GameObject NGHACPACGIF)
		{
		}

		private Vector2 LBEADLCJLHP(Transform AJJLCIHBEBO)
		{
			return default(Vector2);
		}

		private void AMFEIOPIFLD()
		{
		}

		public Transform GetParkingCenterTrans(int DCPEJLLPMAG)
		{
			return null;
		}

		public void TryShowGuide()
		{
		}

		public Vector3 GetRoadEdgePos()
		{
			return default(Vector3);
		}

		[IteratorStateMachine(typeof(JDGGKALIKPD))]
		public IEnumerator PlayStartAnim(UnityAction NMNBMKKJPOJ = null)
		{
			return null;
		}

		public RoleEntity RestoreBoarded(Transform PAGKBHIHCJO, int NJCPFAICHOL)
		{
			return null;
		}

		public void ReqShowLastParkingEff(int JMBPLOGGMOL)
		{
		}

		public void CheckCancelVipMode()
		{
		}

		private void HAKDCDCNCIP(VehicleEntity AJJLCIHBEBO)
		{
		}

		[IteratorStateMachine(typeof(FADLCAKKMOF))]
		public IEnumerator Initialize(HBJGGDDIENG.NAAGDAMCMEP HJNBKDKOGCI, int LOFKFINEBPO)
		{
			return null;
		}

		private void FPFCLDMHNNB()
		{
		}

		public Camera GetSceneCam()
		{
			return null;
		}

		private void FPFDNPNMHII(int LKOELKEEBFE)
		{
		}

		public void Pause()
		{
		}

		public int TryGetParkingPath(VehicleEntity AJJLCIHBEBO, out List<Vector3> BIABCJKPLFI)
		{
			BIABCJKPLFI = null;
			return 0;
		}

		private void JFKCBEIDFGP(HBJGGDDIENG.NAAGDAMCMEP HJNBKDKOGCI, PPFBDCGHKFC MDGHPAIBENA, int GBMLHFFGEMI, LevelData FPMEEOKOHNM, int LAKKDMCFOCO)
		{
		}

		private void KPBPCMKIPIJ()
		{
		}

		public void UnlockParking(int DCPEJLLPMAG)
		{
		}

		private Vector2 NOGOINOMEOO(Transform AKBMFAEOEAF)
		{
			return default(Vector2);
		}

		private void FKEJABFDGEK(VehicleProxy AHEFBBNCBFH)
		{
		}

		public void GameCompleted(bool POIMCOOLJFK)
		{
		}

		private void MHDCMFNGCAC(PPFBDCGHKFC MDGHPAIBENA, int GBMLHFFGEMI, LevelData FPMEEOKOHNM)
		{
		}

		private void HMLHOAHAFDA(HBJGGDDIENG.NAAGDAMCMEP HJNBKDKOGCI, LevelData FPMEEOKOHNM, int LAKKDMCFOCO)
		{
		}

		private void GMPIOFJIAGP()
		{
		}

		protected void Update()
		{
		}

		public void ShowSeatEmoji()
		{
		}

		public void Restart()
		{
		}

		private void PGOHCPHDNCI(LevelData FPMEEOKOHNM)
		{
		}

		public void Resume()
		{
		}

		public bool RequestBoarding(RoleEntity HEFHONGAEMB)
		{
			return false;
		}

		private string AOOBBFOMJCO(int LOFKFINEBPO, int ELGIBLALCKO)
		{
			return null;
		}

		public Vector3 GetRoadPos()
		{
			return default(Vector3);
		}

		private void KHGNGLMKNBM(VehicleProxy AHEFBBNCBFH)
		{
		}

		public void GameOver()
		{
		}
	}
}
