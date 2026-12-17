namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AltarBattleCard : GodBattleCard
{
	[SerializeField]
	private AltarCardState altarCardState; //Field offset: 0xE0
	[SerializeField]
	private AbilityProgressPanel progressPanel; //Field offset: 0xE8
	[SerializeField]
	private TutorialAltarItem tutorialItem; //Field offset: 0xF0

	public AltarBattleCard() { }

	public virtual void ResetElement() { }

	public void SetIsAlly(bool isAlly) { }

	public void SetProgress(int counter, int totalCount) { }

	public virtual void Setup(IBattleCard card) { }

	protected virtual void SetupImage(string cardID) { }

}

