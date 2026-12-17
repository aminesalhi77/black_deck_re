namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabApiSettings
{
	private string _ProductionEnvironmentUrl; //Field offset: 0x10
	public readonly Dictionary<String, String> _requestGetParams; //Field offset: 0x18
	[CompilerGenerated]
	private string <TitleId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <VerticalName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <DisableDeviceInfo>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <DisableFocusTimeCollection>k__BackingField; //Field offset: 0x31

	public override bool DisableDeviceInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override bool DisableFocusTimeCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override string ProductionEnvironmentUrl
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override Dictionary<String, String> RequestGetParams
	{
		 get { } //Length: 8
	}

	public override string TitleId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal override string VerticalName
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public PlayFabApiSettings() { }

	[CompilerGenerated]
	public override bool get_DisableDeviceInfo() { }

	[CompilerGenerated]
	public override bool get_DisableFocusTimeCollection() { }

	public override string get_ProductionEnvironmentUrl() { }

	public override Dictionary<String, String> get_RequestGetParams() { }

	[CompilerGenerated]
	public override string get_TitleId() { }

	[CompilerGenerated]
	internal override string get_VerticalName() { }

	public override string GetFullUrl(string apiCall, Dictionary<String, String> getParams) { }

	[CompilerGenerated]
	public override void set_DisableDeviceInfo(bool value) { }

	[CompilerGenerated]
	public override void set_DisableFocusTimeCollection(bool value) { }

	public override void set_ProductionEnvironmentUrl(string value) { }

	[CompilerGenerated]
	public override void set_TitleId(string value) { }

	[CompilerGenerated]
	internal override void set_VerticalName(string value) { }

}

