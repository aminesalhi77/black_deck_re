namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(2)]
internal sealed class SentrySystemInfoAdapter : ISentrySystemInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<String> <>9__11_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<String> <>9__17_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<String> <>9__19_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<String> <>9__27_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<Boolean> <>9__33_0; //Field offset: 0x28
		[Nullable(0)]
		public static Func<Boolean> <>9__55_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<String> <>9__61_0; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<String> <>9__63_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<String> <>9__65_0; //Field offset: 0x48
		[Nullable(0)]
		public static Func<DateTimeOffset> <>9__67_0; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal string <get_CopyTextureSupport>b__63_0() { }

		[NullableContext(1)]
		internal string <get_DeviceModel>b__19_0() { }

		[NullableContext(1)]
		internal string <get_DeviceType>b__11_0() { }

		[NullableContext(1)]
		internal string <get_DeviceUniqueIdentifier>b__17_0() { }

		[NullableContext(1)]
		internal string <get_GraphicsDeviceVendorId>b__27_0() { }

		internal bool <get_GraphicsMultiThreaded>b__33_0() { }

		internal bool <get_IsDebugBuild>b__55_0() { }

		[NullableContext(1)]
		internal string <get_RenderingThreadingMode>b__65_0() { }

		internal DateTimeOffset <get_StartTime>b__67_0() { }

		[NullableContext(1)]
		internal string <get_TargetFrameRate>b__61_0() { }

	}

	[Nullable(1)]
	public static readonly SentrySystemInfoAdapter Instance; //Field offset: 0x0

	[Nullable(1)]
	public override Lazy<String> CopyTextureSupport
	{
		[NullableContext(1)]
		 get { } //Length: 280
	}

	public override string CpuDescription
	{
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override Lazy<String> DeviceModel
	{
		[NullableContext(1)]
		 get { } //Length: 280
	}

	public override string DeviceName
	{
		 get { } //Length: 768
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override Lazy<String> DeviceType
	{
		 get { } //Length: 280
	}

	[Nullable(1)]
	public override Lazy<String> DeviceUniqueIdentifier
	{
		[NullableContext(1)]
		 get { } //Length: 280
	}

	public override string EditorVersion
	{
		 get { } //Length: 80
	}

	public override Nullable<Int32> GraphicsDeviceId
	{
		 get { } //Length: 92
	}

	public override string GraphicsDeviceName
	{
		 get { } //Length: 8
	}

	public override string GraphicsDeviceType
	{
		 get { } //Length: 104
	}

	public override string GraphicsDeviceVendor
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override Lazy<String> GraphicsDeviceVendorId
	{
		 get { } //Length: 280
	}

	public override string GraphicsDeviceVersion
	{
		 get { } //Length: 8
	}

	public override Nullable<Int32> GraphicsMemorySize
	{
		 get { } //Length: 92
	}

	public override Lazy<Boolean> GraphicsMultiThreaded
	{
		 get { } //Length: 280
	}

	public override Nullable<Int32> GraphicsShaderLevel
	{
		 get { } //Length: 92
	}

	public override Nullable<Boolean> GraphicsUVStartsAtTop
	{
		 get { } //Length: 92
	}

	public override string InstallMode
	{
		 get { } //Length: 140
	}

	[Nullable(1)]
	public override Lazy<Boolean> IsDebugBuild
	{
		[NullableContext(1)]
		 get { } //Length: 280
	}

	public override Nullable<Int32> MainThreadId
	{
		 get { } //Length: 108
	}

	public override Nullable<Int32> MaxTextureSize
	{
		 get { } //Length: 92
	}

	public override string NpotSupport
	{
		 get { } //Length: 104
	}

	public override string OperatingSystem
	{
		 get { } //Length: 8
	}

	public override Nullable<Int32> ProcessorCount
	{
		 get { } //Length: 92
	}

	[Nullable(1)]
	public override Lazy<String> RenderingThreadingMode
	{
		[NullableContext(1)]
		 get { } //Length: 280
	}

	public override Lazy<DateTimeOffset> StartTime
	{
		 get { } //Length: 280
	}

	public override Nullable<Boolean> SupportsComputeShaders
	{
		 get { } //Length: 92
	}

	public override Nullable<Boolean> SupportsDrawCallInstancing
	{
		 get { } //Length: 92
	}

	public override Nullable<Boolean> SupportsGeometryShaders
	{
		 get { } //Length: 92
	}

	public override Nullable<Boolean> SupportsRayTracing
	{
		 get { } //Length: 92
	}

	public override Nullable<Boolean> SupportsVibration
	{
		 get { } //Length: 92
	}

	public override Nullable<Int32> SystemMemorySize
	{
		 get { } //Length: 92
	}

	[Nullable(1)]
	public override Lazy<String> TargetFrameRate
	{
		[NullableContext(1)]
		 get { } //Length: 280
	}

	private static SentrySystemInfoAdapter() { }

	private SentrySystemInfoAdapter() { }

	[NullableContext(1)]
	public override Lazy<String> get_CopyTextureSupport() { }

	public override string get_CpuDescription() { }

	[NullableContext(1)]
	public override Lazy<String> get_DeviceModel() { }

	public override string get_DeviceName() { }

	public override Lazy<String> get_DeviceType() { }

	[NullableContext(1)]
	public override Lazy<String> get_DeviceUniqueIdentifier() { }

	public override string get_EditorVersion() { }

	public override Nullable<Int32> get_GraphicsDeviceId() { }

	public override string get_GraphicsDeviceName() { }

	public override string get_GraphicsDeviceType() { }

	public override string get_GraphicsDeviceVendor() { }

	public override Lazy<String> get_GraphicsDeviceVendorId() { }

	public override string get_GraphicsDeviceVersion() { }

	public override Nullable<Int32> get_GraphicsMemorySize() { }

	public override Lazy<Boolean> get_GraphicsMultiThreaded() { }

	public override Nullable<Int32> get_GraphicsShaderLevel() { }

	public override Nullable<Boolean> get_GraphicsUVStartsAtTop() { }

	public override string get_InstallMode() { }

	[NullableContext(1)]
	public override Lazy<Boolean> get_IsDebugBuild() { }

	public override Nullable<Int32> get_MainThreadId() { }

	public override Nullable<Int32> get_MaxTextureSize() { }

	public override string get_NpotSupport() { }

	public override string get_OperatingSystem() { }

	public override Nullable<Int32> get_ProcessorCount() { }

	[NullableContext(1)]
	public override Lazy<String> get_RenderingThreadingMode() { }

	public override Lazy<DateTimeOffset> get_StartTime() { }

	public override Nullable<Boolean> get_SupportsComputeShaders() { }

	public override Nullable<Boolean> get_SupportsDrawCallInstancing() { }

	public override Nullable<Boolean> get_SupportsGeometryShaders() { }

	public override Nullable<Boolean> get_SupportsRayTracing() { }

	public override Nullable<Boolean> get_SupportsVibration() { }

	public override Nullable<Int32> get_SystemMemorySize() { }

	[NullableContext(1)]
	public override Lazy<String> get_TargetFrameRate() { }

}

