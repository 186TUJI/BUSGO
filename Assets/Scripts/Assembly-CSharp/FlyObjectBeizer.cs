using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FlyObjectBeizer : MonoBehaviour
{
	private sealed class NFBGCAOAKLM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FlyObjectBeizer _003C_003E4__this;

		public Action complete;

		private List<Vector3> _003CpointList_003E5__2;

		private int _003CctrPointCount_003E5__3;

		private Vector3 _003CstartPos_003E5__4;

		private Vector3 _003CendPos_003E5__5;

		private float _003Ctime_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public NFBGCAOAKLM(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	private Transform movePoint;

	[SerializeField]
	private Transform startPoint;

	[SerializeField]
	private Transform endPoint;

	[SerializeField]
	public List<Transform> controlPointList;

	[SerializeField]
	public float interval;

	[SerializeField]
	private float originScale;

	[SerializeField]
	private AnimationCurve speedCurve;

	[SerializeField]
	private float targetScale;

	[SerializeField]
	private AnimationCurve scaleCurve;

	public Transform EndPoint
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void Play(Action FINIJHLEJPE = null)
	{
	}

	[IteratorStateMachine(typeof(NFBGCAOAKLM))]
	private IEnumerator MKFEJFEEDND(Action FINIJHLEJPE)
	{
		return null;
	}
}
