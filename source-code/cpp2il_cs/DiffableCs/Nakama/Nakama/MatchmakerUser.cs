namespace Nakama;

internal class MatchmakerUser
{
	[CompilerGenerated]
	private Dictionary<String, Double> <_numericProperties>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private UserPresence <_presence>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<String, String> <_stringProperties>k__BackingField; //Field offset: 0x20

	[DataMember(Name = "numeric_properties")]
	[Preserve]
	public Dictionary<String, Double> _numericProperties
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "presence")]
	[Preserve]
	public UserPresence _presence
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[DataMember(Name = "string_properties")]
	[Preserve]
	public Dictionary<String, String> _stringProperties
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	public Dictionary<String, Double> get__numericProperties() { }

	[CompilerGenerated]
	public UserPresence get__presence() { }

	[CompilerGenerated]
	public Dictionary<String, String> get__stringProperties() { }

	[CompilerGenerated]
	public void set__numericProperties(Dictionary<String, Double> value) { }

	[CompilerGenerated]
	public void set__presence(UserPresence value) { }

	[CompilerGenerated]
	public void set__stringProperties(Dictionary<String, String> value) { }

}

