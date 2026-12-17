namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ChampionLabel : BaseElement
{
	[SerializeField]
	private GameObject notChampionState; //Field offset: 0x30
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x38

	public ChampionLabel() { }

	public virtual void OnCreate() { }

	public void Setup(string warId) { }

}

