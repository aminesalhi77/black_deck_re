namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class PropertyLocalizationKey : IPropertyLocalizationKey
{
	[SerializeField]
	private CardPropertyType property; //Field offset: 0x10
	[SerializeField]
	private string key; //Field offset: 0x18
	[SerializeField]
	private string leftValue; //Field offset: 0x20
	[SerializeField]
	private string rightValue; //Field offset: 0x28

	public override string Key
	{
		 get { } //Length: 8
	}

	public override string LeftValue
	{
		 get { } //Length: 8
	}

	public override CardPropertyType Property
	{
		 get { } //Length: 8
	}

	public override string RightValue
	{
		 get { } //Length: 8
	}

	public PropertyLocalizationKey() { }

	public override string get_Key() { }

	public override string get_LeftValue() { }

	public override CardPropertyType get_Property() { }

	public override string get_RightValue() { }

}

