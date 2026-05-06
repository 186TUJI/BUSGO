using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace Framework.ForRuntime.UIModule
{
	public class UIUtility : MonoBehaviour, OEJJNKEDNPE
	{
		private sealed class BJBBPOEFJPP : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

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
			public BJBBPOEFJPP(int _003C_003E1__state)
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

		private sealed class GHGEOEJAFDG : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIUtility _003C_003E4__this;

			public float InShowTime;

			private float _003Ctimer_003E5__2;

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
			public GHGEOEJAFDG(int _003C_003E1__state)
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

		[Header("Toast")]
		[SerializeField]
		private RectTransform toastRect;

		[SerializeField]
		private Animation toastAni;

		[SerializeField]
		private TextMeshProUGUI toastTxt;

		private readonly Vector2 DODJAOGCEKO;

		private readonly Vector2 HLLKBFGALGC;

		private const float AEMJDDFGAMK = 0.17f;

		private Coroutine PAJJBMHFDGE;

		public void ShowNotice(string PGGPEIAKNEG, float CPKLPOEBDGG = 2f, string ENDLBKEPENB = null, string NMOBEPMGHAK = null)
		{
		}

		public bool ShowDialog(string NKHAKEMCEDF, string NEDHODNOPCG, string DEHLIHLJDHG, string FEPAKJIJHEP = null)
		{
			return false;
		}

		public int DisplayDialogComplex(string NKHAKEMCEDF, string NEDHODNOPCG, string DEHLIHLJDHG, string HLCNMFDJMIP, string FEPAKJIJHEP)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(GHGEOEJAFDG))]
		private IEnumerator CIDIBCALFMA(float CPKLPOEBDGG)
		{
			return null;
		}

		[IteratorStateMachine(typeof(BJBBPOEFJPP))]
		public IEnumerator Initialize()
		{
			return null;
		}

		public void ShowToast(string PGGPEIAKNEG, float CPKLPOEBDGG = 1f, int LDNFALHHLIE = 0)
		{
		}
	}
}
