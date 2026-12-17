using System;
using UnityEngine;

namespace TapjoyUnity.Internal;

[Serializable]
public class PlatformSettings
{
	[SerializeField]
	private string sdkKey;

	[SerializeField]
	private bool disableAdvertisingId;

	protected bool dirty;

	public string SdkKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool DisableAdvertisingId
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool Valid => false;

	public bool Dirty
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}
