namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class Device : ISentryJsonSerializable, ICloneable<Device>, IUpdatable<Device>, IUpdatable
{
	[CompilerGenerated]
	private TimeZoneInfo <Timezone>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Manufacturer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Brand>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Family>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Model>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <ModelId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Architecture>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Nullable<Single> <BatteryLevel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<Boolean> <IsCharging>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Nullable<Boolean> <IsOnline>k__BackingField; //Field offset: 0x5A
	[CompilerGenerated]
	private Nullable<DeviceOrientation> <Orientation>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private Nullable<Boolean> <Simulator>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private Nullable<Int64> <MemorySize>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<Int64> <FreeMemory>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Nullable<Int64> <UsableMemory>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Nullable<Boolean> <LowMemory>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Nullable<Int64> <StorageSize>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Nullable<Int64> <FreeStorage>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Nullable<Int64> <ExternalStorageSize>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private Nullable<Int64> <ExternalFreeStorage>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private string <ScreenResolution>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private Nullable<Single> <ScreenDensity>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private Nullable<Int32> <ScreenDpi>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <BootTime>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private Nullable<Int32> <ProcessorCount>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private string <CpuDescription>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private Nullable<Single> <ProcessorFrequency>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private string <DeviceType>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private string <BatteryStatus>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private string <DeviceUniqueIdentifier>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsVibration>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsAccelerometer>k__BackingField; //Field offset: 0x142
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsGyroscope>k__BackingField; //Field offset: 0x144
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsAudio>k__BackingField; //Field offset: 0x146
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsLocationService>k__BackingField; //Field offset: 0x148

	public string Architecture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Single> BatteryLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string BatteryStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Nullable<DateTimeOffset> BootTime
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		 set { } //Length: 24
	}

	public string Brand
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string CpuDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public string DeviceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public string DeviceUniqueIdentifier
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Nullable<Int64> ExternalFreeStorage
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> ExternalStorageSize
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Family
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> FreeMemory
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> FreeStorage
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> IsCharging
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> IsOnline
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> LowMemory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Manufacturer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> MemorySize
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Model
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ModelId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<DeviceOrientation> Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> ProcessorCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Single> ProcessorFrequency
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Single> ScreenDensity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> ScreenDpi
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ScreenResolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> Simulator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> StorageSize
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsAccelerometer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsAudio
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsGyroscope
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsLocationService
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsVibration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public TimeZoneInfo Timezone
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int64> UsableMemory
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Device() { }

	[NullableContext(1)]
	public static Device FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Architecture() { }

	[CompilerGenerated]
	public Nullable<Single> get_BatteryLevel() { }

	[CompilerGenerated]
	public string get_BatteryStatus() { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_BootTime() { }

	[CompilerGenerated]
	public string get_Brand() { }

	[CompilerGenerated]
	public string get_CpuDescription() { }

	[CompilerGenerated]
	public string get_DeviceType() { }

	[CompilerGenerated]
	public string get_DeviceUniqueIdentifier() { }

	[CompilerGenerated]
	public Nullable<Int64> get_ExternalFreeStorage() { }

	[CompilerGenerated]
	public Nullable<Int64> get_ExternalStorageSize() { }

	[CompilerGenerated]
	public string get_Family() { }

	[CompilerGenerated]
	public Nullable<Int64> get_FreeMemory() { }

	[CompilerGenerated]
	public Nullable<Int64> get_FreeStorage() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsCharging() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsOnline() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_LowMemory() { }

	[CompilerGenerated]
	public string get_Manufacturer() { }

	[CompilerGenerated]
	public Nullable<Int64> get_MemorySize() { }

	[CompilerGenerated]
	public string get_Model() { }

	[CompilerGenerated]
	public string get_ModelId() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Nullable<DeviceOrientation> get_Orientation() { }

	[CompilerGenerated]
	public Nullable<Int32> get_ProcessorCount() { }

	[CompilerGenerated]
	public Nullable<Single> get_ProcessorFrequency() { }

	[CompilerGenerated]
	public Nullable<Single> get_ScreenDensity() { }

	[CompilerGenerated]
	public Nullable<Int32> get_ScreenDpi() { }

	[CompilerGenerated]
	public string get_ScreenResolution() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Simulator() { }

	[CompilerGenerated]
	public Nullable<Int64> get_StorageSize() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsAccelerometer() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsAudio() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsGyroscope() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsLocationService() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsVibration() { }

	[CompilerGenerated]
	public TimeZoneInfo get_Timezone() { }

	[CompilerGenerated]
	public Nullable<Int64> get_UsableMemory() { }

	[NullableContext(1)]
	private override Device Sentry.Internal.ICloneable<Sentry.Protocol.Device>.Clone() { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.Device>.UpdateFrom(Device source) { }

	[CompilerGenerated]
	public void set_Architecture(string value) { }

	[CompilerGenerated]
	public void set_BatteryLevel(Nullable<Single> value) { }

	[CompilerGenerated]
	public void set_BatteryStatus(string value) { }

	[CompilerGenerated]
	public void set_BootTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_Brand(string value) { }

	[CompilerGenerated]
	public void set_CpuDescription(string value) { }

	[CompilerGenerated]
	public void set_DeviceType(string value) { }

	[CompilerGenerated]
	public void set_DeviceUniqueIdentifier(string value) { }

	[CompilerGenerated]
	public void set_ExternalFreeStorage(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_ExternalStorageSize(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_Family(string value) { }

	[CompilerGenerated]
	public void set_FreeMemory(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_FreeStorage(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_IsCharging(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_IsOnline(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_LowMemory(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Manufacturer(string value) { }

	[CompilerGenerated]
	public void set_MemorySize(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_Model(string value) { }

	[CompilerGenerated]
	public void set_ModelId(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Orientation(Nullable<DeviceOrientation> value) { }

	[CompilerGenerated]
	public void set_ProcessorCount(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_ProcessorFrequency(Nullable<Single> value) { }

	[CompilerGenerated]
	public void set_ScreenDensity(Nullable<Single> value) { }

	[CompilerGenerated]
	public void set_ScreenDpi(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_ScreenResolution(string value) { }

	[CompilerGenerated]
	public void set_Simulator(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_StorageSize(Nullable<Int64> value) { }

	[CompilerGenerated]
	public void set_SupportsAccelerometer(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SupportsAudio(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SupportsGyroscope(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SupportsLocationService(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SupportsVibration(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Timezone(TimeZoneInfo value) { }

	[CompilerGenerated]
	public void set_UsableMemory(Nullable<Int64> value) { }

	private static TimeZoneInfo TryParseTimezone(JsonElement json) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

