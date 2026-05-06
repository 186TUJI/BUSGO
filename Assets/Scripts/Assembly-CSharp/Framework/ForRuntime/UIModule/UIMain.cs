using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.ForRuntime.UIModule
{
	public class UIMain : MonoBehaviour, DMMACPAGBJC
	{
		private sealed class HIPAIBMEFAE : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIMain _003C_003E4__this;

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
			public HIPAIBMEFAE(int _003C_003E1__state)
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
		private ButtonCustomized m_CloseAdBtn;

		[SerializeField]
		private Vector2 m_BtnAnchorPos;

		private void ELLPAJJJKMM()
		{
		}

		[IteratorStateMachine(typeof(HIPAIBMEFAE))]
		public IEnumerator Initialize()
		{
			return null;
		}

		private void ACKALADCEEK()
		{
		}

		private void CCKLFDOACCH()
		{
		}

		public void UpdateStatus(bool JINEDFFDIAB)
		{
		}

		public void UpdateItemStatus(IList<bool> IMJKHFHEKNF)
		{
		}

		private void ELLPAJJJKMM(int IANGLNDOFGE)
		{
		}

		private void JIPMJFBAECL()
		{
		}

		private void OOFKPCKCANE()
		{
		}
	}
}
