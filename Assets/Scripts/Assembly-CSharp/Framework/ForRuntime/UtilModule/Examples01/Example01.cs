using UnityEngine;
using UnityEngine.Serialization;

namespace Framework.ForRuntime.UtilModule.Examples01
{
	public class Example01 : MonoBehaviour
	{
		[FormerlySerializedAs("m_ScrollView")]
		[SerializeField]
		private ScrollViewCustomized m_ScrollViewCustomized;

		private void Start()
		{
		}
	}
}
