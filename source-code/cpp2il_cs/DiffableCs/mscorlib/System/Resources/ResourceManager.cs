namespace System.Resources;

[ComVisible(True)]
public class ResourceManager
{
	public class CultureNameResourceSetPair
	{
		public string lastCultureName; //Field offset: 0x10
		public ResourceSet lastResourceSet; //Field offset: 0x18

		public CultureNameResourceSetPair() { }

	}

	public class ResourceManagerMediator
	{
		private ResourceManager _rm; //Field offset: 0x10

		internal string BaseName
		{
			internal get { } //Length: 32
		}

		internal string BaseNameField
		{
			internal get { } //Length: 28
		}

		internal RuntimeAssembly CallingAssembly
		{
			internal get { } //Length: 28
		}

		internal UltimateResourceFallbackLocation FallbackLoc
		{
			internal get { } //Length: 28
		}

		internal Type LocationInfo
		{
			internal get { } //Length: 28
		}

		internal bool LookedForSatelliteContractVersion
		{
			internal get { } //Length: 28
			internal set { } //Length: 32
		}

		internal RuntimeAssembly MainAssembly
		{
			internal get { } //Length: 132
		}

		internal string ModuleDir
		{
			internal get { } //Length: 28
		}

		internal CultureInfo NeutralResourcesCulture
		{
			internal get { } //Length: 28
		}

		internal Version SatelliteContractVersion
		{
			internal get { } //Length: 28
			internal set { } //Length: 28
		}

		internal Type UserResourceSet
		{
			internal get { } //Length: 28
		}

		internal ResourceManagerMediator(ResourceManager rm) { }

		internal string get_BaseName() { }

		internal string get_BaseNameField() { }

		internal RuntimeAssembly get_CallingAssembly() { }

		internal UltimateResourceFallbackLocation get_FallbackLoc() { }

		internal Type get_LocationInfo() { }

		internal bool get_LookedForSatelliteContractVersion() { }

		internal RuntimeAssembly get_MainAssembly() { }

		internal string get_ModuleDir() { }

		internal CultureInfo get_NeutralResourcesCulture() { }

		internal Version get_SatelliteContractVersion() { }

		internal Type get_UserResourceSet() { }

		internal string GetResourceFileName(CultureInfo culture) { }

		internal Version ObtainSatelliteContractVersion(Assembly a) { }

		internal void set_LookedForSatelliteContractVersion(bool value) { }

		internal void set_SatelliteContractVersion(Version value) { }

	}

	public static readonly int MagicNumber; //Field offset: 0x0
	public static readonly int HeaderVersionNumber; //Field offset: 0x4
	private static readonly Type _minResourceSet; //Field offset: 0x8
	internal static readonly string ResReaderTypeName; //Field offset: 0x10
	internal static readonly string ResSetTypeName; //Field offset: 0x18
	internal static readonly string MscorlibName; //Field offset: 0x20
	internal static readonly int DEBUG; //Field offset: 0x28
	protected string BaseNameField; //Field offset: 0x10
	[Obsolete("call InternalGetResourceSet instead")]
	protected Hashtable ResourceSets; //Field offset: 0x18
	private Dictionary<String, ResourceSet> _resourceSets; //Field offset: 0x20
	private string moduleDir; //Field offset: 0x28
	protected Assembly MainAssembly; //Field offset: 0x30
	private Type _locationInfo; //Field offset: 0x38
	private Type _userResourceSet; //Field offset: 0x40
	private CultureInfo _neutralResourcesCulture; //Field offset: 0x48
	private CultureNameResourceSetPair _lastUsedResourceCache; //Field offset: 0x50
	private bool _ignoreCase; //Field offset: 0x58
	private bool UseManifest; //Field offset: 0x59
	[OptionalField(VersionAdded = 1)]
	private bool UseSatelliteAssem; //Field offset: 0x5A
	[OptionalField]
	private UltimateResourceFallbackLocation _fallbackLoc; //Field offset: 0x5C
	[OptionalField]
	private Version _satelliteContractVersion; //Field offset: 0x60
	[OptionalField]
	private bool _lookedForSatelliteContractVersion; //Field offset: 0x68
	[OptionalField(VersionAdded = 1)]
	private Assembly _callingAssembly; //Field offset: 0x70
	[OptionalField(VersionAdded = 4)]
	private RuntimeAssembly m_callingAssembly; //Field offset: 0x78
	private IResourceGroveler resourceGroveler; //Field offset: 0x80

	public override string BaseName
	{
		 get { } //Length: 8
	}

	protected UltimateResourceFallbackLocation FallbackLocation
	{
		 get { } //Length: 8
	}

	public override bool IgnoreCase
	{
		 get { } //Length: 8
	}

	private static ResourceManager() { }

	protected ResourceManager() { }

	public ResourceManager(Type resourceSource) { }

	private static void AddResourceSet(Dictionary<String, ResourceSet> localResourceSets, string cultureName, ref ResourceSet rs) { }

	private void CommonAssemblyInit() { }

	internal static bool CompareNames(string asmTypeName1, string typeName2, AssemblyName asmName2) { }

	public override string get_BaseName() { }

	protected UltimateResourceFallbackLocation get_FallbackLocation() { }

	public override bool get_IgnoreCase() { }

	internal ResourceSet GetFirstResourceSet(CultureInfo culture) { }

	protected static CultureInfo GetNeutralResourcesLanguage(Assembly a) { }

	protected override string GetResourceFileName(CultureInfo culture) { }

	public override ResourceSet GetResourceSet(CultureInfo culture, bool createIfNotExists, bool tryParents) { }

	protected static Version GetSatelliteContractVersion(Assembly a) { }

	public override string GetString(string name, CultureInfo culture) { }

	public override string GetString(string name) { }

	private void Init() { }

	protected override ResourceSet InternalGetResourceSet(CultureInfo culture, bool createIfNotExists, bool tryParents) { }

	private ResourceSet InternalGetResourceSet(CultureInfo requestedCulture, bool createIfNotExists, bool tryParents, ref StackCrawlMark stackMark) { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx) { }

	[OnDeserializing]
	private void OnDeserializing(StreamingContext ctx) { }

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx) { }

	private void SetAppXConfiguration() { }

}

