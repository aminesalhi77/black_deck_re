namespace Nakama;

internal class MatchPresenceEvent : IMatchPresenceEvent
{
	[CompilerGenerated]
	private List<UserPresence> <_joins>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<UserPresence> <_leaves>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <MatchId>k__BackingField; //Field offset: 0x20

	[DataMember(Name = "joins")]
	[Preserve]
	public List<UserPresence> _joins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "leaves")]
	[Preserve]
	public List<UserPresence> _leaves
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "match_id")]
	[Preserve]
	public override string MatchId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	public List<UserPresence> get__joins() { }

	[CompilerGenerated]
	public List<UserPresence> get__leaves() { }

	[CompilerGenerated]
	public override string get_MatchId() { }

	[CompilerGenerated]
	public void set__joins(List<UserPresence> value) { }

	[CompilerGenerated]
	public void set__leaves(List<UserPresence> value) { }

	[CompilerGenerated]
	public void set_MatchId(string value) { }

}

