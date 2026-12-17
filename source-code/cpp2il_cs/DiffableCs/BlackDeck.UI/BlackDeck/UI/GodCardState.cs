namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodCardState : BaseElement
{
	[SerializeField]
	private RectTransform animationCardRoot; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"target", "fallback"})]
	private ValueTuple<SpineAnimationCard, AnimationCardFallback> _godAnimationCard; //Field offset: 0x38

	public GodCardState() { }

	public virtual void ResetElement() { }

	public void Setup(string image) { }

}

