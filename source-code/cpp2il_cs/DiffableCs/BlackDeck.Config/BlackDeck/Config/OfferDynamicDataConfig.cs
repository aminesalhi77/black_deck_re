namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class OfferDynamicDataConfig
{
	[FromCsv("Offer ID Prefix")]
	[SerializeField]
	private string id; //Field offset: 0x10
	[FromCsv("Instance")]
	[SerializeField]
	private string instance; //Field offset: 0x18
	[FromCsv("Priority")]
	[SerializeField]
	private string priority; //Field offset: 0x20
	[FromCsv("StartTime")]
	[SerializeField]
	private string startTime; //Field offset: 0x28
	[FromCsv("EndTime")]
	[SerializeField]
	private string endTime; //Field offset: 0x30

	public string EndTime
	{
		 get { } //Length: 8
	}

	public string ID
	{
		 get { } //Length: 8
	}

	public string Instance
	{
		 get { } //Length: 8
	}

	public string Priority
	{
		 get { } //Length: 8
	}

	public string StartTime
	{
		 get { } //Length: 8
	}

	public OfferDynamicDataConfig() { }

	public string get_EndTime() { }

	public string get_ID() { }

	public string get_Instance() { }

	public string get_Priority() { }

	public string get_StartTime() { }

}

