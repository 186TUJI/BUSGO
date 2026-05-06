using System;

namespace Parking.Runtime.Config
{
	[Serializable]
	public class InfoNotif
	{
		public string id;

		public string title;

		public string msg;

		public string head_emoji;

		public string tail_emoji;

		public string small_icon;

		public string large_icon;

		public PDABAPHNPLK localizationId;
	}
}
