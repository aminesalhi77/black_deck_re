namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class DeviceInfo
{
	public float BatteryLevel; //Field offset: 0x10
	public string BatteryStatus; //Field offset: 0x18
	public string DeviceModel; //Field offset: 0x20
	public string DeviceName; //Field offset: 0x28
	public string DeviceType; //Field offset: 0x30
	public int GraphicsMemorySize; //Field offset: 0x38
	public int ProcessorCount; //Field offset: 0x3C
	public int ProcessorFrequency; //Field offset: 0x40
	public string ProcessorType; //Field offset: 0x48
	public string OperatingSystem; //Field offset: 0x50
	public int SystemMemorySize; //Field offset: 0x58
	public int ScreenWidth; //Field offset: 0x5C
	public int ScreenHeight; //Field offset: 0x60
	public int ScreenDpi; //Field offset: 0x64

	public DeviceInfo() { }

}

