namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodBattleCard : BattleCardUI
{
	[SerializeField]
	private GodCardState godCardState; //Field offset: 0xD8

	public GodBattleCard() { }

	public virtual void ResetElement() { }

	protected virtual void SetupImage(string cardID) { }

}

