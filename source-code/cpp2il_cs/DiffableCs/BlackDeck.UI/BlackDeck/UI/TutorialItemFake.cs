namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialItemFake : TutorialItem
{
	[SerializeField]
	[Space]
	private List<GameObject> enableTutorialElements; //Field offset: 0xA0

	public TutorialItemFake() { }

	public virtual void Activate(IConfigTutorialItem item, bool canInteract, int order) { }

	public virtual void Deactivate() { }

}

