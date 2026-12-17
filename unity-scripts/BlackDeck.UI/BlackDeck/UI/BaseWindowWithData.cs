namespace BlackDeck.UI;

public abstract class BaseWindowWithData<TData> : BaseWindow where TData : notnull, WindowData
{
	public virtual bool IsDataCanBeNull => false;

	public TData _data { get; protected set; }

	public override void Show(bool animated = true, bool noUseTimeScale = false)
	{
	}

	public override void AddData(WindowData data)
	{
	}

	protected override void ResetWindow()
	{
	}
}
