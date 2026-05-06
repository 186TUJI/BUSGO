using System;
using System.Collections.Generic;

namespace IapVerification
{
	[Serializable]
	public class IapVerifySaveData
	{
		public int version;

		public bool isCheatUser;

		public List<IapTransactionData> transactionList;
	}
}
