using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Parking.Runtime.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public abstract class ScrollPackBase : MonoBehaviour, DGNHNBODFOO
	{
		[Serializable]
		private class TextMapping
		{
			public TextMeshProUGUI m_Text;

			public PDABAPHNPLK m_LocalizationId;
		}

		[SerializeField]
		protected ButtonCustomized m_PurchaseBtn;

		[SerializeField]
		protected TextMeshProUGUI m_PriceTxt;

		[NonSerialized]
		public bool IsShow;

		[Header("Localization")]
		[SerializeField]
		private List<TextMapping> m_TextMappings;

		[CompilerGenerated]
		private BHAGNIIKLCO _003CIOEDGABHKBN_003Ek__BackingField;

		public GameObject GameObj => null;

		public BHAGNIIKLCO Language
		{
			[CompilerGenerated]
			get
			{
				return default(BHAGNIIKLCO);
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public virtual void Init()
		{
		}

		protected void PDBGLGDIHLB()
		{
		}

		public void Show(bool DLLCCGDILMJ)
		{
		}

		public void OnLocalizationUpdated(DFKKCPCBEKM MCDLCLDPHGI)
		{
		}

		protected virtual void FPMOIEALEGG()
		{
		}

		protected virtual void ICAHJCDMGEB(DFKKCPCBEKM MCDLCLDPHGI)
		{
		}

		protected abstract ProductInfo LBAJAPKLBKF();

		protected virtual void CJPFCLAPMOJ()
		{
		}

		protected virtual void DBDNOBCDMCA()
		{
		}
	}
}
