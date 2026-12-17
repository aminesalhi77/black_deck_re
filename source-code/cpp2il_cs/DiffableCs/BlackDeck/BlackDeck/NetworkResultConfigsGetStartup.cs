namespace BlackDeck;

[Nullable(0)]
[NullableContext(2)]
public sealed class NetworkResultConfigsGetStartup : NetworkBackendResult
{
	[CompilerGenerated]
	private BundlesConfig <Bundles>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<VersionConfig> <Versions>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private NetworkResultABGroup[] <ABGroups>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private JObject <InAppProductsConfig>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<Boolean> <IsProvideLocalData>k__BackingField; //Field offset: 0x68

	[JsonProperty("ab_groups")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public NetworkResultABGroup[] ABGroups
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("bundles")]
	public BundlesConfig Bundles
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("in_app_products_config")]
	public JObject InAppProductsConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_provide_local_data")]
	public Nullable<Boolean> IsProvideLocalData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("versions")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<VersionConfig> Versions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetworkResultConfigsGetStartup() { }

	[CompilerGenerated]
	public NetworkResultABGroup[] get_ABGroups() { }

	[CompilerGenerated]
	public BundlesConfig get_Bundles() { }

	[CompilerGenerated]
	public JObject get_InAppProductsConfig() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsProvideLocalData() { }

	[CompilerGenerated]
	public List<VersionConfig> get_Versions() { }

	[CompilerGenerated]
	public void set_ABGroups(NetworkResultABGroup[] value) { }

	[CompilerGenerated]
	public void set_Bundles(BundlesConfig value) { }

	[CompilerGenerated]
	public void set_InAppProductsConfig(JObject value) { }

	[CompilerGenerated]
	public void set_IsProvideLocalData(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Versions(List<VersionConfig> value) { }

}

