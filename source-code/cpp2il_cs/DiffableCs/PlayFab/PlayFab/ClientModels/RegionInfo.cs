namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class RegionInfo : PlayFabBaseModel
{
	public bool Available; //Field offset: 0x10
	public string Name; //Field offset: 0x18
	public string PingUrl; //Field offset: 0x20
	public Nullable<Region> Region; //Field offset: 0x28

	public RegionInfo() { }

}

