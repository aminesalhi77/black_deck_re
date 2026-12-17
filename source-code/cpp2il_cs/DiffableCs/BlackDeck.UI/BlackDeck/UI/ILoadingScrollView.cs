namespace BlackDeck.UI;

public interface ILoadingScrollView
{

	public bool IsLoadingNext
	{
		 get { } //Length: 0
	}

	public bool IsLoadingPrev
	{
		 get { } //Length: 0
	}

	public bool get_IsLoadingNext() { }

	public bool get_IsLoadingPrev() { }

	public void LoadingStart() { }

}

