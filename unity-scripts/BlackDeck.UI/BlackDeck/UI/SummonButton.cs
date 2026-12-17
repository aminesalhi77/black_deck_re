using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SummonButton : BaseElement
{
	public enum ColorEnum
	{
		Yellow = 0,
		Green = 2,
		Blue = 4,
		Gray = 6
	}

	public const string SkipTicketPrice = "skip_ticket";

	public const string AdRewardPrice = "ad_reward";

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text priceText;

	[SerializeField]
	private Image adRewardIcon;

	[SerializeField]
	private Image adSkipTicketIcon;

	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	private UnityEvent onClickForceChip;

	[SerializeField]
	[Space]
	private GameObject lightFX;

	[SerializeField]
	private List<Image> buttonImage;

	[SerializeField]
	private List<Sprite> colors;

	private bool _isAvailableAdRewardState;

	private bool _isChip;

	private string _nameStr;

	private string _priceStr;

	private bool _isSetColor;

	private ColorEnum _color;

	private bool _isSetLight;

	private bool _isLight;

	private UnityEvent _onClick;

	private UnityEvent _onClickForceChip;

	public bool IsChip => false;

	public ColorEnum ButtonColor => ColorEnum.Yellow;

	public UnityEvent OnClick => null;

	public UnityEvent OnClickForceChip => null;

	public override void OnCreate()
	{
	}

	public void Setup(bool isChip, string nameStr, string priceStr = "")
	{
	}

	public void Setup(SummonButton otherButton)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetColor(ColorEnum color)
	{
	}

	public void SetLight(bool state)
	{
	}
}
