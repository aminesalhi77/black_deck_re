using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ExpProgressPanel : BaseElement
{
	[SerializeField]
	private Slider slider;

	[SerializeField]
	private Image fillBottom;

	[SerializeField]
	private Image fillTop;

	[SerializeField]
	private Color greenBottom;

	[SerializeField]
	private Color greenTop;

	[SerializeField]
	private Color yellowBottom;

	[SerializeField]
	private Color yellowTop;

	public Slider Slider => null;

	public float Value
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public void SetYellow(bool isYellow)
	{
	}

	public override void ResetElement()
	{
	}
}
