using System;
using System.Runtime.CompilerServices;
using AmazonAds;
using Framework.ForRuntime.Pattern;

public class ADBannerMgr : MonoSingleton<ADBannerMgr>
{
	private enum DIKPEMKIAJL
	{
		None = 0,
		Loading = 1,
		Loaded = 2
	}

	private enum HAOIAJHDIBE
	{
		None = 0,
		PrepareToShow = 1,
		Show = 2,
		PrepareToHide = 3,
		Hide = 4,
		PrepareToDestroy = 5,
		Destroy = 6
	}

	private const string NDPGFHBAMHB = "3bcfddfb-4256-4b9e-b74d-cba269235d03";

	private const string INFOBKGKHML = "6c30b577-eacd-4bfd-9677-659ddfc82701";

	private AdNetworkInfo BJEMNLCIMNG;

	private IronSourceBannerSize APNNJFEBJOG;

	private int ADKCMNPHMBM;

	private int GHHPCIKOLCD;

	private string PMJCAIDJHLM;

	private static MMILGLPFBCG MINLDONOFLC;

	private DIKPEMKIAJL CLPDALJMLID;

	private HAOIAJHDIBE GPADLHICFLP;

	private bool CKHEOCHBEKP;

	[CompilerGenerated]
	private static Action JIPMJFBAECL;

	[CompilerGenerated]
	private static Action ACKALADCEEK;

	[CompilerGenerated]
	private static Action JBIKGGNOBGO;

	private bool IDENHELCMNG;

	private const float JOOHGBPODAF = 1f;

	private static int GCLOLNIJOOM;

	private static float DACJOHHABPK;

	private static float MFKMOBMJCGJ;

	public static event Action OnBannerShow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnBannerHide
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnBannerRemove
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void BeginLoad()
	{
	}

	[CompilerGenerated]
	private void PMEIPPAJBID(AdError GMNAHEAEFMG)
	{
	}

	private void KNKEKDIGOLA()
	{
	}

	private void CBAOCKFIMLE(bool FBJCHGDCGHI)
	{
	}

	private void IDDNAONOPMF(AdError GMNAHEAEFMG)
	{
	}

	private void OINMEFPEFNE()
	{
	}

	public void Hide()
	{
	}

	private void PJLOGEILLID(IronSourceError JAOGEMALGHL)
	{
	}

	private void Update()
	{
	}

	public void Show(bool AJAPFEDHANP = false)
	{
	}

	public void Init()
	{
	}

	public void DestroyAD()
	{
	}

	private void DIEKGEILHHC(AdResponse LABKOCNDBCD)
	{
	}

	[CompilerGenerated]
	private void EABDMEMHLKH(AdResponse LABKOCNDBCD)
	{
	}

	private void EMIEPCMLIGE(IronSourceAdInfo GFMFLPMKPKO)
	{
	}
}
