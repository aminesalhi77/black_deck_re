namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AvatarGroup : IAvatarGroup
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<AvatarConfig, Int32> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_AvatarIds>b__10_0(AvatarConfig a) { }

	}

	[SerializeField]
	private AvatarGroupType groupType; //Field offset: 0x10
	[SerializeField]
	private string groupName; //Field offset: 0x18
	[SerializeField]
	private AvatarConfig[] avatarConfigs; //Field offset: 0x20

	public override IReadOnlyList<IAvatarConfig> AvatarConfigs
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> AvatarIds
	{
		 get { } //Length: 288
	}

	public override string GroupName
	{
		 get { } //Length: 8
	}

	public override AvatarGroupType GroupType
	{
		 get { } //Length: 8
	}

	public AvatarGroup() { }

	public override IReadOnlyList<IAvatarConfig> get_AvatarConfigs() { }

	public override IReadOnlyList<Int32> get_AvatarIds() { }

	public override string get_GroupName() { }

	public override AvatarGroupType get_GroupType() { }

}

