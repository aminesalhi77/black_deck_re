namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NotificationWindowData : WindowData
{
	public NotificationWindowType Type; //Field offset: 0x10
	public IDataModelMission Mission; //Field offset: 0x18
	public string EventId; //Field offset: 0x20
	public int EventScore; //Field offset: 0x28
	public string FragmentCardId; //Field offset: 0x30
	public string DonationUserName; //Field offset: 0x38
	public int FragmentsReceivedCount; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly IReadOnlyList<IDataModelItem> <Loot>k__BackingField; //Field offset: 0x48

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IReadOnlyList<IDataModelItem> Loot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NotificationWindowData(IDataModelMission mission) { }

	public NotificationWindowData(string eventId, int eventScore, IReadOnlyList<IDataModelItem> loot) { }

	public NotificationWindowData(string cardId, string donationUserName, int fragmentsReceivedCount) { }

	[CompilerGenerated]
	public IReadOnlyList<IDataModelItem> get_Loot() { }

}

