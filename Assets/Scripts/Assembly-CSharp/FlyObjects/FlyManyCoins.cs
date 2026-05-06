using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Parking.Runtime.UI;
using TMPro;
using UnityEngine;

namespace FlyObjects
{
	public class FlyManyCoins : MonoBehaviour
	{
		private class GKDOGDKKCLB
		{
			[CompilerGenerated]
			private readonly int _003CLBBHAGMKMCA_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Animation _003CBBGNPAPGOLM_003Ek__BackingField;

			[CompilerGenerated]
			private readonly GameObject _003CBLMOGMEDIIC_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Animation _003CFFJBHBIBLMD_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Animation _003CKGGGMLFHJGH_003Ek__BackingField;

			[CompilerGenerated]
			private readonly FlyObjectBeizer _003CDMFOIFGFHHI_003Ek__BackingField;

			public int OEIJNIANOGE
			{
				[CompilerGenerated]
				get
				{
					return 0;
				}
			}

			public Animation DLBCOCLHLGG
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public GameObject PKDOOGGCBLE
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public Animation DPPNANHONDF
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public Animation GPJNBBJLMDP
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public FlyObjectBeizer PFDIHJPPIEA
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public GKDOGDKKCLB(Transform FIKPFJGEDPB, int IOEMMJFDHEB)
			{
			}
		}

		private sealed class MMHHEKBODCJ
		{
			public FlyManyCoins _003C_003E4__this;

			public CoinLab coinLab;

			public bool coinLabOn;

			public bool coinLabAdd;

			public GKDOGDKKCLB flyCoin0;

			public int addCoin;

			public string from;

			public Action _003C_003E9__3;

			internal void NEPCJPPJBPP()
			{
			}

			internal void LODIOOHLIME()
			{
			}

			internal void CCGJPBIJMJE()
			{
			}

			internal void HPLADNPPKNJ()
			{
			}
		}

		private sealed class ICIAGGKEKDP
		{
			public GKDOGDKKCLB flyCoin;

			public MMHHEKBODCJ CS_0024_003C_003E8__locals1;

			public Action _003C_003E9__5;

			internal void CFGMGKCBBKL()
			{
			}

			internal void DNNMJNPDGKP()
			{
			}
		}

		private sealed class MENGIGIEDEJ : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FlyManyCoins _003C_003E4__this;

			public bool coinLabAdd;

			public int addCoin;

			public string from;

			private MMHHEKBODCJ _003C_003E8__1;

			public Action endAction;

			private int _003Ci_003E5__2;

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
			public MENGIGIEDEJ(int _003C_003E1__state)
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
		private List<Transform> coins;

		[SerializeField]
		private TextMeshProUGUI numText;

		[SerializeField]
		private Animator numAni;

		private List<GKDOGDKKCLB> OLCMPCPFHAI;

		private WaitForSeconds EGFCFCMEJFA;

		private WaitForSeconds BIPKKLMMHED;

		public void FlyCoins(Vector2 FOEJHKKBMII, int BAKLBOKHFKG, string HAOKEBLIOAN, Action PGEBFICKHCA = null, bool OMLDNOIMHIH = true)
		{
		}

		public void FlyCoins(int BAKLBOKHFKG, string HAOKEBLIOAN, Action PGEBFICKHCA = null)
		{
		}

		private void Awake()
		{
		}

		public void UseCoin(int OPGBCAHKMJB)
		{
		}

		[IteratorStateMachine(typeof(MENGIGIEDEJ))]
		private IEnumerator HPFONAFDNDP(int BAKLBOKHFKG, string HAOKEBLIOAN, Action PGEBFICKHCA = null, bool OMLDNOIMHIH = true)
		{
			return null;
		}
	}
}
