using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class CoinLab : MonoBehaviour
	{
		private sealed class EHHMJKPDLGE : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public bool add;

			public int count;

			public CoinLab _003C_003E4__this;

			public string from;

			private int _003Corigin_003E5__2;

			private float _003Ctime_003E5__3;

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
			public EHHMJKPDLGE(int _003C_003E1__state)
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
		private ButtonCustomized button;

		[SerializeField]
		private TextMeshProUGUI coinNum;

		[SerializeField]
		private Transform coinIconTrans;

		[SerializeField]
		private Animation receiveAni;

		[SerializeField]
		private GameObject receiveEff;

		[SerializeField]
		private Image add;

		private string MGLGJJLMCAP;

		private int OPPNJHICIBM;

		private Canvas JOLNCPACIGJ;

		private const float IIMNAHGMGOP = 0.9f;

		private WaitForSeconds ECLFEEGIBBB;

		private Coroutine MCCAPDOMIOB;

		public Transform CoinIconTrans => null;

		public bool Interactable => false;

		public void Init(string HAOKEBLIOAN)
		{
		}

		public void SetIsOn(bool JGJEONPEHKC)
		{
		}

		public void ChangeCoin(bool ELOINNAFBPF, int PKDOOGGCBLE, string HAOKEBLIOAN)
		{
		}

		public void RefreshCoin()
		{
		}

		private void PANLBJJJHKK(HIOHBFIPBMA CNHHGNDMPDN)
		{
		}

		private void LALJMEJDIKG()
		{
		}

		public void ShowReceiveEff(bool ACCEEJJOBPP)
		{
		}

		public void DestroyCanvas()
		{
		}

		public void PlayReceiveAni()
		{
		}

		[IteratorStateMachine(typeof(EHHMJKPDLGE))]
		private IEnumerator CAAGFGNMIJD(bool ELOINNAFBPF, int OPGBCAHKMJB, string HAOKEBLIOAN)
		{
			return null;
		}

		public void AddCanvas()
		{
		}
	}
}
