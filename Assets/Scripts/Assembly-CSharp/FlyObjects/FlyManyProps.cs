using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlyObjects
{
	public class FlyManyProps : MonoBehaviour, DGNHNBODFOO
	{
		private class LPBIMIODPMH
		{
			private sealed class PLJIOKNHBOK
			{
				public LPBIMIODPMH _003C_003E4__this;

				public bool InReceiveAni;

				public JIBJGPNBBBI InReceiveBtn;

				public Action InEndAction;

				internal void GJMONLOFKGP()
				{
				}
			}

			public readonly Animation DJEIOMCKELK;

			public readonly TextMeshProUGUI MMCHKMFAIGN;

			private readonly FlyObjectBeizer PFDIHJPPIEA;

			private readonly GameObject OOMCFLPBHKB;

			private readonly Image JDGKCNKFBHD;

			private readonly CanvasGroup JMLKBCOOPDC;

			public LPBIMIODPMH(Transform CCCOBNFFLOM)
			{
			}

			public void DPHKLHFCFIH(int KEGONGOPLGP)
			{
			}

			public void JNPELEEKKHB(Transform FMNOMPKJNGA, JIBJGPNBBBI IKIOPIMIAME, bool MDADOPFNJJC, Action MHICKBNFIPA)
			{
			}
		}

		private sealed class OBAJEFDMIMC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public FlyManyProps _003C_003E4__this;

			public Action endAction;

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
			public OBAJEFDMIMC(int _003C_003E1__state)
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
		private ButtonCustomized bg;

		[SerializeField]
		private CanvasGroup coinGo;

		[SerializeField]
		private TextMeshProUGUI coinNum;

		[SerializeField]
		private TextMeshProUGUI tapToContinue;

		[SerializeField]
		private Transform sortCarGo;

		[SerializeField]
		private Transform sortPassengerGo;

		[SerializeField]
		private Transform helicopterGo;

		[SerializeField]
		private Animation ani;

		private LPBIMIODPMH NOPECFBEHHL;

		private LPBIMIODPMH EDGHKHDHLDJ;

		private LPBIMIODPMH CDIGHMIOPLG;

		private Vector3 PAALELKGOIC;

		private Vector3 MGAIEHEJGDL;

		private int PKDOOGGCBLE;

		private int CFFBNMEMGGK;

		private int EIBHNGJHFGD;

		private int LBKDMGBHAEJ;

		private Action GDLLHHOKBLE;

		[CompilerGenerated]
		private BHAGNIIKLCO _003CIOEDGABHKBN_003Ek__BackingField;

		public GameObject GameObj => null;

		public BHAGNIIKLCO Language
		{
			[CompilerGenerated]
			get
			{
				return default(BHAGNIIKLCO);
			}
			[CompilerGenerated]
			set
			{
			}
		}

		[CompilerGenerated]
		private void EOGNIHOEBPI()
		{
		}

		private void GNOBABFNDLF()
		{
		}

		public void Show(int JJBNANBNKBM, int BKEDMJLNIKE, int ADOJGPHBOCI, int KJNFJJGHCKI, Action FFGBLCOPHGN = null)
		{
		}

		public void Init()
		{
		}

		[IteratorStateMachine(typeof(OBAJEFDMIMC))]
		private IEnumerator HPFONAFDNDP(Action PGEBFICKHCA = null)
		{
			return null;
		}

		public void OnLocalizationUpdated(DFKKCPCBEKM MCDLCLDPHGI)
		{
		}

		[CompilerGenerated]
		private void HBGPHKGOFHJ()
		{
		}

		[CompilerGenerated]
		private void PEELNAAEEEH()
		{
		}
	}
}
