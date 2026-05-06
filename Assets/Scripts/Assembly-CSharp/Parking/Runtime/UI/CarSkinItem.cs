using Framework.ForRuntime.UtilModule;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Parking.Runtime.UI
{
	public class CarSkinItem : GridViewCell<int, BKCMHIPPJBL>
	{
		[SerializeField]
		private TextMeshProUGUI skinName;

		[SerializeField]
		private Image skinPreview;

		[SerializeField]
		private TextMeshProUGUI unlockCondition;

		[SerializeField]
		private GameObject usingTip;

		[SerializeField]
		private ButtonCustomized adBtn;

		public override void UpdateContent(int NOKDOIPKDFP)
		{
		}
	}
}
