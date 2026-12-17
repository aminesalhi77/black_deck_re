namespace Nakama;

internal class StreamPresenceEvent : IStreamPresenceEvent
{
	[CompilerGenerated]
	private List<UserPresence> <LeavesField>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<UserPresence> <JoinsField>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Stream <StreamField>k__BackingField; //Field offset: 0x20

	[DataMember(Name = "joins")]
	[Preserve]
	public List<UserPresence> JoinsField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "leaves")]
	[Preserve]
	public List<UserPresence> LeavesField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "stream")]
	[Preserve]
	public Stream StreamField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	public List<UserPresence> get_JoinsField() { }

	[CompilerGenerated]
	public List<UserPresence> get_LeavesField() { }

	[CompilerGenerated]
	public Stream get_StreamField() { }

	[CompilerGenerated]
	public void set_JoinsField(List<UserPresence> value) { }

	[CompilerGenerated]
	public void set_LeavesField(List<UserPresence> value) { }

	[CompilerGenerated]
	public void set_StreamField(Stream value) { }

}

