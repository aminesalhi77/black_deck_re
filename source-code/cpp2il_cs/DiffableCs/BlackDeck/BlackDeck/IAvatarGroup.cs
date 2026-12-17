namespace BlackDeck;

[NullableContext(1)]
public interface IAvatarGroup
{

	public IReadOnlyList<IAvatarConfig> AvatarConfigs
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> AvatarIds
	{
		 get { } //Length: 0
	}

	public string GroupName
	{
		 get { } //Length: 0
	}

	public AvatarGroupType GroupType
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAvatarConfig> get_AvatarConfigs() { }

	public IReadOnlyList<Int32> get_AvatarIds() { }

	public string get_GroupName() { }

	public AvatarGroupType get_GroupType() { }

}

