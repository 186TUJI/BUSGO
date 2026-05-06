using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.ForRuntime.UtilModule
{
	public class ScrollRectCustomized : UIBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler
	{
		[Serializable]
		private class Snap
		{
			public bool m_Enable;

			public float m_VelocityThreshold;

			public float m_Duration;

			public HIBCHPEFBPH m_Easing;
		}

		private class PDMPILJCBPP
		{
			public bool LLNOCINHDGD;

			public bool KNHPHOJFIGK;

			public float FPJPOIHCJED;

			public BOECDOBKPEB NFMBBGNHIJN;

			public float DEKONOCLFBP;

			public float BLDPLHEOJIH;

			public Action OELPJFJMGBE;

			public void KBMHPJJAFJL()
			{
			}

			public void DPHKLHFCFIH()
			{
			}
		}

		[SerializeField]
		private RectTransform m_ViewportRectTrans;

		[SerializeField]
		private ADFDDHPAABL m_ScrollDirection;

		[SerializeField]
		private PGDJHPIOFGL m_MovementType;

		[SerializeField]
		private float m_Elasticity;

		[SerializeField]
		private float m_ScrollSensitivity;

		[SerializeField]
		private bool m_Inertia;

		[SerializeField]
		private float m_DecelerationRate;

		[SerializeField]
		private Snap m_Snap;

		[SerializeField]
		private bool m_Draggable;

		[SerializeField]
		private Scrollbar m_Scrollbar;

		private readonly PDMPILJCBPP ELJOFJFANGI;

		private Action<float> NDOPCHIEEBF;

		private Action<int> BCPGAAKJNMJ;

		private Vector2 OMIKOFPJLHP;

		private float OKNMCBFLFMN;

		private float OAJLDHADJKG;

		private float LIMIJGFNGLG;

		private int IMLHCNGMNDI;

		private bool PPBLEIOHHNE;

		private bool BIJOIGDCAGG;

		private bool HKAJBALPNBH;

		private float PMGHDMMLAAA;

		private static readonly BOECDOBKPEB LEDHHNCKMAK;

		public float ViewportSize => 0f;

		public ADFDDHPAABL ScrollDirection => default(ADFDDHPAABL);

		public PGDJHPIOFGL MovementType
		{
			get
			{
				return default(PGDJHPIOFGL);
			}
			set
			{
			}
		}

		public float Elasticity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float ScrollSensitivity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool Inertia
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float DecelerationRate
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool SnapEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool Draggable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Scrollbar Scrollbar => null;

		public float Position
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void SetTotalCount(int BDGDFJOFCAP)
		{
		}

		private void HEOAPIKDGHE(int JMBPLOGGMOL)
		{
		}

		public void OnSelectionChanged(Action<int> OKDPHBGNEMD)
		{
		}

		void IPointerUpHandler.OnPointerUp(PointerEventData PNANDFEBFMN)
		{
		}

		void IDragHandler.OnDrag(PointerEventData PNANDFEBFMN)
		{
		}

		private float IINBCKKBAPK(float JFEOKHEAFBG, int EONHKOFJMFL)
		{
			return 0f;
		}

		void IBeginDragHandler.OnBeginDrag(PointerEventData PNANDFEBFMN)
		{
		}

		private float FJJEJJNICAM(float NLDNMJGLAGI, float ENLMJABPOMI)
		{
			return 0f;
		}

		public void ScrollTo(float JFEOKHEAFBG, float GFABKJBCONO, BOECDOBKPEB DGPGLOEBPKC, Action LOCICNAEAFA = null)
		{
		}

		public void OnValueChanged(Action<float> OKDPHBGNEMD)
		{
		}

		private float MJJJKCKBPDB(float JFEOKHEAFBG)
		{
			return 0f;
		}

		void IScrollHandler.OnScroll(PointerEventData PNANDFEBFMN)
		{
		}

		public void ScrollTo(float JFEOKHEAFBG, float GFABKJBCONO, Action LOCICNAEAFA = null)
		{
		}

		void IEndDragHandler.OnEndDrag(PointerEventData PNANDFEBFMN)
		{
		}

		void IPointerDownHandler.OnPointerDown(PointerEventData PNANDFEBFMN)
		{
		}

		private float MMIOKJCDIDD(float KFCIJGNBGNC, float CPACPGOJKEI)
		{
			return 0f;
		}

		private void EGNBMMPKKIL(float JFEOKHEAFBG, bool CIIDKFPOJFK = true)
		{
		}

		public void JumpTo(int JMBPLOGGMOL)
		{
		}

		public void ScrollTo(float JFEOKHEAFBG, float GFABKJBCONO, HIBCHPEFBPH AEMMLGBNAKI, Action LOCICNAEAFA = null)
		{
		}

		private void Update()
		{
		}

		protected override void Start()
		{
		}

		[CompilerGenerated]
		private void PODLDFCJFBC(float IINKNMOIBLE)
		{
		}

		public CEOCDOPKJGJ GetMovementDirection(int MHFPBNDKBDF, int NEJONJGEFBB)
		{
			return default(CEOCDOPKJGJ);
		}
	}
}
