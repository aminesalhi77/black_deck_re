namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AccountAvatarsGroup : PoolElement
{
	[SerializeField]
	private TMP_Text titleLabel; //Field offset: 0x50
	[SerializeField]
	private GameObject header; //Field offset: 0x58
	[SerializeField]
	private RectTransform content; //Field offset: 0x60
	private readonly List<AccountAvatar> _avatars; //Field offset: 0x68

	public AccountAvatarsGroup() { }

	private void ClearAvatars() { }

	private AccountAvatar CreateAvatar(int index, string groupName, AvatarGroupType groupType) { }

	public virtual void ResetElement() { }

	public IReadOnlyList<AccountAvatar> Setup(IEnumerable<Int32> avatarsIds, IAvatarGroup group) { }

	private void SetupAvatar(AccountAvatar avatar, string groupName, int index, AvatarGroupType groupType) { }

}

