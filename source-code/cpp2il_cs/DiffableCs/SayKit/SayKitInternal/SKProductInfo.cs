namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKProductInfo
{
	[CompilerGenerated]
	private SKProductType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x18

	[JsonProperty("id")]
	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("product_type")]
	public SKProductType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConstructor]
	public SKProductInfo() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public SKProductType get_Type() { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[CompilerGenerated]
	public void set_Type(SKProductType value) { }

}

