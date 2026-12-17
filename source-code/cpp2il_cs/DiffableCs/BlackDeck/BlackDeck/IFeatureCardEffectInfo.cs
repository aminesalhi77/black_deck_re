namespace BlackDeck;

public interface IFeatureCardEffectInfo : IFeature
{

	public bool IsCardEffectDebug
	{
		 get { } //Length: 0
	}

	public bool get_IsCardEffectDebug() { }

	[NullableContext(1)]
	public IReadOnlyList<IBattleCardEffectUIData> GetBattleCardEffects(IBattleCard battleCard) { }

}

