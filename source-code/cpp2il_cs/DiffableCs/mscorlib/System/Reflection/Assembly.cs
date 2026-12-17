namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_Assembly))]
[ComVisible(True)]
public class Assembly : ICustomAttributeProvider, ISerializable, _Assembly
{
	public class ResolveEventHolder
	{

		public ResolveEventHolder() { }

	}


	public override string CodeBase
	{
		 get { } //Length: 56
	}

	public override string EscapedCodeBase
	{
		 get { } //Length: 56
	}

	public override string FullName
	{
		 get { } //Length: 56
	}

	public override bool IsDynamic
	{
		 get { } //Length: 8
	}

	[MonoTODO]
	public bool IsFullyTrusted
	{
		 get { } //Length: 8
	}

	public override string Location
	{
		 get { } //Length: 56
	}

	public override Module ManifestModule
	{
		 get { } //Length: 36
	}

	internal override IntPtr MonoAssembly
	{
		internal get { } //Length: 56
	}

	[ComVisible(False)]
	public override bool ReflectionOnly
	{
		 get { } //Length: 56
	}

	public Assembly() { }

	private static Exception CreateNIE() { }

	public virtual bool Equals(object o) { }

	public override string get_CodeBase() { }

	public override string get_EscapedCodeBase() { }

	public override string get_FullName() { }

	public override bool get_IsDynamic() { }

	public bool get_IsFullyTrusted() { }

	public override string get_Location() { }

	public override Module get_ManifestModule() { }

	internal override IntPtr get_MonoAssembly() { }

	public override bool get_ReflectionOnly() { }

	public static Assembly GetAssembly(Type type) { }

	public static Assembly GetCallingAssembly() { }

	public override Object[] GetCustomAttributes(bool inherit) { }

	public override Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public static Assembly GetEntryAssembly() { }

	public static Assembly GetExecutingAssembly() { }

	private AssemblyNameFlags GetFlags() { }

	public virtual int GetHashCode() { }

	internal override Module GetManifestModule() { }

	public override ManifestResourceInfo GetManifestResourceInfo(string resourceName) { }

	public override String[] GetManifestResourceNames() { }

	public override Stream GetManifestResourceStream(string name) { }

	internal Stream GetManifestResourceStream(Type type, string name, bool skipSecurityCheck, ref StackCrawlMark stackMark) { }

	internal Stream GetManifestResourceStream(string name, ref StackCrawlMark stackMark, bool skipSecurityCheck) { }

	public override Module GetModule(string name) { }

	public override Module[] GetModules(bool getResourceModules) { }

	public override Module[] GetModules() { }

	internal override Module[] GetModulesInternal() { }

	public override AssemblyName GetName(bool copiedName) { }

	public override AssemblyName GetName() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal Byte[] GetPublicKey() { }

	internal string GetSimpleName() { }

	public override Type GetType(string name) { }

	public override Type GetType(string name, bool throwOnError, bool ignoreCase) { }

	public override Type GetType(string name, bool throwOnError) { }

	internal override Type[] GetTypes(bool exportedOnly) { }

	public override Type[] GetTypes() { }

	internal Version GetVersion() { }

	internal RuntimeAssembly InternalGetSatelliteAssembly(string name, CultureInfo culture, Version version, bool throwOnFileNotFound, ref StackCrawlMark stackMark) { }

	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase) { }

	public override bool IsDefined(Type attributeType, bool inherit) { }

	public static Assembly Load(string assemblyString) { }

	private static Assembly load_with_partial_name(string name, Evidence e) { }

	private static Assembly LoadFrom(string assemblyFile, bool refOnly, ref StackCrawlMark stackMark) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence) { }

	[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
	public static Assembly LoadWithPartialName(string partialName) { }

	internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior) { }

	public static bool op_Equality(Assembly left, Assembly right) { }

	public static bool op_Inequality(Assembly left, Assembly right) { }

	public static Assembly ReflectionOnlyLoad(string assemblyString) { }

	public virtual string ToString() { }

}

