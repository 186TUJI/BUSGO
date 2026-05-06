using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CarJam.Util;
using Framework.ForRuntime.UIModule;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UIReward : UIBase
	{
		private sealed class OAMJICMFLFB
		{
			public string from;
		}

		private sealed class IFMILPBPDCA
		{
			public int num;

			public OAMJICMFLFB CS_0024_003C_003E8__locals1;

			internal void LODIOOHLIME()
			{
			}

			internal void NEPCJPPJBPP()
			{
			}

			internal void CCGJPBIJMJE()
			{
			}
		}

		private sealed class OGJFNMEOOBI
		{
			public FOHBNEHMGLO fly;

			public bool receiveAni;

			public JIBJGPNBBBI receiveBtn;

			public bool sound;

			public Action endAction;

			internal void GJMONLOFKGP()
			{
			}
		}

		private sealed class CBHDNFLMEDL : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string from;

			public UIReward _003C_003E4__this;

			private OAMJICMFLFB _003C_003E8__1;

			private int _003CpropSum_003E5__2;

			private int _003CflyPropFirstIdx_003E5__3;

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
			public CBHDNFLMEDL(int _003C_003E1__state)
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
		private List<Transform> flyRoot;

		[SerializeField]
		private GameObject singlePropRef;

		[SerializeField]
		private List<MyList<Transform>> pos;

		[SerializeField]
		private ButtonCustomized m_CloseBtn;

		protected List<FOHBNEHMGLO> KPHOIIABEIN;

		private const string NJAOGOOHNOO = "ManyProp_Close11";

		private KIKJKIGCIJO FPCPHGBBPEE;

		private int[] CIJJJOALKIH;

		private int JICFNCGMNAJ;

		private const float HKMMMJGIMFF = 1f;

		private const float OLCIBFIINNB = 0.15f;

		private readonly Vector2 OPPPPPGBGBA;

		private readonly Vector2 FALHABEMLHI;

		private readonly Vector3 DPKECLAFIOC;

		private readonly Vector3 AKMNPEMFGLP;

		protected override string POAAJHEILDI => null;

		protected override string FOGBCCAOOCI => null;

		protected override void EKCJGCMMDMM()
		{
		}

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		[IteratorStateMachine(typeof(CBHDNFLMEDL))]
		private IEnumerator HPFONAFDNDP(string HAOKEBLIOAN)
		{
			return null;
		}

		protected override void ELGPHPCMFDM()
		{
		}

		private void JNPELEEKKHB(FOHBNEHMGLO OJHJONDMICG, JIBJGPNBBBI BDLHNCJMHBC, bool PHEFMJOBCKP, bool GOBNCLBEECA, Action PGEBFICKHCA)
		{
		}

		protected override void CIHHHPIIBKK()
		{
		}

		private void OAFOLKPALOB()
		{
		}
	}
}
