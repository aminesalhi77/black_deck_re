using BlackDeck.UI;

namespace BlackDeck;

public class WindowOrderData
{
	public IBaseWindow Window { get; }

	public WindowData WindowData { get; }

	public int Order { get; }

	public ConfigEnums.WindowOpenWhen Condition { get; }

	public bool NoUseTimeScale { get; }

	public bool Completed { get; set; }

	public WindowOrderData(IBaseWindow window, WindowData windowData, int order, ConfigEnums.WindowOpenWhen condition, bool noUseTimeScale = false)
	{
	}
}
