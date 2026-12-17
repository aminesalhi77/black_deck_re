namespace TapjoyUnity.Internal;

[Nullable(0)]
[NullableContext(1)]
public class TapjoySettings : ScriptableObject
{
	[HideInInspector]
	[SerializeField]
	private PlatformSettings androidSettings; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	private IosPlatformSettings iosSettings; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private bool autoConnectEnabled; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private LoggingLevel loggingLevel; //Field offset: 0x2C
	private bool dirty; //Field offset: 0x30

	public PlatformSettings AndroidSettings
	{
		 get { } //Length: 8
	}

	public bool AutoConnectEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public bool Dirty
	{
		 get { } //Length: 68
		 set { } //Length: 48
	}

	public IosPlatformSettings IosSettings
	{
		 get { } //Length: 8
	}

	public LoggingLevel LoggingLevel
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public TapjoySettings() { }

	public PlatformSettings get_AndroidSettings() { }

	public bool get_AutoConnectEnabled() { }

	public bool get_Dirty() { }

	public IosPlatformSettings get_IosSettings() { }

	public LoggingLevel get_LoggingLevel() { }

	public void set_AutoConnectEnabled(bool value) { }

	public void set_Dirty(bool value) { }

	public void set_LoggingLevel(LoggingLevel value) { }

}

