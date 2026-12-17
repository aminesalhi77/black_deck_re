using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigAvatars", menuName = "ScriptableObject/Configs/ConfigAvatars")]
internal class ConfigAvatars : BaseConfig, IConfigAvatars
{
	[SerializeField]
	private AvatarGroup[] avatarGroups;

	public IReadOnlyList<IAvatarGroup> AvatarGroups => null;
}
