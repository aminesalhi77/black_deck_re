using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackDeck.UI;

public class UnlockedPopUp : BaseWindow
{
	[SerializeField]
	private GameObject nextButtonState;

	[SerializeField]
	private GameObject goButtonState;

	[SerializeField]
	private GameObject backButtonState;

	[SerializeField]
	protected HorizontalScrollSnap scrollSnap;

	protected IFeatureUnlock FeatureUnlock;

	private int _previousPage;

	private bool _isOpen;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	protected override void ResetWindow()
	{
	}

	public virtual void OnPageChanged()
	{
	}

	public void OnBackPageTap()
	{
	}

	public void OnNextPageTap()
	{
	}
}
