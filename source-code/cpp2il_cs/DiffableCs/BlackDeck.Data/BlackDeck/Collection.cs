namespace BlackDeck;

[Nullable(0)]
[NullableContext(2)]
[ProtoContract]
public sealed class Collection
{
	[Nullable(1)]
	private string _guid; //Field offset: 0x10
	[JsonIgnore]
	[ProtoIgnore]
	private Version _versionData; //Field offset: 0x18
	[CompilerGenerated]
	private CollectionType <Type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ulong <Revision>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Json>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Byte[] <Bytes>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private object <Data>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Exception <Exception>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <RawJson>k__BackingField; //Field offset: 0x60

	[JsonIgnore]
	[ProtoMember(3)]
	public Byte[] Bytes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoIgnore]
	public object Data
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoIgnore]
	public Exception Exception
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoIgnore]
	public private string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoIgnore]
	[PublicAPI]
	public bool IsValid
	{
		 get { } //Length: 124
	}

	[JsonIgnore]
	[ProtoIgnore]
	[PublicAPI]
	public bool IsValidBinary
	{
		 get { } //Length: 16
	}

	[JsonIgnore]
	[ProtoIgnore]
	[PublicAPI]
	public bool IsValidData
	{
		 get { } //Length: 16
	}

	[JsonIgnore]
	[ProtoIgnore]
	[PublicAPI]
	public bool IsValidJson
	{
		 get { } //Length: 32
	}

	[JsonProperty("d")]
	[ProtoIgnore]
	public string Json
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoIgnore]
	[PublicAPI]
	public bool NeedMigrate
	{
		 get { } //Length: 240
	}

	[JsonIgnore]
	[ProtoIgnore]
	[PublicAPI]
	public private bool RawJson
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[JsonProperty("r")]
	[ProtoMember(2)]
	public ulong Revision
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoIgnore]
	public private CollectionType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("v")]
	[ProtoMember(1)]
	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonIgnore]
	[Nullable(1)]
	[ProtoIgnore]
	public Version VersionData
	{
		[NullableContext(1)]
		 get { } //Length: 232
	}

	[NullableContext(1)]
	public Collection(string collectionId, Version version, ulong revision, string json, bool rawJson) { }

	[NullableContext(1)]
	public Collection(string collectionId, Version version, ulong revision, object data) { }

	[NullableContext(1)]
	public Collection(Collection source, CollectionType type) { }

	[JsonConstructor]
	public Collection() { }

	[CompilerGenerated]
	public Byte[] get_Bytes() { }

	[CompilerGenerated]
	public object get_Data() { }

	[CompilerGenerated]
	public Exception get_Exception() { }

	[CompilerGenerated]
	public string get_Id() { }

	public bool get_IsValid() { }

	public bool get_IsValidBinary() { }

	public bool get_IsValidData() { }

	public bool get_IsValidJson() { }

	[CompilerGenerated]
	public string get_Json() { }

	public bool get_NeedMigrate() { }

	[CompilerGenerated]
	public bool get_RawJson() { }

	[CompilerGenerated]
	public ulong get_Revision() { }

	[CompilerGenerated]
	public CollectionType get_Type() { }

	[CompilerGenerated]
	public string get_Version() { }

	[NullableContext(1)]
	public Version get_VersionData() { }

	[CompilerGenerated]
	public void set_Bytes(Byte[] value) { }

	[CompilerGenerated]
	public void set_Data(object value) { }

	[CompilerGenerated]
	public void set_Exception(Exception value) { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	[CompilerGenerated]
	public void set_Json(string value) { }

	[CompilerGenerated]
	private void set_RawJson(bool value) { }

	[CompilerGenerated]
	public void set_Revision(ulong value) { }

	[CompilerGenerated]
	private void set_Type(CollectionType value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

	[NullableContext(1)]
	[PublicAPI]
	public void SetBytes(ulong revision, Byte[] bytes) { }

	[NullableContext(1)]
	[PublicAPI]
	public void SetData(ulong revision, object data) { }

	[NullableContext(1)]
	[PublicAPI]
	public void SetDetails(string collectionId, CollectionType type, bool rawJson = false) { }

	[PublicAPI]
	public void SetException(Exception exception) { }

	[NullableContext(1)]
	[PublicAPI]
	public void SetJson(ulong revision, string json, bool rawJson) { }

	[PublicAPI]
	public void SetRevision(ulong revision) { }

	[PublicAPI]
	public void SetVersion(Version version) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

