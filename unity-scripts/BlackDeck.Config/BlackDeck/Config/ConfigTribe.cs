using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigTribe
{
	public const string TAG_FIELD = "tag";

	public const string ICON_FIELD = "icon";

	[SerializeField]
	[CardTag]
	private string tag;

	[SerializeField]
	[SpriteName(SpriteNameAttribute.IconsType.Tribe)]
	private string icon;

	public string Tag => null;

	public string Icon => null;
}
