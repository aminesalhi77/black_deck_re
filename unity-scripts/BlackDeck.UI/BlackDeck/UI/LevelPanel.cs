using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LevelPanel : BaseElement
{
	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text progressText;

	[SerializeField]
	private CanvasGroup sliderState;

	[SerializeField]
	private CanvasGroup normalState;

	[SerializeField]
	private CanvasGroup maxLevelState;

	[SerializeField]
	private DefaultButton sliderButton;

	[SerializeField]
	private Slider slider;

	private IFeatureCardLevelUp _featureCardLevelUp;

	private bool _isShowProgress;

	public void Setup(IDeckCard cardData, bool isShowProgress)
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowLevelInfo()
	{
	}

	public void ShowSliderInfo()
	{
	}

	private void ShowInfo()
	{
	}
}
