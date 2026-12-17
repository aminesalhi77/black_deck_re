namespace BlackDeck.UI;

public interface IBaseWindow : IPoolElement, ICleanNameProvider
{

	public bool Visible
	{
		 get { } //Length: 0
	}

	public TimeSpan WindowLiveTime
	{
		 get { } //Length: 0
	}

	public WindowType WindowType
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public void AddData(WindowData data) { }

	public void DisableCanvases() { }

	public void EnableCanvases() { }

	public void FastHide() { }

	public bool get_Visible() { }

	public TimeSpan get_WindowLiveTime() { }

	public WindowType get_WindowType() { }

	public void Hide(bool animated = true) { }

	public void OnBack() { }

	public void OnVisible() { }

	public void SetAsLastSibling() { }

	public void SetOrderCanvases(int order) { }

	[NullableContext(1)]
	public void SetParent(Transform parent, bool worldPositionStays = false) { }

	public void Show(bool animated = true, bool noUseTimeScale = false) { }

}

