namespace PlayFab.CloudScriptModels;

[Nullable(0)]
[NullableContext(1)]
public class ValueToDateModel : PlayFabBaseModel
{
	public string Currency; //Field offset: 0x10
	public uint TotalValue; //Field offset: 0x18
	public string TotalValueAsDecimal; //Field offset: 0x20

	public ValueToDateModel() { }

}

