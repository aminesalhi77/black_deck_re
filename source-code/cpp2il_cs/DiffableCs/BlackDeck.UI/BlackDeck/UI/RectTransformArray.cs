namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RectTransformArray : IRectTransformArray
{
	[SerializeField]
	private List<RectTransform> rectTransforms; //Field offset: 0x10

	public override IReadOnlyList<RectTransform> RectTransforms
	{
		 get { } //Length: 8
	}

	public RectTransformArray() { }

	public override IReadOnlyList<RectTransform> get_RectTransforms() { }

}

