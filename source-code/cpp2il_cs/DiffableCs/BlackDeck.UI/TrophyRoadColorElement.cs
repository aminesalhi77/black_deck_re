//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadColorElement : BaseElement
{
	[SerializeField]
	private Image mainColorImage; //Field offset: 0x30
	[SerializeField]
	private Image extraColor1Image; //Field offset: 0x38
	[SerializeField]
	private Image extraColor2Image; //Field offset: 0x40

	public TrophyRoadColorElement() { }

	public virtual void ResetElement() { }

	private void SetImageColor(Image image, Color color) { }

	public void Setup(IConfigTrophyRoad configTrophyRoad) { }

}

