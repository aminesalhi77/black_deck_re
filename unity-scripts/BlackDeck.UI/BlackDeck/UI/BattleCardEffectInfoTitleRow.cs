using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleCardEffectInfoTitleRow : PoolElement
{
	[SerializeField]
	private Image[] background;

	[SerializeField]
	private TMP_Text label;

	public Color BackgroundColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public string Text
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
