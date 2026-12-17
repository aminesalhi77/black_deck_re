namespace BlackDeck.UI;

public class StarController : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	[Space]
	private List<DownloadImage> StarsImage; //Field offset: 0x30

	public StarController() { }

	public virtual void ResetElement() { }

	public void SetState(int onStars) { }

}

