namespace BlackDeck.UI;

public class DungeonShopButton : BaseElement
{
	[Nullable(1)]
	private IFeatureDungeons _featureDungeons; //Field offset: 0x30

	public DungeonShopButton() { }

	public virtual void OnCreate() { }

	public void OnShopTap() { }

}

