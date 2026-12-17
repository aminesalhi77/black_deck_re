namespace SRF.Service;

[AddComponentMenu("SRF/Service/Service Manager")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SRServiceManager : SRAutoSingleton<SRServiceManager>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ServiceStub, String> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <UpdateStubs>b__21_0(ServiceStub p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public ServiceSelectorAttribute attrib; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		[NullableContext(0)]
		internal bool <ScanTypeForSelectors>b__0(ServiceStub p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public ServiceConstructorAttribute attrib; //Field offset: 0x10
		[Nullable(0)]
		public MethodInfo m; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <ScanTypeForConstructors>b__0(ServiceStub p) { }

		internal object <ScanTypeForConstructors>b__1() { }

	}

	[Nullable(0)]
	private class Service
	{
		public object Object; //Field offset: 0x10
		public Type Type; //Field offset: 0x18

		public Service() { }

	}

	[Nullable(0)]
	private class ServiceStub
	{
		public Func<Object> Constructor; //Field offset: 0x10
		public Type InterfaceType; //Field offset: 0x18
		public Func<Type> Selector; //Field offset: 0x20
		public Type Type; //Field offset: 0x28

		public ServiceStub() { }

		public virtual string ToString() { }

	}

	public const bool EnableLogging = False; //Field offset: 0x0
	public static int LoadingCount; //Field offset: 0x0
	private static readonly List<Assembly> _assemblies; //Field offset: 0x8
	private static bool _hasQuit; //Field offset: 0x10
	private readonly SRList<Service> _services; //Field offset: 0x30
	private List<ServiceStub> _serviceStubs; //Field offset: 0x38

	public static bool IsLoading
	{
		 get { } //Length: 96
	}

	private static SRServiceManager() { }

	public SRServiceManager() { }

	protected object AutoCreateService(Type t) { }

	protected virtual void Awake() { }

	private static object DefaultServiceConstructor(Type serviceIntType, Type implType) { }

	public static bool get_IsLoading() { }

	public static T GetService() { }

	public static object GetService(Type t) { }

	private static object GetServiceInternal(Type t) { }

	private static MethodInfo[] GetStaticMethods(Type t) { }

	public static bool HasService() { }

	public static bool HasService(Type t) { }

	protected void OnApplicationQuit() { }

	[NullableContext(2)]
	public static void RegisterAssembly() { }

	private static void RegisterService(Type t, object service) { }

	public static void RegisterService(object service) { }

	private void ScanType(Type type) { }

	private static void ScanTypeForConstructors(Type t, List<ServiceStub> stubs) { }

	private static void ScanTypeForSelectors(Type t, List<ServiceStub> stubs) { }

	public static void UnRegisterService() { }

	private static void UnRegisterService(Type t) { }

	protected void UpdateStubs() { }

}

