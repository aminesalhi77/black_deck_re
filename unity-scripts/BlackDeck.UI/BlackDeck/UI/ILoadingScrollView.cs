namespace BlackDeck.UI;

public interface ILoadingScrollView
{
	bool IsLoadingPrev { get; }

	bool IsLoadingNext { get; }

	void LoadingStart();
}
