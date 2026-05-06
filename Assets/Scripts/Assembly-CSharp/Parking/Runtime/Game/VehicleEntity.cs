using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Framework.ForRuntime.PoolModule;
using UnityEngine;
using UnityEngine.Events;

namespace Parking.Runtime.Game
{
	public abstract class VehicleEntity : MoveEntity
	{
		private sealed class PEPOBGEIPAP
		{
			public VehicleEntity InTargetEntity;

			public VehicleEntity _003C_003E4__this;

			internal void KIGCHEIPPIJ()
			{
			}
		}

		[SerializeField]
		private List<MeshRenderer> m_ColorChangeableMrList;

		[SerializeField]
		private List<Transform> m_SeatAnchorTransList;

		[SerializeField]
		private List<Transform> m_RoleAnchorTransList;

		[SerializeField]
		private GameObject m_RoofGameObj;

		[SerializeField]
		private Transform m_ArrowGameObj;

		[SerializeField]
		private Transform m_QuestionGameObj;

		[SerializeField]
		private Transform m_ShadowTrans;

		[SerializeField]
		private Transform m_DoorTrans;

		[SerializeField]
		private Animation m_Anim;

		private Animation BLDHOAMFDFE;

		[Header("Effect")]
		[SerializeField]
		private Transform m_ExhaustTrans;

		[SerializeField]
		private Transform m_CollideTrans;

		[SerializeField]
		private Transform m_BlindRefreshTrans;

		private Vector3 MAPDDDLLADP;

		private GameEffectPoolItem PFIJAJJPCEP;

		private GameEffectPoolItem KJAOCFKKCFD;

		private GameEffectPoolItemParticle KGIJJIKFDIG;

		private GameEffectPoolItem MGCJJPDDAPC;

		private VehicleManager EGIKCNBENPP;

		private SceneAnimData PLHJMPDOMME;

		private VehicleData OMNHNDPCEEG;

		private JGBHFFLJELJ ADPBHEKDABK;

		private int EGFNCAFPDPL;

		[CompilerGenerated]
		private int _003CLGIEHHPBNPD_003Ek__BackingField;

		[CompilerGenerated]
		private Vector3 _003CGPOIJNFGNAL_003Ek__BackingField;

		private List<GameObjPoolBase> HMFCFJJFAHI;

		private Dictionary<int, RoleEntity> NLBFJGDFOCH;

		[CompilerGenerated]
		private DCEOICEIOHI _003CGLIDMJNIECG_003Ek__BackingField;

		[CompilerGenerated]
		private int _003CMIABGPBMBKF_003Ek__BackingField;

		[CompilerGenerated]
		private int _003CKBNCKDEMJAN_003Ek__BackingField;

		[CompilerGenerated]
		private int _003CEBGNDPPOBIF_003Ek__BackingField;

		[CompilerGenerated]
		private int _003CINFFCNBOLBK_003Ek__BackingField;

		public int NumOfSeat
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

		public Vector3 DoorPos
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

		public int Id => 0;

		public KPIMBKKFGKB Type => default(KPIMBKKFGKB);

		public DCEOICEIOHI Usage
		{
			[CompilerGenerated]
			get
			{
				return default(DCEOICEIOHI);
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public int ParkingIndex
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

		public int ConveyorBeltId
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

		public int ConveyorBeltPalletId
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

		public void ChangeUsage(DCEOICEIOHI FOJJJEGPNJN)
		{
		}

		public void DropByHelicopter()
		{
		}

		public void StartMove(JGBHFFLJELJ CMFHLACFCJP)
		{
		}

		public void LeaveTheParking()
		{
		}

		protected override void CFLBIDLANMA(int CHBKGAADGBO, int MCOANMJICAE)
		{
		}

		public void UpdateShadowPos()
		{
		}

		public int GetNumOfAvailableSeats()
		{
			return 0;
		}

		protected override float LECMEHOCEOL(float KACAAKLGCGJ, float AMKDBFMNKCL)
		{
			return 0f;
		}

		public void ShowBlindRefreshEffect()
		{
		}

		public void ShowSeat()
		{
		}

		public void PlayRefreshColorAnim(int FBELNCODOOC, bool OLHEDINCOJC = true)
		{
		}

		protected override void OKBDMEOCOLC()
		{
		}

		public void SetParkingIndex(int DCPEJLLPMAG)
		{
		}

		public void UpdateVehicleDataColor()
		{
		}

		protected override void EJABDIBPNDF()
		{
		}

		public void SetConveyorBeltPalletId(int KJDBIPPAPMD)
		{
		}

		protected override void LIHGNEGOOCJ(float DCEIHJJANBE)
		{
		}

		public void OnBlindRefreshEnd()
		{
		}

		public void UpdateDoorPos()
		{
		}

		protected override void KBHHOGGBECO()
		{
		}

		public void StartMoveToParking(int DCPEJLLPMAG, int AEHGJOLDJGF = 1)
		{
		}

		public void RestoreOnParking(int DCPEJLLPMAG, int PJHPIAGIKGF)
		{
		}

		public void Initialize(VehicleManager MCDLCLDPHGI, SceneAnimData BOAECMPDGPN, VehicleData NBLFMONCEJN, int KAIBKFKEPNP)
		{
		}

		public void HitTheTarget(float KACAAKLGCGJ, TweenCallback MCPLEILKAHH, VehicleEntity FBNHEFPBECE)
		{
		}

		private void OHFAPBNCAAF()
		{
		}

		public void PlayBlindRefreshAnim()
		{
		}

		protected override void EHDKPDIICEA(float HIDJPEINKJB)
		{
		}

		public bool RequestBoarding(RoleEntity HEFHONGAEMB)
		{
			return false;
		}

		public void ShowSeatEmoji(UnityAction MCPLEILKAHH)
		{
		}

		public void BeHitBy(VehicleEntity AJJLCIHBEBO)
		{
		}
	}
}
