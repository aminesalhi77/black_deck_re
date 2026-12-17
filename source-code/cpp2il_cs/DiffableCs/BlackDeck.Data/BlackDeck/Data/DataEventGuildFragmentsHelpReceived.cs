namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataEventGuildFragmentsHelpReceived : IDataEventGuildFragmentsHelpReceived, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	private readonly IReadOnlyList<UserFragmentsDonationInfo> <DonationHistory>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsRealTimeDonation>k__BackingField; //Field offset: 0x20

	public override string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IReadOnlyList<UserFragmentsDonationInfo> DonationHistory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsRealTimeDonation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataEventGuildFragmentsHelpReceived(bool isRealTimeDonation, List<UserFragmentsDonationInfo> donationHistory, string cardId) { }

	[CompilerGenerated]
	public override string get_CardId() { }

	[CompilerGenerated]
	public override IReadOnlyList<UserFragmentsDonationInfo> get_DonationHistory() { }

	[CompilerGenerated]
	public override bool get_IsRealTimeDonation() { }

}

