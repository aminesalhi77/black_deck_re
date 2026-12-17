using UnityEngine;

namespace TapjoyUnity.Internal;

public class TapjoySettings : ScriptableObject
{
	[HideInInspector]
	[SerializeField]
	private PlatformSettings androidSettings;

	[HideInInspector]
	[SerializeField]
	private IosPlatformSettings iosSettings;

	[SerializeField]
	[HideInInspector]
	private bool autoConnectEnabled;

	[SerializeField]
	[HideInInspector]
	private LoggingLevel loggingLevel;

	private bool dirty;

	public PlatformSettings AndroidSettings => null;

	public IosPlatformSettings IosSettings => null;

	public bool AutoConnectEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public LoggingLevel LoggingLevel
	{
		get
		{
			return LoggingLevel.Error;
		}
		set
		{
		}
	}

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
