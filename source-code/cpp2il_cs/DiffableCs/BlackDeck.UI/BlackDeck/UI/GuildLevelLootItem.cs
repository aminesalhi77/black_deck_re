namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildLevelLootItem : GameItem
{
	[SerializeField]
	private GameObject collectedState; //Field offset: 0x158
	[SerializeField]
	private GameObject collectedMarkState; //Field offset: 0x160

	public GuildLevelLootItem() { }

	public virtual void ResetElement() { }

	public void SetCollectedMarkState(bool isCollected) { }

	public void SetCollectedState(bool isCollected) { }

}

