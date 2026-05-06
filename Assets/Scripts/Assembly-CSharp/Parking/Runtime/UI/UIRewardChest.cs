using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class UIRewardChest : UIReward
	{
		private sealed class GBMKLCFLGKC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UIRewardChest _003C_003E4__this;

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
			public GBMKLCFLGKC(int _003C_003E1__state)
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
		private Image[] chest;

		private SpriteAtlas FGBGPKDHLEI;

		private PFCEDOMCBLC ADGHIGLKMBH;

		protected override string POAAJHEILDI => null;

		[IteratorStateMachine(typeof(GBMKLCFLGKC))]
		protected override IEnumerator LAJFMKCDEHM(object CJMPBLOHDDN)
		{
			return null;
		}

		protected override void CGIAGMKBHMG(object CJMPBLOHDDN)
		{
		}

		[CompilerGenerated]
		private void NLPKJJHHCIN(SpriteAtlas PGJOMNFLOFP)
		{
		}
	}
}
