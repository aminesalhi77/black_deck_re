using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AvatarGroup : IAvatarGroup
{
	[SerializeField]
	private AvatarGroupType groupType;

	[SerializeField]
	private string groupName;

	[SerializeField]
	private AvatarConfig[] avatarConfigs;

	public AvatarGroupType GroupType => AvatarGroupType.Free;

	public string GroupName => null;

	public IReadOnlyList<IAvatarConfig> AvatarConfigs => null;

	public IReadOnlyList<int> AvatarIds => null;
}
