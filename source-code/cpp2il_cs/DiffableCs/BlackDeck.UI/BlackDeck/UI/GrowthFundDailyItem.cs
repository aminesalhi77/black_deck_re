namespace BlackDeck.UI;

public class GrowthFundDailyItem : GrowthFundItem
{

	public GrowthFundDailyItem() { }

	public virtual void OnClaim() { }

	[NullableContext(1)]
	public virtual void Setup(GrowthFundItemController controller) { }

}

