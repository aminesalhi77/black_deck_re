namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
internal class SayPromoResponseLine
{
	public string external_id; //Field offset: 0x10
	public string app_title; //Field offset: 0x18
	public string app_store_id; //Field offset: 0x20
	public string app_scheme; //Field offset: 0x28
	public string click_url; //Field offset: 0x30
	public string impression_url; //Field offset: 0x38
	public string result_url; //Field offset: 0x40
	public string creative_text; //Field offset: 0x48
	public string creative_button; //Field offset: 0x50
	public string creative_type; //Field offset: 0x58
	public string creative_url; //Field offset: 0x60
	public bool _wasLoaded; //Field offset: 0x68
	public bool _wasInstalled; //Field offset: 0x69
	private string _localName; //Field offset: 0x70
	public bool hasCatalog; //Field offset: 0x78
	public string catalogParams; //Field offset: 0x80

	public SayPromoResponseLine() { }

	public string GetLocalName() { }

	public bool IsReady() { }

}

