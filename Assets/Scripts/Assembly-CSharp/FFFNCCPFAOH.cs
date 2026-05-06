using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine.Events;

public class FFFNCCPFAOH
{
	private sealed class ODHAEKJNDCN
	{
		public WebRequest webRequest;

		public FFFNCCPFAOH _003C_003E4__this;

		public WebResponse webResponse;

		public Stream respStream;

		public FileStream fileStream;

		public CancellationToken token;

		public string errorMsg;

		internal void DJPAHGCJEAA()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct EMKMOIDNEBE : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FFFNCCPFAOH _003C_003E4__this;

		private ODHAEKJNDCN _003C_003E8__1;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int GLNHEPPPLFH = 81920;

	private const int LAJNFEOGPIG = 128;

	private const int KJKDGNKNCMN = 5000;

	private readonly int ICFDOLDIOJM;

	private readonly int MFJCAMEEKGA;

	private readonly byte[] BJLONHAKFKD;

	private CancellationTokenSource OKKDNBNCHIA;

	private bool FCCMFPLDMBE;

	private string BMEAIALPLNG;

	private string MAPNHLADOCO;

	private UnityAction<bool, string> NFIGPGJJMNB;

	[CompilerGenerated]
	private long _003CFAJLPELJAIE_003Ek__BackingField;

	[CompilerGenerated]
	private long _003CMEHAIANDAHD_003Ek__BackingField;

	[CompilerGenerated]
	private bool _003CGDHLCGFKCNM_003Ek__BackingField;

	[CompilerGenerated]
	private bool _003CDICGGDMOPCA_003Ek__BackingField;

	public long EHMEOHJMDLI
	{
		[CompilerGenerated]
		get
		{
			return 0L;
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public long KPAMDLIAACC
	{
		[CompilerGenerated]
		get
		{
			return 0L;
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public bool FJIDNCOACBP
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

	public bool LIPPEJGCIAD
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

	public void JAPOBJGEINK(UnityAction<bool, string> JHEEJNJCENH)
	{
	}

	public void GKMKNKIAMLG()
	{
	}

	[AsyncStateMachine(typeof(EMKMOIDNEBE))]
	public void CJLJKHBOCMJ()
	{
	}

	public FFFNCCPFAOH(int NAJNHEIBIOC, int MDOOPCOOKLM = 1024)
	{
	}

	public void DPHKLHFCFIH()
	{
	}

	public FFFNCCPFAOH AEDCACJOFOK(string CMMDHMPGAGI, string IGLIKGKJCGN, UnityAction<bool, string> MCPLEILKAHH)
	{
		return null;
	}
}
