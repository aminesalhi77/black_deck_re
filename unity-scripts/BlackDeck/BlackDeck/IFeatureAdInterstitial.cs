using System;

namespace BlackDeck;

public interface IFeatureAdInterstitial : IFeature
{
	void BattleStart(string partPlace, Action onCallBack);

	void BattleEnd(string partPlace, bool isWin, Action onCallBack);

	void BattleSkipStart(string partPlace, Action onCallBack);

	void BattleSkipEnd(Action onCallBack);

	void BattleEndClaimLoot(bool isWin, Action onCallBack);

	void EnableAdsSkip(bool isEnable);
}
