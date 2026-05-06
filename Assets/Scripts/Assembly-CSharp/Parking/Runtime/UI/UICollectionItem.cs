using System.Runtime.CompilerServices;
using Parking.Runtime.Config;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UICollectionItem : MonoBehaviour
	{
		[SerializeField]
		private GameObject m_BoardY;

		[SerializeField]
		private GameObject m_BoardB;

		[SerializeField]
		private GameObject m_UpGameObj;

		[SerializeField]
		private GameObject m_BottomGameObj;

		[SerializeField]
		private GameObject m_ReceivedGameObj;

		[SerializeField]
		private TextMeshProUGUI m_ReceivedIndexText;

		[SerializeField]
		private GameObject m_UnclaimedGameObj;

		[SerializeField]
		private TextMeshProUGUI m_UnclaimedIndexText;

		[SerializeField]
		private GameObject m_EffGameObj;

		[SerializeField]
		private GameObject m_RewardGameObj;

		[SerializeField]
		private RectTransform m_RewardIconRectTrans;

		[SerializeField]
		private TextMeshProUGUI m_RewardCountText;

		[SerializeField]
		private GameObject m_HookGameObj;

		[SerializeField]
		private GameObject m_LockGameObj;

		private int OEIJNIANOGE;

		private Image DOIJGBEIFLN;

		private int OEJKBNIOCDC;

		private int IMLHCNGMNDI;

		private UnityAction<int> APALACGNJLG;

		[CompilerGenerated]
		private RewardPropItem[] _003CEBEBINKBBNC_003Ek__BackingField;

		public RewardPropItem[] RewardItems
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

		private void Awake()
		{
		}

		[CompilerGenerated]
		private void FKNIBCLAODE(Sprite HOIBODGBBKK)
		{
		}

		private void PIMGKPLKLOE(bool CPFAFJHDCJP)
		{
		}

		public Vector3 GetRewardIconPos()
		{
			return default(Vector3);
		}

		private void FFKAENOENDN()
		{
		}

		public void Initialize(int JMBPLOGGMOL, RewardPropItem[] KGDKKAGNNAE, UnityAction<int> NAMINAHPKNM)
		{
		}
	}
}
