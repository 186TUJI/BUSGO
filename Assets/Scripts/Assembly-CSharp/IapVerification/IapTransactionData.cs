using System;
using UnityEngine.Serialization;

namespace IapVerification
{
	[Serializable]
	public class IapTransactionData
	{
		public string purchaseId;

		public string transactionId;

		[FormerlySerializedAs("orderID")]
		public string orderId;

		public string purchaseToken;

		public bool isSubscribe;
	}
}
