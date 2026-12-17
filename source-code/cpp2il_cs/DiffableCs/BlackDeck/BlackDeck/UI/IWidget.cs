namespace BlackDeck.UI;

[NullableContext(1)]
public interface IWidget
{

	public RectTransform RectTransform
	{
		 get { } //Length: 0
	}

	public bool Visible
	{
		 get { } //Length: 0
	}

	public RectTransform get_RectTransform() { }

	public bool get_Visible() { }

	public void Hide() { }

	public void Show() { }

}

