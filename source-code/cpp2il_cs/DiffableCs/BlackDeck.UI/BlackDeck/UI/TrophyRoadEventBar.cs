namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadEventBar : BaseElement
{
	[SerializeField]
	private Slider eventProgressSlider; //Field offset: 0x30
	[SerializeField]
	private GameObject uncompletedState; //Field offset: 0x38
	[SerializeField]
	private GameObject completedState; //Field offset: 0x40

	public TrophyRoadEventBar() { }

	public virtual void ResetElement() { }

	public void Setup(float progressValue) { }

}

