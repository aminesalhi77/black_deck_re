namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class Gpu : ISentryJsonSerializable, ICloneable<Gpu>, IUpdatable<Gpu>, IUpdatable
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int32> <Id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <VendorId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <VendorName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Nullable<Int32> <MemorySize>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <ApiType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Boolean> <MultiThreadedRendering>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <NpotSupport>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<Int32> <MaxTextureSize>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <GraphicsShaderLevel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsDrawCallInstancing>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsRayTracing>k__BackingField; //Field offset: 0x6A
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsComputeShaders>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private Nullable<Boolean> <SupportsGeometryShaders>k__BackingField; //Field offset: 0x6E

	public string ApiType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string GraphicsShaderLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> MaxTextureSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Int32> MemorySize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> MultiThreadedRendering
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

	public string NpotSupport
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsComputeShaders
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsDrawCallInstancing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsGeometryShaders
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> SupportsRayTracing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string VendorId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string VendorName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Gpu() { }

	[NullableContext(1)]
	public static Gpu FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_ApiType() { }

	[CompilerGenerated]
	public string get_GraphicsShaderLevel() { }

	[CompilerGenerated]
	public Nullable<Int32> get_Id() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MaxTextureSize() { }

	[CompilerGenerated]
	public Nullable<Int32> get_MemorySize() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_MultiThreadedRendering() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_NpotSupport() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsComputeShaders() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsDrawCallInstancing() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsGeometryShaders() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_SupportsRayTracing() { }

	[CompilerGenerated]
	public string get_VendorId() { }

	[CompilerGenerated]
	public string get_VendorName() { }

	[CompilerGenerated]
	public string get_Version() { }

	[NullableContext(1)]
	private override Gpu Sentry.Internal.ICloneable<Sentry.Protocol.Gpu>.Clone() { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable.UpdateFrom(object source) { }

	[NullableContext(1)]
	private override void Sentry.Internal.IUpdatable<Sentry.Protocol.Gpu>.UpdateFrom(Gpu source) { }

	[CompilerGenerated]
	public void set_ApiType(string value) { }

	[CompilerGenerated]
	public void set_GraphicsShaderLevel(string value) { }

	[CompilerGenerated]
	public void set_Id(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_MaxTextureSize(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_MemorySize(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_MultiThreadedRendering(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_NpotSupport(string value) { }

	[CompilerGenerated]
	public void set_SupportsComputeShaders(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SupportsDrawCallInstancing(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SupportsGeometryShaders(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_SupportsRayTracing(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_VendorId(string value) { }

	[CompilerGenerated]
	public void set_VendorName(string value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}

