using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

public class PurchasePage : MonoBehaviour
{
	private sealed class IAOHPKJLNPB
	{
		public PurchasePage _003C_003E4__this;

		public Purchase purchase;

		public Action<bool> callback;

		internal void LIKLDCPOJLB(IConsumePurchaseResult result)
		{
		}
	}

	private sealed class HILADLGFFJK
	{
		public PurchasePage _003C_003E4__this;

		public Product product;

		internal void IBPPPMIGHIG(IPurchaseResult result)
		{
		}
	}

	[SerializeField]
	private Button _loadProductsBtn;

	[SerializeField]
	private Button _loadPurchasesBtn;

	[SerializeField]
	private GameObject _productRowPrefab;

	[SerializeField]
	private Transform _productScrollTransform;

	[SerializeField]
	private GameObject _purchaseRowPrefab;

	[SerializeField]
	private Transform _purchaseScrollTransform;

	private LogScroller NBEFPHJPIGL;

	private IList<Product> PFIDEBPAHDC;

	private void OCHHMALNMFN(string BAKFAKPFNKL)
	{
	}

	public void CheckReady()
	{
	}

	[CompilerGenerated]
	private void GHBNBNIEMOI(IPurchasesResult MPNHIIGBHFH)
	{
	}

	private void AHNKPHOCIJL(Purchase HLAMLPBILEO, bool AGCNBPLDBEL)
	{
	}

	public void ToggleShowConsumedClicked(bool ONIKJBCCMMG)
	{
	}

	public void MakePurchase(Product AEMHAAGIPGB)
	{
	}

	public void LoadPurchases()
	{
	}

	[CompilerGenerated]
	private void LIOCMJJLLHK(IIAPReadyResult MPNHIIGBHFH)
	{
	}

	public void ConsumePurchase(Purchase HLAMLPBILEO, Action<bool> OGPNJJIPJNP)
	{
	}

	private void Awake()
	{
	}

	[CompilerGenerated]
	private void JICEKNKEFEA(ICatalogResult MPNHIIGBHFH)
	{
	}

	public void LoadProducts()
	{
	}
}
