namespace BlackDeck;

[NullableContext(1)]
public interface IRectTransformArray
{

	public IReadOnlyList<RectTransform> RectTransforms
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<RectTransform> get_RectTransforms() { }

}

