using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.ForRuntime.Pattern
{
	public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
	{
		private static T FIPDGKENLNN;

		[CompilerGenerated]
		private GameObject _003CNAMILCJOPGB_003Ek__BackingField;

		private Transform EEOPLBHMMFI;

		private RectTransform ONOALGJANNO;

		[CompilerGenerated]
		private bool _003CHBFMKBLNPAH_003Ek__BackingField;

		public static T Instance => null;

		public static bool HasInstance => false;

		public GameObject GameObj
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public Transform Trans => null;

		public RectTransform RectTrans => null;

		protected bool CLBBMGBJJKD
		{
			[CompilerGenerated]
			get
			{
				return false;
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void Awake()
		{
		}

		public void DestroySelf()
		{
		}
	}
}
