using System;
using System.Runtime.CompilerServices;
using Parking.Runtime.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class PropBtn : MonoBehaviour, JIBJGPNBBBI
	{
		private sealed class FJCEFBDCELP
		{
			public Action unlockCallback;

			internal void AKOKGKLGPJA()
			{
			}
		}

		[SerializeField]
		private ButtonCustomized button;

		[SerializeField]
		private CanvasGroup locked;

		[SerializeField]
		private GameObject unlock;

		[SerializeField]
		private TextMeshProUGUI unlockLevelTxt;

		[SerializeField]
		private OKMKGHFNBBG propType;

		[SerializeField]
		private GameObject addBtn;

		[SerializeField]
		private GameObject redPoint;

		[SerializeField]
		private TextMeshProUGUI propNum;

		[SerializeField]
		private Animation receiveAni;

		[SerializeField]
		private GameObject receiveEff;

		[SerializeField]
		private GameObject free;

		private GameSaveData MHGCIGJDCHD;

		[CompilerGenerated]
		private bool _003CFCICCJAPECA_003Ek__BackingField;

		[CompilerGenerated]
		private bool _003CMMLFPICPJNJ_003Ek__BackingField;

		private Canvas JOLNCPACIGJ;

		private GraphicRaycaster NGHAAMGPNDG;

		public bool IsUnlock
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

		public bool WaitForUnlock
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

		public void Init()
		{
		}

		public void RefreshNum()
		{
		}

		public void PlayUnlock()
		{
		}

		public void RemoveOrder()
		{
		}

		[CompilerGenerated]
		private void CJFJBAMMIOG()
		{
		}

		public void AddOrder()
		{
		}

		public Transform GetTrans()
		{
			return null;
		}

		public void RegisterClick(Action NLJKKCHFGCP)
		{
		}

		public void OnLocalizationUpdated()
		{
		}

		private void PANLBJJJHKK(HIOHBFIPBMA CNHHGNDMPDN)
		{
		}

		[CompilerGenerated]
		private void KKKBNJEIGIC()
		{
		}

		public void PlayReceiveAni()
		{
		}

		public void SetState()
		{
		}
	}
}
