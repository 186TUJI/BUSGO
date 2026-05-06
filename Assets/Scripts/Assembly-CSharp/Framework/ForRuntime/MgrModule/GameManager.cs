using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.ForRuntime.Pattern;
using UnityEngine;

namespace Framework.ForRuntime.MgrModule
{
	public class GameManager : MonoSingleton<GameManager>
	{
		private sealed class HOGFIGCLEFK : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameManager _003C_003E4__this;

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
			public HOGFIGCLEFK(int _003C_003E1__state)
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

		[Header("Camera")]
		[SerializeField]
		private Camera m_MainCam;

		[SerializeField]
		private Camera m_UICam;

		private static DateTime GNEMDHOOAOP;

		private static DateTime EAGMKGLDCKA;

		public Camera GetUICam()
		{
			return null;
		}

		protected void OnApplicationFocus(bool FGDNBFFANKA)
		{
		}

		public int GetTargetFrameRate()
		{
			return 0;
		}

		public void AddCameraToStack(Camera BNECICDIFGM)
		{
		}

		private void OnApplicationPause(bool GIMIEBFHNDG)
		{
		}

		public void RemoveCameraFromStack(Camera BNECICDIFGM)
		{
		}

		private void AGCMBCLPFNP()
		{
		}

		private void BPOMIFPKECD()
		{
		}

		[IteratorStateMachine(typeof(HOGFIGCLEFK))]
		public IEnumerator Initialize()
		{
			return null;
		}

		protected void OnApplicationQuit()
		{
		}

		public void InsertCameraToStack(int JMBPLOGGMOL, Camera BNECICDIFGM)
		{
		}

		public Camera GetMainCam()
		{
			return null;
		}
	}
}
