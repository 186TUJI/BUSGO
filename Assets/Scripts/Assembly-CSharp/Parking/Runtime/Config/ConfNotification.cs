using System.Collections.Generic;
using UnityEngine;

namespace Parking.Runtime.Config
{
	public class ConfNotification : ScriptableObject
	{
		public List<InfoNotif> daily_notifs;

		public List<InfoNotif> rank_notifs;
	}
}
