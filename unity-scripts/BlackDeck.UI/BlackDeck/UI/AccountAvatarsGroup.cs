using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class AccountAvatarsGroup : PoolElement
{
	[SerializeField]
	private TMP_Text titleLabel;

	[SerializeField]
	private GameObject header;

	[SerializeField]
	private RectTransform content;

	private readonly List<AccountAvatar> _avatars;

	public IReadOnlyList<AccountAvatar> Setup(IEnumerable<int> avatarsIds, IAvatarGroup group)
	{
		return null;
	}

	public override void ResetElement()
	{
	}

	private AccountAvatar CreateAvatar(int index, string groupName, AvatarGroupType groupType)
	{
		return null;
	}

	private void SetupAvatar(AccountAvatar avatar, string groupName, int index, AvatarGroupType groupType)
	{
	}

	private void ClearAvatars()
	{
	}
}
