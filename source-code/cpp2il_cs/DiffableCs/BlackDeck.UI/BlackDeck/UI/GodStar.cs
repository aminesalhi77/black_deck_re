namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodStar : BaseElement
{
	[SerializeField]
	private Image blackStarImage; //Field offset: 0x30
	[SerializeField]
	[Space]
	private GameObject petalsParent; //Field offset: 0x38
	[SerializeField]
	private List<Image> petals; //Field offset: 0x40
	[Nullable(2)]
	private Tween _promoteEffectTween; //Field offset: 0x48

	public int Count
	{
		 get { } //Length: 72
	}

	public GodStar() { }

	public int get_Count() { }

	public virtual void ResetElement() { }

	public void Setup(bool isHideClosedStars, int petalsCount, bool isShowPromoteEffect) { }

	private void ShowPromoteEffect(Image image) { }

}

