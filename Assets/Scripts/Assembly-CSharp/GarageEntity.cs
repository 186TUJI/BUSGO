using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Parking.Runtime.Game;
using TMPro;
using UnityEngine;

public class GarageEntity : CollisionProxy
{
	private sealed class CDKKNNBLICE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GarageEntity _003C_003E4__this;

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
		public CDKKNNBLICE(int _003C_003E1__state)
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
	private Transform m_BornTrans;

	[SerializeField]
	private Transform m_ExitTrans;

	[Header("Text")]
	[SerializeField]
	private TextMeshPro m_CountText;

	[Header("Gate")]
	[SerializeField]
	private Transform gate;

	[SerializeField]
	private AnimationCurve openCurve;

	[SerializeField]
	private AnimationCurve closeCurve;

	[SerializeField]
	private float openTime;

	[SerializeField]
	private float closeTime;

	private readonly Vector3 MOMBPHCIEIK;

	private bool MOJDIADCLDO;

	private bool FAHIOOMANHP;

	private TweenerCore<Quaternion, Vector3, QuaternionOptions> PMHLOBMNOGN;

	private TweenerCore<Quaternion, Vector3, QuaternionOptions> CFAOMPAGPKE;

	private Coroutine BDDFDNNJFEP;

	private SceneAnimData PLHJMPDOMME;

	private GarageData OMNHNDPCEEG;

	private List<VehicleData> DCOGKPBLANG;

	private int EJEDEMHCEAA;

	private int ICIHHLLADGO;

	private float CLNHBELILFB;

	private static readonly StringBuilder PBDDNLLFOGJ;

	private static readonly Stack<int> LGPHEHANDCO;

	public void Initialize(VehicleManager MCDLCLDPHGI, SceneAnimData BOAECMPDGPN, GarageData NBLFMONCEJN, float OLJGCDFECIM, int ODFJEACGEDC, Dictionary<int, int> JCEADPBKMLI = null)
	{
	}

	private void BJJLKKILKJF()
	{
	}

	private void DJAGIPECJEL(VehicleData CBPHGKCNBCF, float CFNFEICNPMC)
	{
	}

	private void LFLAILHNNCL()
	{
	}

	private StringBuilder BCKOFJEJNHF(int KEGONGOPLGP)
	{
		return null;
	}

	[IteratorStateMachine(typeof(CDKKNNBLICE))]
	private IEnumerator FHGMLFNEGHJ()
	{
		return null;
	}

	public void CheckExitIsBlocked()
	{
	}
}
