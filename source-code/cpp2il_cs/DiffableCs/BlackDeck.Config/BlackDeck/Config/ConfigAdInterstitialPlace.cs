namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigAdInterstitialPlace : IConfigAdInterstitialPlace
{
	[FromCsv("%PlaceId")]
	[SerializeField]
	internal string placeId; //Field offset: 0x10
	[FromCsv("Active")]
	[SerializeField]
	internal bool isActive; //Field offset: 0x18

	public override bool IsActive
	{
		 get { } //Length: 8
	}

	public override string PlaceId
	{
		 get { } //Length: 8
	}

	public ConfigAdInterstitialPlace() { }

	public override bool get_IsActive() { }

	public override string get_PlaceId() { }

}

