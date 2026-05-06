using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace Parking.Runtime.Game
{
	public class HelicopterEntity : MoveEntity
	{
		private sealed class BLHAKOHJPHL : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public HelicopterEntity _003C_003E4__this;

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
			public BLHAKOHJPHL(int _003C_003E1__state)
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

		private sealed class FIIGHFBKCHI : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public HelicopterEntity _003C_003E4__this;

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
			public FIIGHFBKCHI(int _003C_003E1__state)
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

		private static readonly int JBKACOMONFL;

		private static readonly int LPOLBJPOPMA;

		[SerializeField]
		private Animator m_Anim;

		[SerializeField]
		private Transform m_MountTrans;

		private SceneAnimData PLHJMPDOMME;

		private Vector3 GOPCLBKPPNP;

		private HCGDKGLBLJA ADPBHEKDABK;

		private UnityAction<VehicleEntity> AKMHEPKGLOO;

		private VehicleEntity EOCFMKIMPBE;

		private Transform BBEPLBACLMM;

		private Transform CPDCKICOPKA;

		private Vector3 CKLKNFFMCFC;

		[IteratorStateMachine(typeof(FIIGHFBKCHI))]
		private IEnumerator KDPBLKAPHIC()
		{
			return null;
		}

		[IteratorStateMachine(typeof(BLHAKOHJPHL))]
		private IEnumerator GGHDAPDNGCI()
		{
			return null;
		}

		public void Initialize(SceneAnimData BOAECMPDGPN, Vector3 IMDMCDDJAJJ)
		{
		}

		public void StartMove(UnityAction<VehicleEntity> ILIEPBEDNFD, VehicleEntity AJJLCIHBEBO, Transform MGJBOHAMEBN, Transform LFLMHNBPLPP)
		{
		}

		protected override void EHDKPDIICEA(float HIDJPEINKJB)
		{
		}

		protected override void KBHHOGGBECO()
		{
		}

		protected override void EJABDIBPNDF()
		{
		}

		protected override void OKBDMEOCOLC()
		{
		}

		protected override void LIHGNEGOOCJ(float OBNCOIHFOKM)
		{
		}

		protected override void CFLBIDLANMA(int CHBKGAADGBO, int MCOANMJICAE)
		{
		}
	}
}
