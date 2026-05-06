using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Parking.Runtime.UI;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Framework.ForRuntime.UIModule
{
	public class UIBg : MonoBehaviour, LKPOHIMOGKH
	{
		private sealed class LFOOPDPGCHH : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIBg _003C_003E4__this;

			private AsyncOperationHandle<GameObject> _003Chandle_003E5__2;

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
			public LFOOPDPGCHH(int _003C_003E1__state)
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

		private Transform EEOPLBHMMFI;

		private CanvasGroup DPJLEAAMLBL;

		private bool NCLMKHMBNME;

		private IHomeBg EBEMKLFPOID;

		private void MNFLOIBMKKG()
		{
		}

		private void Awake()
		{
		}

		public void SetActive(bool KPADPNPLLIE)
		{
		}

		[IteratorStateMachine(typeof(LFOOPDPGCHH))]
		public IEnumerator Initialize()
		{
			return null;
		}

		private void NGEFLHJKCKF(RectTransform HBOMAGLJCED)
		{
		}
	}
}
