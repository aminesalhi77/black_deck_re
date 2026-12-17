namespace BlackDeck.UI;

public class AscensionSoul : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	private ResourceView resourceView; //Field offset: 0x30

	public AscensionSoul() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(ResourceType resourceType, int amount) { }

}

