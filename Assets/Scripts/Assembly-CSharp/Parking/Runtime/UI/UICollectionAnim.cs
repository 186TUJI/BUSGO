using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.UIModule;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UICollectionAnim : UIBase
	{
		private sealed class DLOPBCJDELI
		{
			public UICollectionAnim _003C_003E4__this;

			public UILogin uiLogin;

			internal void PHDNCCBOOLA()
			{
			}
		}

		private sealed class KEPCPKPBFNE : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UICollectionAnim _003C_003E4__this;

			public Vector3 InStartPos;

			public Vector3 InEndPos;

			public UnityAction InCompleted;

			private float _003Ctime_003E5__2;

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
			public KEPCPKPBFNE(int _003C_003E1__state)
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

		private sealed class CFMHLAAKNJG : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public object InParam;

			public UICollectionAnim _003C_003E4__this;

			private PHBOCLCMDMI _003Cparam_003E5__2;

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
			public CFMHLAAKNJG(int _003C_003E1__state)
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

		[SerializeField]
		private RectTransform m_RewardRectTrans;

		[SerializeField]
		private Image m_IconImg;

		[SerializeField]
		private TextMeshProUGUI m_Text;

		[Header("Anim")]
		[SerializeField]
		private float m_DisplayDuration;

		[SerializeField]
		private float m_Interval;

		[SerializeField]
		private AnimationCurve m_MoveCurve;

		[SerializeField]
		private float m_OriginScale;

		[SerializeField]
		private float m_TargetScale;

		[SerializeField]
		private AnimationCurve m_ScaleCurve;

		private NEENDBOJONN NPNFHFODEKE;

		private PHBOCLCMDMI ICJEBMOJDID;

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		protected override void DEKOADBCKLK()
		{
		}

		[IteratorStateMachine(typeof(KEPCPKPBFNE))]
		private IEnumerator MKFEJFEEDND(Vector3 NEMHADCPKCF, Vector3 DDICDAGPBEN, UnityAction NMNBMKKJPOJ)
		{
			return null;
		}

		[CompilerGenerated]
		private void LKKNKBHHOBJ(Sprite HOIBODGBBKK)
		{
		}

		[IteratorStateMachine(typeof(CFMHLAAKNJG))]
		protected override IEnumerator LAJFMKCDEHM(object CJMPBLOHDDN)
		{
			return null;
		}
	}
}
