namespace BlackDeck.UI;

public class GodStars : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	private List<GodStar> stars; //Field offset: 0x30

	public GodStars() { }

	public virtual void ResetElement() { }

	public void Setup(int rank, bool isShowPromoteEffect = false, bool isHidePromoteEffect = false) { }

	public void ShowInfoOnTap() { }

}

