using System;
using UnityEngine;

public class AdvertisingIdPluginCallback : AndroidJavaProxy
{
	private Action<string> mCallback;

	public AdvertisingIdPluginCallback(Action<string> callback)
		: base((string)null)
	{
	}

	public void onResult(string adid)
	{
	}
}
