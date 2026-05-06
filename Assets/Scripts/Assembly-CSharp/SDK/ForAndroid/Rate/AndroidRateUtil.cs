using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using Google.Play.Common;
using Google.Play.Review;
using UnityEngine.Events;

namespace SDK.ForAndroid.Rate
{
	public class AndroidRateUtil : MonoSingleton<AndroidRateUtil>
	{
		private sealed class PNKNNCGDGBI : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AndroidRateUtil _003C_003E4__this;

			private float _003Ctimer_003E5__2;

			private ReviewManager _003CreviewMgr_003E5__3;

			private PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> _003CrequestFlowOperation_003E5__4;

			private PlayAsyncOperation<VoidResult, ReviewErrorCode> _003ClaunchFlowOperation_003E5__5;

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
			public PNKNNCGDGBI(int _003C_003E1__state)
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

		private sealed class MOKLLMPKFIN : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AndroidRateUtil _003C_003E4__this;

			public float InWaitTime;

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
			public MOKLLMPKFIN(int _003C_003E1__state)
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

		private const float CFKPHBCMMGF = 2000f;

		private const float FIMIGNLKAOF = 410f;

		private const float LOEIBLJGFOG = 2f;

		private bool NLNJEDHJMCL;

		private bool NBJDNKNOFHM;

		private DateTime GEAEMNPELJM;

		private DateTime EEBIAIBFAFB;

		private DateTime FCDBOPCKMCD;

		private UnityAction<bool> OKCLCFPPCMK;

		[IteratorStateMachine(typeof(MOKLLMPKFIN))]
		private IEnumerator CPDEMCNADAM(float DNOIFEAFMDK)
		{
			return null;
		}

		private void DEJOEIAJFOI(bool DOAIKAGPEMG)
		{
		}

		[IteratorStateMachine(typeof(PNKNNCGDGBI))]
		private IEnumerator OPEEKAJHLMP()
		{
			return null;
		}

		private void OnApplicationPause(bool GIMIEBFHNDG)
		{
		}

		private void JMNHIKMJMLP()
		{
		}

		public void CallInAppReview(UnityAction<bool> OKDPHBGNEMD)
		{
		}
	}
}
