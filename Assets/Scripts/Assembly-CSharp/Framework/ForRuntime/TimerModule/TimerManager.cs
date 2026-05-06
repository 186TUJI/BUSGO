using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.ForRuntime.TimerModule
{
	public class TimerManager : MonoSingleton<TimerManager>
	{
		private class NILNHJMNIGC
		{
			private Coroutine KGMEHHDOHKK;

			private UnityAction<bool> NFIGPGJJMNB;

			public void IKFHACMANMM(MonoBehaviour HFOLBMGLLBD, bool JINEDFFDIAB)
			{
			}

			public void AEDCACJOFOK(Coroutine BMAPJJEOEFE, UnityAction<bool> MCPLEILKAHH)
			{
			}
		}

		private sealed class PJIAALALBLF : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UnityAction<int> InCallback;

			public int InSeconds;

			public TimerManager _003C_003E4__this;

			public int InId;

			private WaitForSeconds _003Cwait1Seconds_003E5__2;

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
			public PJIAALALBLF(int _003C_003E1__state)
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

		private sealed class KFCDHIFFHFM : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public int InSeconds;

			public UnityAction<string> InCallback;

			public string InFormat;

			public TimerManager _003C_003E4__this;

			public int InId;

			private WaitForSeconds _003Cwait1Seconds_003E5__2;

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
			public KFCDHIFFHFM(int _003C_003E1__state)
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

		private sealed class ABCDGABFHJO : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UnityAction<string> InCallback;

			public string InFormat;

			public int InSeconds;

			public TimerManager _003C_003E4__this;

			public int InId;

			private WaitForSeconds _003Cwait1Seconds_003E5__2;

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
			public ABCDGABFHJO(int _003C_003E1__state)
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

		private sealed class OHGGGHJBPPE : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UnityAction<string> InCallback;

			public string InFormat;

			public int InSeconds;

			public TimerManager _003C_003E4__this;

			public int InId;

			private WaitForSeconds _003Cwait1Seconds_003E5__2;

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
			public OHGGGHJBPPE(int _003C_003E1__state)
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

		private sealed class GIOKINEOIDN : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public int InStartDelayMs;

			public int InIntervalMs;

			public UnityAction<int> InPollingCallback;

			public int InPollingTimes;

			public TimerManager _003C_003E4__this;

			public int InId;

			private WaitForSeconds _003Cwait_003E5__2;

			private int _003Ci_003E5__3;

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
			public GIOKINEOIDN(int _003C_003E1__state)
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

		private sealed class GLICNKFCEBH : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public int InSeconds;

			public UnityAction<string> InCallback;

			public TimerManager _003C_003E4__this;

			public int InId;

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
			public GLICNKFCEBH(int _003C_003E1__state)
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

		private sealed class GKACABLFBMM : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public int InDelayMs;

			public UnityAction InCallback;

			public int InId;

			public TimerManager _003C_003E4__this;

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
			public GKACABLFBMM(int _003C_003E1__state)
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

		private static int PJKIFPPHCNG;

		private static readonly global::GKPNNCMFOKM<NILNHJMNIGC> KMONDONCJJM;

		private static readonly Dictionary<int, NILNHJMNIGC> ILFPHEDIAEP;

		private void BBLGDIHNPII(int CDKLGHGMJKP, bool KMIKBEBMIAK)
		{
		}

		public int StartRepeating(float AMIKONIIHMD, float DPAJLFAAPBO, UnityAction<int> AIFHHJMEHOG, int JJKAEKFGLFG = int.MaxValue, UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		public int StartRepeating(int MGGCCKKEJMD, int NNCJFKOLCGH, UnityAction<int> AIFHHJMEHOG, int JJKAEKFGLFG = int.MaxValue, UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(KFCDHIFFHFM))]
		private IEnumerator DBJKMBIJLJF(int CDKLGHGMJKP, int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD, string ONLOMLDANPG)
		{
			return null;
		}

		[IteratorStateMachine(typeof(OHGGGHJBPPE))]
		private IEnumerator EDFANFLJHFB(int CDKLGHGMJKP, int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD, string ONLOMLDANPG)
		{
			return null;
		}

		private void APNBJNJBDDJ(int CDKLGHGMJKP, Coroutine BMAPJJEOEFE, UnityAction<bool> MCPLEILKAHH)
		{
		}

		public void CancelTrigger(int CDKLGHGMJKP, bool KMIKBEBMIAK = false)
		{
		}

		[IteratorStateMachine(typeof(ABCDGABFHJO))]
		private IEnumerator GLFKGDDOILG(int CDKLGHGMJKP, int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD, string ONLOMLDANPG)
		{
			return null;
		}

		[IteratorStateMachine(typeof(PJIAALALBLF))]
		private IEnumerator BOMPIHPIKGI(int CDKLGHGMJKP, int CPBGJEAMBBG, UnityAction<int> OKDPHBGNEMD)
		{
			return null;
		}

		public int StartCountdownHhMmSs(int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD, string ONLOMLDANPG = "{0:00}:{1:00}:{2:00}", UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		public void CancelCountdown(int CDKLGHGMJKP, bool KMIKBEBMIAK = false)
		{
		}

		public int StartTrigger(float HABEHPDPFDC, UnityAction OKDPHBGNEMD, UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		public int StartCountdownDdHhMmSs(int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD, UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		public void CancelRepeating(int CDKLGHGMJKP, bool KMIKBEBMIAK = false)
		{
		}

		public int StartTrigger(int HFHMDIAKMOO, UnityAction OKDPHBGNEMD, UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		public int StartCountdownSs(int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD, string ONLOMLDANPG = "{0}", UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(GLICNKFCEBH))]
		private IEnumerator NOAFPPBBIKG(int CDKLGHGMJKP, int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD)
		{
			return null;
		}

		[IteratorStateMachine(typeof(GIOKINEOIDN))]
		private IEnumerator AIMFBEAIFFG(int CDKLGHGMJKP, int MGGCCKKEJMD, int NNCJFKOLCGH, UnityAction<int> AIFHHJMEHOG, int JJKAEKFGLFG)
		{
			return null;
		}

		public int StartCountdownMmSs(int CPBGJEAMBBG, UnityAction<string> OKDPHBGNEMD, string ONLOMLDANPG = "{0:00}:{1:00}", UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		private static int BIKNLEHKKKO()
		{
			return 0;
		}

		public int StartCountdown(int CPBGJEAMBBG, UnityAction<int> OKDPHBGNEMD, UnityAction<bool> MHICKBNFIPA = null)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(GKACABLFBMM))]
		private IEnumerator MBNDBCBLHJP(int CDKLGHGMJKP, int HFHMDIAKMOO, UnityAction OKDPHBGNEMD)
		{
			return null;
		}
	}
}
