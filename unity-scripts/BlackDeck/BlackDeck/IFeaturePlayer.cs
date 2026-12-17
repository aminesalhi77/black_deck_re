using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeaturePlayer : IFeature
{
	bool NewRankAchieved { get; set; }

	int LastRank { get; set; }

	bool IsArenaBan { get; }

	bool IsGuildsBan { get; }

	bool IsLiveopsBan { get; }

	List<string> ABSegmentsList { get; set; }

	event Action<int> OnPlayerRankChanged;

	event Action<int> OnPlayerAvatarChanged;

	event Action OnPlayerAvatarAdded;

	event Action OnPlayerIsBannedChanged;

	void SetSettings(NetworkPlayerSettings data);

	UniTask<bool> TryCheckProfile(bool ignoreTimer, CancellationToken token);

	string GetUniqueId(bool temp);
}
