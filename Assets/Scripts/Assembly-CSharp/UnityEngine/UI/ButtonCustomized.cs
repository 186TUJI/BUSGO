using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class ButtonCustomized : MonoBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IPointerClickHandler
	{
		[SerializeField]
		private GameObject m_GameObj;

		[SerializeField]
		private RectTransform m_RectTrans;

		[SerializeField]
		private RectTransform m_ContentRectTrans;

		[SerializeField]
		private Image m_ContentImg;

		[SerializeField]
		private bool m_IsInteractable;

		[SerializeField]
		private bool m_IsGray;

		[SerializeField]
		private bool m_IsAlwaysExecute;

		[SerializeField]
		private float m_ClickIntervalTime;

		[SerializeField]
		private Animation m_BindAnim;

		[SerializeField]
		private string m_DownAnimClipName;

		[SerializeField]
		private string m_UpAnimClipName;

		private static Material HFHHNJGLMJP;

		[SerializeField]
		private UnityEvent m_OnClick;

		private float DCIKGKKHGOA;

		public GameObject GameObj => m_GameObj != null ? m_GameObj : gameObject;

		public RectTransform RectTrans => m_RectTrans != null ? m_RectTrans : transform as RectTransform;

		public RectTransform ContentRectTrans => m_ContentRectTrans != null ? m_ContentRectTrans : RectTrans;

		public Image ContentImg => m_ContentImg;

		public bool Interactable
		{
			get
			{
				return m_IsInteractable;
			}
			set
			{
				m_IsInteractable = value;
				if (m_ContentImg != null)
				{
					m_ContentImg.raycastTarget = value || m_IsAlwaysExecute;
				}
			}
		}

		public bool IsGray => m_IsGray;

		public bool IsAlwaysExecute => m_IsAlwaysExecute;

		public Animation BindAnim => m_BindAnim;

		private static Material IGKKFMBNPFD => null;

		public UnityEvent OnClick
		{
			get
			{
				if (m_OnClick == null)
				{
					m_OnClick = new UnityEvent();
				}
				return m_OnClick;
			}
			set
			{
				m_OnClick = value;
			}
		}

		private void AEDCACJOFOK()
		{
		}

		public void SetGray(bool GOHOPHNIPEJ)
		{
			m_IsGray = GOHOPHNIPEJ;
			if (m_ContentImg != null)
			{
				m_ContentImg.color = GOHOPHNIPEJ ? Color.gray : Color.white;
			}
		}

		private void Awake()
		{
			if (m_GameObj == null)
			{
				m_GameObj = gameObject;
			}
			if (m_RectTrans == null)
			{
				m_RectTrans = transform as RectTransform;
			}
			if (m_ContentRectTrans == null)
			{
				m_ContentRectTrans = m_RectTrans;
			}
			if (m_ContentImg == null)
			{
				m_ContentImg = GetComponent<Image>();
			}
			if (m_OnClick == null)
			{
				m_OnClick = new UnityEvent();
			}
			if (m_ClickIntervalTime <= 0f)
			{
				m_ClickIntervalTime = 0.05f;
			}
			if (!m_IsInteractable && !m_IsGray)
			{
				m_IsInteractable = true;
			}
		}

		public void OnPointerDown(PointerEventData PNANDFEBFMN)
		{
			if (m_IsInteractable || m_IsAlwaysExecute)
			{
				PlayAnim(m_DownAnimClipName);
			}
		}

		public void StopAnim()
		{
			if (m_BindAnim != null)
			{
				m_BindAnim.Stop();
			}
		}

		public void SetAlwaysExecute(bool LHKBKODNAOO)
		{
			m_IsAlwaysExecute = LHKBKODNAOO;
		}

		public void OnPointerClick(PointerEventData PNANDFEBFMN)
		{
			if (!m_IsInteractable && !m_IsAlwaysExecute)
			{
				return;
			}

			if (m_ClickIntervalTime > 0f && Time.unscaledTime - DCIKGKKHGOA < m_ClickIntervalTime)
			{
				return;
			}

			DCIKGKKHGOA = Time.unscaledTime;
			if (m_OnClick != null)
			{
				m_OnClick.Invoke();
			}
		}

		private void OnEnable()
		{
			if (m_BindAnim != null && !string.IsNullOrEmpty(m_UpAnimClipName) && m_BindAnim.GetClip(m_UpAnimClipName) != null)
			{
				m_BindAnim.Play(m_UpAnimClipName);
			}
		}

		public void OnPointerUp(PointerEventData PNANDFEBFMN)
		{
			if (m_IsInteractable || m_IsAlwaysExecute)
			{
				PlayAnim(m_UpAnimClipName);
			}
		}

		public void PlayAnim(string FEMIOACJFJN)
		{
			if (m_BindAnim == null || string.IsNullOrEmpty(FEMIOACJFJN) || m_BindAnim.GetClip(FEMIOACJFJN) == null)
			{
				return;
			}

			m_BindAnim.Play(FEMIOACJFJN);
		}
	}
}
