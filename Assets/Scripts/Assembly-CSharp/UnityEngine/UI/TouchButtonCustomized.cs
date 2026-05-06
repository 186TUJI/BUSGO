using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class TouchButtonCustomized : MonoBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
	{
		[SerializeField]
		private GameObject m_GameObj;

		[SerializeField]
		private bool m_IsInteractable;

		public UnityEvent m_OnClickUp;

		public UnityEvent m_OnClickDown;

		public GameObject GameObj => null;

		public bool Interactable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public UnityEvent OnClickUp
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UnityEvent OnClickDown
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void OnPointerUp(PointerEventData PNANDFEBFMN)
		{
		}

		private void AEDCACJOFOK()
		{
		}

		public void OnPointerDown(PointerEventData PNANDFEBFMN)
		{
		}
	}
}
