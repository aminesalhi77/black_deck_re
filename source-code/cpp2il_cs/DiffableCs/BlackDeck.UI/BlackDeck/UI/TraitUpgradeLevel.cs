namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TraitUpgradeLevel : BaseElement
{
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x30
	[SerializeField]
	private GameObject readyState; //Field offset: 0x38
	[SerializeField]
	private GameObject normalState; //Field offset: 0x40

	public TraitUpgradeLevel() { }

	public void Setup(bool isEmpty, bool isReady) { }

}

