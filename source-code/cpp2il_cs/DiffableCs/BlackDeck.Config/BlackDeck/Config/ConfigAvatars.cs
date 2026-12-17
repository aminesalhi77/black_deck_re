namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigAvatars", menuName = "ScriptableObject/Configs/ConfigAvatars")]
[Nullable(0)]
[NullableContext(1)]
internal class ConfigAvatars : BaseConfig, IConfigAvatars
{
	[SerializeField]
	private AvatarGroup[] avatarGroups; //Field offset: 0x18

	public override IReadOnlyList<IAvatarGroup> AvatarGroups
	{
		 get { } //Length: 8
	}

	public ConfigAvatars() { }

	public override IReadOnlyList<IAvatarGroup> get_AvatarGroups() { }

}

