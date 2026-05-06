using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.ForRuntime.PoolModule
{
	public abstract class GameObjPoolBase : MonoBehaviour
	{
		protected MCENALCCKBM NACDNEAACBK;

		[CompilerGenerated]
		private GameObject _003CNAMILCJOPGB_003Ek__BackingField;

		[CompilerGenerated]
		private Transform _003CMEGICFLOMMN_003Ek__BackingField;

		[CompilerGenerated]
		private bool _003CFKKGDGHFHID_003Ek__BackingField;

		public GameObject GameObj
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			protected set
			{
			}
		}

		public Transform Trans
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			protected set
			{
			}
		}

		public bool IsInUse
		{
			[CompilerGenerated]
			get
			{
				return false;
			}
			[CompilerGenerated]
			protected set
			{
			}
		}

		public void Release()
		{
		}

		public void SetParentAndLocalPosRotation(Transform HJJANPINAEP, Vector3 OCKKHBCIAMJ, Quaternion OEMLNNGGHEF)
		{
		}

		public void CallInitByPoolMgr(MCENALCCKBM FGDOCMPGPJK)
		{
		}

		public void SetParentAndLocalPos(Transform HJJANPINAEP, Vector3 OCKKHBCIAMJ)
		{
		}

		protected virtual void FGDFNCNEEFG()
		{
		}

		public void DelayRelease(float HABEHPDPFDC)
		{
		}

		protected virtual void KBHHOGGBECO()
		{
		}

		public void CallReleaseByPoolMgr()
		{
		}

		public void SetParentAndPos(Transform HJJANPINAEP, Vector3 DFGNGHPBHEF)
		{
		}

		public void SetParent(Transform HJJANPINAEP, bool JCJGMAJDAGF = false)
		{
		}

		public void CallGetByPoolMgr()
		{
		}

		public void SetParentAndPosRotation(Transform HJJANPINAEP, Vector3 DFGNGHPBHEF, Quaternion FABFMDLGALB)
		{
		}

		protected virtual void OKBDMEOCOLC()
		{
		}
	}
}
