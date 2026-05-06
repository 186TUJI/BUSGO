using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Parking.Runtime.Game
{
	public class VehicleManager : MonoBehaviour
	{
		private sealed class NOOKNJCNDMP : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public VehicleManager _003C_003E4__this;

			private List<int> _003CidList_003E5__2;

			private List<VehicleEntity> _003CvehicleList_003E5__3;

			private List<int> _003ClistLastColor_003E5__4;

			private int _003Ccount_003E5__5;

			private WaitForSeconds _003Cwait_003E5__6;

			private int _003Ci_003E5__7;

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
			public NOOKNJCNDMP(int _003C_003E1__state)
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

		private sealed class AKJLMAHBHFB : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public VehicleManager _003C_003E4__this;

			public UnityAction InCompletedAction;

			private WaitForSeconds _003Cwait_003E5__2;

			private int _003Ci_003E5__3;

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
			public AKJLMAHBHFB(int _003C_003E1__state)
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

		[Header("Components")]
		[SerializeField]
		private Transform m_Trans;

		[SerializeField]
		private Transform m_RootTrans;

		[SerializeField]
		private Transform m_MovingTrans;

		[Header("Border")]
		[SerializeField]
		private Transform m_TopBorderTrans;

		[SerializeField]
		private Transform m_BottomBorderTrans;

		[SerializeField]
		private Transform m_LeftBorderTrans;

		[SerializeField]
		private Transform m_RightBorderTrans;

		private float BDLDKDIACDO;

		private Vector3 OCGBGICOMKK;

		private Vector3 IMMBFHMLOFH;

		private Vector3 LOMPLGIDCMO;

		private float JALNKMKNLCE;

		private Vector3 KMHAKBCNPEF;

		private Vector3 IPPIGNFKBBB;

		private Vector3 ALCEJIPBBOF;

		private Vector3 KCHGEBGDIGM;

		private Vector3 BMOLKNPOMCP;

		private Vector3 GOPCLBKPPNP;

		private LevelSceneController OJNGFEAFPEJ;

		private SceneAnimData PLHJMPDOMME;

		private Dictionary<int, VehicleEntity> CDKOCJJEIFO;

		private Dictionary<int, VehicleProxy> KKOONKALHII;

		private HashSet<int> DOMKKNGGBAP;

		private int FIOKFOODCEF;

		private List<GarageEntity> AGPFDDAKHGG;

		private int GGMPCBONGOD;

		private Dictionary<int, ConveyorBeltEntity> KPLFJCGDPEG;

		private int MDGKCNGJCFD;

		private int BFDOHICFGNN;

		private int HAIDGGBOLGN;

		public Transform GetRootTrans()
		{
			return null;
		}

		private void DONICGGHJHD(IReadOnlyList<VehicleData> GADLGFACJLG)
		{
		}

		public void PlayStartAnim()
		{
		}

		public void OnVehicleChanged()
		{
		}

		public Transform GetMovingTrans()
		{
			return null;
		}

		public void OnVehicleExit()
		{
		}

		public void ReqResumeConveyorBelt(int KAIBKFKEPNP)
		{
		}

		public void Resume()
		{
		}

		private void BGDAMPDEFLG(KJFGOFMPBMD[] ONECMHMMGAL)
		{
		}

		private void HIEOFIIHIAD(Vector3 DLENBMPIGLM, Vector3 CMFJNNMMNMA)
		{
		}

		private float NFDJMLIJHLO(Vector3 CLEAJGCDHPO, float LDGNLFMNCLP)
		{
			return 0f;
		}

		private void PMOBAPDJDBB(Transform JKLFFKHAMOC, VehicleData CBPHGKCNBCF, int KAIBKFKEPNP)
		{
		}

		public void GuideProductVehicles(IList<int> PEAPMPININN)
		{
		}

		public void ReqPauseAllConveyorBelt()
		{
		}

		[IteratorStateMachine(typeof(AKJLMAHBHFB))]
		public IEnumerator RefreshColor(UnityAction MCPLEILKAHH)
		{
			return null;
		}

		public void StartNewLevel(LevelData FPMEEOKOHNM)
		{
		}

		private ConveyorBeltEntity KLPJFPMFLPN(ConveyorBeltData EKMPDEENAJH)
		{
			return null;
		}

		public void CusStart(LevelSceneController AOIDNBKHMBE, SceneAnimData BOAECMPDGPN, float DHGMBAHJHED, Vector3 PABDLKIEKLN, Vector3 PJDPANBBLOH, Vector3 PPOFJFIOCON, Vector3 CMFJNNMMNMA)
		{
		}

		public void OnVehicleLeavedVipParking()
		{
		}

		public void VehicleHasArrived(VehicleEntity AJJLCIHBEBO)
		{
		}

		public void GameOver()
		{
		}

		public void ExitFromGarage(VehicleData NBLFMONCEJN, Transform CLGEKIGBFEE, List<Vector3> INLEMHMFOBG)
		{
		}

		public bool ProcessBorderRay(string MHNLINFJNII, Vector3 DFGNGHPBHEF, int CDKLGHGMJKP)
		{
			return false;
		}

		public List<Vector3> GetExitPath()
		{
			return null;
		}

		public void ProcessVehicleRay(Transform EBCJEBHCBMI, float KACAAKLGCGJ, int CDKLGHGMJKP, TweenCallback MCPLEILKAHH)
		{
		}

		public bool TryGetEntityById(int CDKLGHGMJKP, out VehicleEntity EKJCHGNNHAM)
		{
			EKJCHGNNHAM = null;
			return false;
		}

		public void Pause()
		{
		}

		public List<Vector3> GetParkingExitPath(int JMBPLOGGMOL)
		{
			return null;
		}

		private void OOLMHMPINIK(List<GarageData> GOOHKGANIGM, float BDPAFNLGKCD)
		{
		}

		public void OnVehicleLiftByHelicopter(VehicleEntity AJJLCIHBEBO)
		{
		}

		private void BOGCPGLOFHO(List<GarageData> GOOHKGANIGM, float BDPAFNLGKCD, Dictionary<int, int> MEJKICAKDPH, Dictionary<int, int> JCEADPBKMLI)
		{
		}

		[IteratorStateMachine(typeof(NOOKNJCNDMP))]
		private IEnumerator ONKDENOPFGO()
		{
			return null;
		}

		public bool TryGetEntityAndProxyById(int CDKLGHGMJKP, out VehicleEntity EKJCHGNNHAM, out VehicleProxy APPIGMHGMIB)
		{
			EKJCHGNNHAM = null;
			APPIGMHGMIB = null;
			return false;
		}

		public RoleEntity RestorePassenger(Transform PAGKBHIHCJO, int NJCPFAICHOL)
		{
			return null;
		}

		private void IGMNFAMMECA(IReadOnlyList<VehicleData> GADLGFACJLG, Dictionary<int, int> JCEADPBKMLI)
		{
		}

		public void ReqPauseConveyorBelt(int KAIBKFKEPNP)
		{
		}

		public void ReqResumeAllConveyorBelt()
		{
		}

		private void PJOBBBCHKOK(List<ConveyorBeltData> BLDPINKGOFK, Dictionary<int, int> JCEADPBKMLI)
		{
		}

		private void LHJEFMCJKLF()
		{
		}

		private void KLPJFPMFLPN(List<ConveyorBeltData> BLDPINKGOFK)
		{
		}

		private void CEHNGABLDIE(VehicleData CBPHGKCNBCF)
		{
		}

		public void RestoreArchive(LevelData FPMEEOKOHNM, Dictionary<int, int> JCEADPBKMLI, KJFGOFMPBMD[] ONECMHMMGAL, Dictionary<int, int> MEJKICAKDPH)
		{
		}
	}
}
