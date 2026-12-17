namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabDataGatherer
{
	public string ProductName; //Field offset: 0x10
	public string ProductBundle; //Field offset: 0x18
	public string Version; //Field offset: 0x20
	public string Company; //Field offset: 0x28
	public RuntimePlatform Platform; //Field offset: 0x30
	public bool GraphicsMultiThreaded; //Field offset: 0x34
	public GraphicsDeviceType GraphicsType; //Field offset: 0x38
	public string DataPath; //Field offset: 0x40
	public string PersistentDataPath; //Field offset: 0x48
	public string StreamingAssetsPath; //Field offset: 0x50
	public int TargetFrameRate; //Field offset: 0x58
	public string UnityVersion; //Field offset: 0x60
	public bool RunInBackground; //Field offset: 0x68
	public string DeviceModel; //Field offset: 0x70
	public DeviceType DeviceType; //Field offset: 0x78
	public string DeviceUniqueId; //Field offset: 0x80
	public string OperatingSystem; //Field offset: 0x88
	public int GraphicsDeviceId; //Field offset: 0x90
	public string GraphicsDeviceName; //Field offset: 0x98
	public int GraphicsMemorySize; //Field offset: 0xA0
	public int GraphicsShaderLevel; //Field offset: 0xA4
	public int SystemMemorySize; //Field offset: 0xA8
	public int ProcessorCount; //Field offset: 0xAC
	public int ProcessorFrequency; //Field offset: 0xB0
	public string ProcessorType; //Field offset: 0xB8
	public bool SupportsAccelerometer; //Field offset: 0xC0
	public bool SupportsGyroscope; //Field offset: 0xC1
	public bool SupportsLocationService; //Field offset: 0xC2

	public PlayFabDataGatherer() { }

	public string GenerateReport() { }

}

