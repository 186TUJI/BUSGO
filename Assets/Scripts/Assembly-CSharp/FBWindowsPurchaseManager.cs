using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

public class FBWindowsPurchaseManager : MonoBehaviour
{
	private sealed class HKJAGAFBCLL
	{
		public Product item;

		public FBWindowsPurchaseManager _003C_003E4__this;

		internal void DJJMBOECHIC()
		{
		}
	}

	private sealed class IFMFKFCKBPP
	{
		public Purchase item;

		public FBWindowsPurchaseManager _003C_003E4__this;

		public FacebookDelegate<IConsumePurchaseResult> _003C_003E9__1;

		internal void KNEAPFLPOFL(IConsumePurchaseResult consumeResult)
		{
		}

		internal void JJBHPACIJGC()
		{
		}
	}

	private sealed class ONINEIGBEAM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string url;

		public RawImage itemImage;

		private Texture2D _003CUserPicture_003E5__2;

		private WWW _003Cwww_003E5__3;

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
		public ONINEIGBEAM(int _003C_003E1__state)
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

	public FBWindowsLogsManager Logger;

	public GameObject ProductGameObject;

	public Transform CatalogPanelTarnsform;

	public Transform PurchasesPanelTarnsform;

	private void JFLJIFCGMGH(IPurchasesResult MPNHIIGBHFH)
	{
	}

	private void AACKLCKEMIL(IPurchaseResult MPNHIIGBHFH)
	{
	}

	private void HEILHJKFOPJ(ICatalogResult MPNHIIGBHFH)
	{
	}

	[IteratorStateMachine(typeof(ONINEIGBEAM))]
	private IEnumerator BPGCKFHCHFF(string BMEAIALPLNG, RawImage ALMBOOCKLMJ)
	{
		return null;
	}

	public void GetCatalogButton()
	{
	}

	public void GetPurchases()
	{
	}
}
