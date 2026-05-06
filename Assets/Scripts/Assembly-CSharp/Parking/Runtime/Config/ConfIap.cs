using System;
using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Config
{
	[Serializable]
	public class ConfIap : ScriptableObject
	{
		public List<ProductInfo> consumableIdList;

		public List<ProductInfo> nonConsumableIdList;

		public List<ProductInfo> subscriptionIdList;

		private Dictionary<OFDHPLKLNNI, ProductInfo> typeProductDic;

		private Dictionary<string, ProductInfo> idProductDic;

		public ProductInfo OAHFCLKFHKM(OFDHPLKLNNI EIHACMECPOF)
		{
			return null;
		}

		public void DBIDLNLACHF()
		{
		}

		public bool OAHFCLKFHKM(string AFLKPLEPCEI, out ProductInfo IOCAPKIFHAM)
		{
			IOCAPKIFHAM = null;
			return false;
		}
	}
}
