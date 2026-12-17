namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureAdInterstitial : IFeature
{

	public void BattleEnd(string partPlace, bool isWin, Action onCallBack) { }

	public void BattleEndClaimLoot(bool isWin, Action onCallBack) { }

	public void BattleSkipEnd(Action onCallBack) { }

	public void BattleSkipStart(string partPlace, Action onCallBack) { }

	public void BattleStart(string partPlace, Action onCallBack) { }

	public void EnableAdsSkip(bool isEnable) { }

}

