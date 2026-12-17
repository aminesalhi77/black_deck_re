namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CloudElement : PoolElement
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x50

	public CanvasGroup CanvasGroup
	{
		 get { } //Length: 8
	}

	public CloudElement() { }

	public CanvasGroup get_CanvasGroup() { }

}

