namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConverterItemConfig : IConfigConverterItem, ISerializationCallbackReceiver
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	private string category; //Field offset: 0x18
	[SerializeField]
	private ResourceType inputResource; //Field offset: 0x20
	[SerializeField]
	private int inputAmount; //Field offset: 0x24
	[SerializeField]
	private ResourceType outputResource; //Field offset: 0x28
	[SerializeField]
	private int outputAmount; //Field offset: 0x2C
	private ObscuredInt _obscuredInputResource; //Field offset: 0x30
	private ObscuredInt _obscuredInputAmount; //Field offset: 0x44
	private ObscuredInt _obscuredOutputResource; //Field offset: 0x58
	private ObscuredInt _obscuredOutputAmount; //Field offset: 0x6C

	public override string Category
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public override int InputAmount
	{
		 get { } //Length: 48
	}

	public override ResourceType InputResource
	{
		 get { } //Length: 48
	}

	public override int OutputAmount
	{
		 get { } //Length: 48
	}

	public override ResourceType OutputResource
	{
		 get { } //Length: 48
	}

	public ConverterItemConfig(String[] value) { }

	public override string get_Category() { }

	public override string get_Id() { }

	public override int get_InputAmount() { }

	public override ResourceType get_InputResource() { }

	public override int get_OutputAmount() { }

	public override ResourceType get_OutputResource() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

