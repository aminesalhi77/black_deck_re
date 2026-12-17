//Type is in global namespace

[CreateAssetMenu(fileName = "PlayFabSharedSettings", menuName = "PlayFab/CreateSharedSettings", order = 1)]
[Nullable(0)]
[NullableContext(1)]
public class PlayFabSharedSettings : ScriptableObject
{
	public string TitleId; //Field offset: 0x18
	internal string VerticalName; //Field offset: 0x20
	public string ProductionEnvironmentUrl; //Field offset: 0x28
	public WebRequestType RequestType; //Field offset: 0x30
	public bool DisableDeviceInfo; //Field offset: 0x34
	public bool DisableFocusTimeCollection; //Field offset: 0x35
	public int RequestTimeout; //Field offset: 0x38
	public bool RequestKeepAlive; //Field offset: 0x3C
	public PlayFabLogLevel LogLevel; //Field offset: 0x40
	public string LoggerHost; //Field offset: 0x48
	public int LoggerPort; //Field offset: 0x50
	public bool EnableRealTimeLogging; //Field offset: 0x54
	public int LogCapLimit; //Field offset: 0x58

	public PlayFabSharedSettings() { }

}

