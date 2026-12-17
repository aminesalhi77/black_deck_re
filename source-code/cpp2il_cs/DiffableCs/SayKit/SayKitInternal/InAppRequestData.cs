namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class InAppRequestData
{
	public string product_id; //Field offset: 0x10
	public string store_product_id; //Field offset: 0x18
	public string currency; //Field offset: 0x20
	public float price; //Field offset: 0x28
	public string transaction_id; //Field offset: 0x30
	public string json; //Field offset: 0x38
	public string signature; //Field offset: 0x40

	public InAppRequestData() { }

}

