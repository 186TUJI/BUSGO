using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.PoolModule;
using TMPro;
using UnityEngine;

namespace Parking.Runtime.Game
{
	public class ConveyorBeltEntity : GameObjPoolBase
	{
		[Header("Component")]
		[SerializeField]
		private Transform m_BeltParentTrans;

		[SerializeField]
		private Transform m_PalletParentTrans;

		[SerializeField]
		private Transform m_PoolParentTrans;

		[Space]
		[SerializeField]
		private Transform m_LeftAnchorTrans;

		[SerializeField]
		private Transform m_RightAnchorTrans;

		[Space]
		[SerializeField]
		private TextMeshPro m_SignText;

		[Header("Prefab")]
		[SerializeField]
		private GameObject m_BeltItemPrefab;

		[SerializeField]
		private GameObject m_PalletItemPrefab;

		[Header("Belt")]
		[SerializeField]
		private float m_BeltItemWidth;

		[Header("Pallet")]
		[SerializeField]
		private float m_PalletWidth;

		[SerializeField]
		private float m_PalletSpace;

		[Header("Speed")]
		[SerializeField]
		private float m_BeltSpeed;

		[SerializeField]
		private float m_PalletSpeed;

		private VehicleManager EGIKCNBENPP;

		private float KKJOLDBIMOI;

		private int PKLACLOHDKC;

		private int EJEDEMHCEAA;

		private readonly List<ConveyorBeltItem> HJJGEOELJOL;

		private int PODNOBBDFKI;

		private float AFEALPALFIO;

		private int KLBOKEAKOGH;

		private Vector3 LCLBNGFALML;

		private readonly List<ConveyorBeltPallet> ECOCGPGOEHC;

		private int DIENIOEOMCG;

		private float OFBBPEAKPEL;

		private int JBNDICGJEMF;

		private Vector3 MLCPALGMHEJ;

		[CompilerGenerated]
		private readonly Queue<int> _003CHDJINDFKCDD_003Ek__BackingField;

		private int KEDKGDAHIBK;

		private bool MMBCLLMIMCK;

		private int GEAEMNPELJM;

		public Transform PoolParentTrans => null;

		public Queue<int> VehicleIdQueue
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		private void Update()
		{
		}

		public void PlayStartAnim()
		{
		}

		private void HGNHMMADPDE(float PNKOFDCEIFJ)
		{
		}

		private void EDMDMCHCGAF()
		{
		}

		protected override void OKBDMEOCOLC()
		{
		}

		public void VehicleWillLeaves(int CDKLGHGMJKP)
		{
		}

		public void Initialize(VehicleManager MCDLCLDPHGI, KFLJGEMFDFC KKOMOFANICF)
		{
		}

		public void ReqPause()
		{
		}

		protected override void KBHHOGGBECO()
		{
		}

		private void DIPOCKKKBBN(float PNKOFDCEIFJ)
		{
		}

		public void OnDataFilled()
		{
		}

		private void JMLLACJFKPJ(ConveyorBeltPallet MFKKODMIGBP)
		{
		}

		public void ReqResume()
		{
		}
	}
}
