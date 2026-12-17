namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildFragments
{

	public string FragmentHelpCardId
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> FragmentHelpDonation
	{
		 get { } //Length: 0
	}

	public string FragmentHelpMessageId
	{
		 get { } //Length: 0
	}

	public long FragmentHelpTime
	{
		 get { } //Length: 0
	}

	public long FragmentHelpTimeout
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataModelGuildsDonation> FragmentOfflineHelpDonation
	{
		 get { } //Length: 0
	}

	public bool IsFragmentDonateCooldown
	{
		 get { } //Length: 0
	}

	public bool IsHelpRequestCooldown
	{
		 get { } //Length: 0
	}

	public string get_FragmentHelpCardId() { }

	public IReadOnlyDictionary<String, Int32> get_FragmentHelpDonation() { }

	public string get_FragmentHelpMessageId() { }

	public long get_FragmentHelpTime() { }

	public long get_FragmentHelpTimeout() { }

	public IReadOnlyDictionary<String, IDataModelGuildsDonation> get_FragmentOfflineHelpDonation() { }

	public bool get_IsFragmentDonateCooldown() { }

	public bool get_IsHelpRequestCooldown() { }

}

