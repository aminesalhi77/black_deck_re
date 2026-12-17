using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

public sealed class ConfigCardSkin : BaseConfig, IConfigCardSkin
{
	[SerializeField]
	private string skinId;

	[SerializeField]
	private string cardId;

	[SerializeField]
	private string spriteId;

	[SerializeField]
	private int avatarId;

	[SerializeField]
	private SerializableDateTimeUtc unlockTime;

	[SerializeField]
	private ConfigEnums.RarityType rarityType;

	[SerializeField]
	private List<ConfigCardSkinStatLevel> statLevels;

	public string SkinId => null;

	public string CardId => null;

	public string SpriteId => null;

	public int AvatarId => 0;

	public DateTime UnlockTime => default;

	public ConfigEnums.RarityType RarityType => ConfigEnums.RarityType.None;

	public IReadOnlyList<IConfigCardSkinStatLevel> StatLevels => null;
}
