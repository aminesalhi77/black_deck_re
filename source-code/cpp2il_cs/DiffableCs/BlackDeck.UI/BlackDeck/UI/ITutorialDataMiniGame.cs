namespace BlackDeck.UI;

[NullableContext(1)]
public interface ITutorialDataMiniGame
{

	public Action OnHide
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public RectTransform Rect
	{
		 get { } //Length: 0
	}

	public Action get_OnHide() { }

	public RectTransform get_Rect() { }

	public void set_OnHide(Action value) { }

}

