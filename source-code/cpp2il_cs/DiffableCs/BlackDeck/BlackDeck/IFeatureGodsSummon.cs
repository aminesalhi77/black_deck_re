namespace BlackDeck;

public interface IFeatureGodsSummon : IFeature
{

	public bool CheckSummonGemPrice(int amount) { }

	public bool CheckSummonGemPrice10() { }

	public int GetSummonGemPrice() { }

	public int GetSummonGemPrice10() { }

	public UniTask<IReadOnlyList`1<ISummonItem>> Summon(int amount, ResourceType resource, int price, CancellationToken token) { }

}

