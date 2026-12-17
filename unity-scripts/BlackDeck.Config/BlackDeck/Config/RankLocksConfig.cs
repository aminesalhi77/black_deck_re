using System;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RankLocksConfig", menuName = "ScriptableObject/Configs/RankLocksConfig", order = 0)]
internal class RankLocksConfig : BaseConfig, IConfigRankLocks
{
	[Header("Rank Locks")]
	[SerializeField]
	private RankLock[] locks;

	[Header("Newbie Feature")]
	[SerializeField]
	private SerializableDateTimeUtc newbieUnclockDate;

	[SerializeField]
	[Header("Feature Deep Linking")]
	private bool isDeepLinkingEnabled;

	public IRankLock[] Locks => null;

	public DateTime NewbieUnlockDate => default;

	public bool IsDeepLinkingEnabled => false;

	public IRankLock Get(ConfigEnums.LockFeature feature)
	{
		return null;
	}
}
