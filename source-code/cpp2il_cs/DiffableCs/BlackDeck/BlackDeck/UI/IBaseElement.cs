namespace BlackDeck.UI;

[NullableContext(1)]
public interface IBaseElement : ICreatable
{

	public RectTransform Rect
	{
		 get { } //Length: 0
	}

	public RectTransform get_Rect() { }

	public void ResetElement() { }

	public void SetName(string value) { }

	public string ToString() { }

}

