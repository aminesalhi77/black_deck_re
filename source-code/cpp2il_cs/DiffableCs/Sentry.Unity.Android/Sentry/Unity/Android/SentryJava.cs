namespace Sentry.Unity.Android;

[Nullable(0)]
[NullableContext(1)]
internal class SentryJava : ISentryJava
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Boolean> <>9__1_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public static Func<String> <>9__4_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<Nullable`1<Boolean>> <>9__5_0; //Field offset: 0x18
		[Nullable(0)]
		public static Action <>9__6_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <Close>b__6_0() { }

		internal Nullable<Boolean> <CrashedLastRun>b__5_0() { }

		[NullableContext(2)]
		internal string <GetInstallationId>b__4_0() { }

		internal bool <IsEnabled>b__1_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public SentryUnityOptions options; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<AndroidJavaObject> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <Init>b__0() { }

		internal void <Init>b__1(AndroidJavaObject androidOptions) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string GpuName; //Field offset: 0x10
		public Nullable<Int32> GpuId; //Field offset: 0x18
		[Nullable(0)]
		public string GpuVendorId; //Field offset: 0x20
		[Nullable(0)]
		public string GpuVendorName; //Field offset: 0x28
		public Nullable<Int32> GpuMemorySize; //Field offset: 0x30
		[Nullable(0)]
		public string GpuApiType; //Field offset: 0x38
		public Nullable<Boolean> GpuMultiThreadedRendering; //Field offset: 0x40
		[Nullable(0)]
		public string GpuVersion; //Field offset: 0x48
		[Nullable(0)]
		public string GpuNpotSupport; //Field offset: 0x50

		public <>c__DisplayClass7_0() { }

		internal void <WriteScope>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		[Nullable(0)]
		public AndroidJavaObject gpu; //Field offset: 0x10

		public <>c__DisplayClass7_1() { }

		internal void <WriteScope>b__1(AndroidJavaObject scope) { }

	}

	[Nullable(0)]
	public class AndroidOptionsConfiguration : AndroidJavaProxy
	{
		private readonly Action<AndroidJavaObject> _callback; //Field offset: 0x20
		[Nullable(2)]
		private readonly IDiagnosticLogger _logger; //Field offset: 0x28

		public AndroidOptionsConfiguration(Action<AndroidJavaObject> callback, IDiagnosticLogger logger) { }

		public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] args) { }

	}

	[Nullable(0)]
	public class ScopeCallback : AndroidJavaProxy
	{
		private readonly Action<AndroidJavaObject> _callback; //Field offset: 0x20

		public ScopeCallback(Action<AndroidJavaObject> callback) { }

		public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] args) { }

	}


	public SentryJava() { }

	public override void Close(IJniExecutor jniExecutor) { }

	public override Nullable<Boolean> CrashedLastRun(IJniExecutor jniExecutor) { }

	public override string GetInstallationId(IJniExecutor jniExecutor) { }

	internal static string GetLevelString(SentryLevel level) { }

	private static AndroidJavaObject GetSentryJava() { }

	public override void Init(IJniExecutor jniExecutor, SentryUnityOptions options, TimeSpan timeout) { }

	public override bool IsEnabled(IJniExecutor jniExecutor, TimeSpan timeout) { }

	public override bool IsSentryJavaPresent() { }

	[NullableContext(2)]
	public override void WriteScope(IJniExecutor jniExecutor, Nullable<Int32> GpuId, string GpuName, string GpuVendorName, Nullable<Int32> GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, Nullable<Int32> GpuMaxTextureSize, Nullable<Boolean> GpuSupportsDrawCallInstancing, Nullable<Boolean> GpuSupportsRayTracing, Nullable<Boolean> GpuSupportsComputeShaders, Nullable<Boolean> GpuSupportsGeometryShaders, string GpuVendorId, Nullable<Boolean> GpuMultiThreadedRendering, string GpuGraphicsShaderLevel) { }

}

