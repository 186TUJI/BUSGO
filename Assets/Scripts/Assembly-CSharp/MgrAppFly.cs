using System.Collections.Generic;
using AppsFlyerSDK;
using Framework.ForRuntime.Pattern;
using UnityEngine.Scripting;

public class MgrAppFly : MonoSingleton<MgrAppFly>, IAppsFlyerConversionData
{
	private const string DEV_KEY_S = "ZBM6NsaBnRVq5qop6PgEkF";

	private const string APP_ID_S = null;

	private const string LOCAL_ID_KEY_S = "Key_afuid";

	private string savedConversionData;

	private const string LOCAL_CONVERSION_DATA_KEY_S = "Key_cvtdt";

	private string prevErrorMsg;

	private const string LOCAL_CONVERSION_FAILED_KEY_S = "key_error_registered";

	private readonly Dictionary<string, string> purchaseEvent;

	public void InitSDK()
	{
	}

	public void StartSDK()
	{
	}

	public bool TryGetAppsflyerUid(out string InOutUid)
	{
		InOutUid = null;
		return false;
	}

	public bool TryGetConversionData(out string InOutData)
	{
		InOutData = null;
		return false;
	}

	[Preserve]
	public void onAppOpenAttribution(string InAttributionData)
	{
	}

	[Preserve]
	public void onAppOpenAttributionFailure(string InError)
	{
	}

	[Preserve]
	public void onConversionDataSuccess(string InConversionData)
	{
	}

	[Preserve]
	public void onConversionDataFail(string InError)
	{
	}

	public void TrackIAPData(string id, string currency, string price)
	{
	}
}
