using UnityEngine;

namespace BlackDeck.UI;

public class EmptyCard : BaseElement
{
	[SerializeField]
	private CanvasGroup normalState;

	[SerializeField]
	private CanvasGroup lockState;

	[SerializeField]
	private CanvasGroup centerMiddleStarState;

	[SerializeField]
	private CanvasGroup leftTopStarState;

	[SerializeField]
	private CanvasGroup rightTopStarState;

	[SerializeField]
	private CanvasGroup rightBottomStarState;

	[SerializeField]
	private CanvasGroup leftBottomStarState;

	private bool _isNormalState;

	private bool _isLockState;

	private bool _isStarState;

	private int _starCount;

	public override void ResetElement()
	{
	}

	public void SetNormalState()
	{
	}

	public void SetLockState()
	{
	}

	public void SetStarState(int starCount)
	{
	}

	private void UpdateState()
	{
	}
}
