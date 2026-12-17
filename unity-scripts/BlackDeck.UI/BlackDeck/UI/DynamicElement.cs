using UnityEngine;

namespace BlackDeck.UI;

public abstract class DynamicElement<TView, TController> where TView : notnull, PoolElement where TController : notnull
{
	protected TController _controller;

	private TView _view;

	private bool _isView;

	private string _category;

	public TController Controller => default;

	public TView View => null;

	public bool IsView => false;

	public string Category => null;

	public bool IsHide { get; set; }

	public Vector2 Position { get; set; }

	public virtual void Setup(TController controller, string category = "")
	{
	}

	protected abstract void OnSetupView(TView view);

	protected abstract void OnResetView(TView view);

	public void SetupView(TView view)
	{
	}

	public void ResetView(TView view)
	{
	}
}
