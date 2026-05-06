using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UIGameLoading : MonoSingleton<UIGameLoading>
	{
		private sealed class EOPOMIDPCCL : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIGameLoading _003C_003E4__this;

			public AHLGCMDAJNA progressRate;

			public Action endAction;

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
			public EOPOMIDPCCL(int _003C_003E1__state)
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

		[Header("Loading")]
		[SerializeField]
		private GameObject m_LoadingGo;

		[SerializeField]
		private Image m_Img;

		[SerializeField]
		private Slider m_LoadingSlider;

		[SerializeField]
		private RectTransform m_LoadingImgRectTrans;

		[SerializeField]
		private GameObject m_ThanksgivingEffectGo;

		private float BEFPEHOBHIF;

		private WaitForSeconds PFJKFFKFIMD;

		private const float BLMBFPKCDDA = 0.1f;

		public void Show()
		{
		}

		[IteratorStateMachine(typeof(EOPOMIDPCCL))]
		private IEnumerator MFNBGFKFMJH(AHLGCMDAJNA CANBIGIDFCN, Action PGEBFICKHCA)
		{
			return null;
		}

		[CompilerGenerated]
		private void BKJPCJPFBOK(Sprite HOIBODGBBKK)
		{
		}

		protected override void Awake()
		{
		}

		public void StartProgress(AHLGCMDAJNA CANBIGIDFCN, Action PGEBFICKHCA = null)
		{
		}
	}
}
