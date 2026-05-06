using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Parking.Runtime.UI
{
	public class ScrollItems : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		private sealed class FJMOFJMBNAE : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ScrollItems _003C_003E4__this;

			public float InInTargetPos;

			private float _003Cduration_003E5__2;

			private float _003Celapsed_003E5__3;

			private Vector2 _003CstartPos_003E5__4;

			private Vector2 _003CtargetPos_003E5__5;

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
			public FJMOFJMBNAE(int _003C_003E1__state)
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

		private sealed class NPCMFLHBNEJ : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ScrollItems _003C_003E4__this;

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
			public NPCMFLHBNEJ(int _003C_003E1__state)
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

		[Header("滑动")]
		[SerializeField]
		private RectTransform m_Adapter;

		[SerializeField]
		private RectTransform m_Move;

		[SerializeField]
		private float m_AutoScrollInterval;

		[Header("页签点")]
		[SerializeField]
		private RectTransform m_PointsParent;

		[SerializeField]
		private GameObject m_PointPrefab;

		[SerializeField]
		private RectTransform m_SelectedImage;

		[SerializeField]
		private float m_SpacingX;

		private List<RectTransform> BOIHACAIHBN;

		private float MBPCONAIPJM;

		private int FBHKDHCOCKF;

		private Vector2 JABNEKCHPGK;

		private Vector2 KIFNPFCKGHM;

		private bool MPMOBFMDDDB;

		private Coroutine FNGOCFBJOFG;

		private int JBKMBPEGFPD;

		private List<RectTransform> CCMLKKCMDDE;

		private bool MMENBFDLLFK;

		public int ItemCount => 0;

		public void ResetItems()
		{
		}

		public void Show()
		{
		}

		[IteratorStateMachine(typeof(NPCMFLHBNEJ))]
		private IEnumerator GBKIFLMAMIP()
		{
			return null;
		}

		private void BDMAEGKMGGO()
		{
		}

		private void PGLEIFACPMC()
		{
		}

		public void AddItem(Transform IBOGBDCJLKF)
		{
		}

		private void ABOBDAJAJBO()
		{
		}

		public void OnEndDrag(PointerEventData PNANDFEBFMN)
		{
		}

		[IteratorStateMachine(typeof(FJMOFJMBNAE))]
		private IEnumerator PIOGMLBFMCA(float NAHLHEGPBNC)
		{
			return null;
		}

		private void FGFMNGNJCAN(bool PNAHMAJPJKO)
		{
		}

		private void LDHFEHJBAEM()
		{
		}

		public void OnBeginDrag(PointerEventData PNANDFEBFMN)
		{
		}

		private int AMNKGFADAHN(int NBDMIGPHAAB)
		{
			return 0;
		}

		public void OnDrag(PointerEventData PNANDFEBFMN)
		{
		}

		private int BDDACCMFBDD(int OOALLCHONPF)
		{
			return 0;
		}

		private void AEKJCKMDDGP()
		{
		}

		public void Init(float HKHIEENMMNM)
		{
		}

		public void RemoveItem(RectTransform ILDEINJPKPI)
		{
		}

		public void AddItemLogic(RectTransform BAEJAEAKIMI)
		{
		}

		public void Hide()
		{
		}

		private int FLBEIEKKNFA(int OOALLCHONPF)
		{
			return 0;
		}
	}
}
