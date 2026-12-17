using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TownHallCardClassItem : BaseElement
{
	[CompilerGenerated]
	private Action<ConfigEnums.CardClassType> m_OnItemSelected;

	[SerializeField]
	private ConfigEnums.CardClassType cardClass;

	[Space]
	[SerializeField]
	private Image selectStateImage;

	[SerializeField]
	private Image backImage;

	[Space]
	[SerializeField]
	private Sprite blackBackSprite;

	[SerializeField]
	private Sprite silverBackSprite;

	[SerializeField]
	private Sprite goldBackSprite;

	[Space]
	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text maxLevelText;

	[SerializeField]
	private TMP_Text bonusText;

	[SerializeField]
	[Space]
	private RectTransform particleRectTransform;

	private const string LevelTextFormat = "{0}/{1}";

	private const string SilverBonusTextFormat = "<voffset=-0.05em><sprite color=#d9dfe9 name=Heart></voffset> +{0}%";

	private const string GoldBonusTextFormat = "<voffset=-0.05em><sprite color=#fdff89 name=Heart></voffset><color=#fdff89> +{0}%";

	private const int GoldBackLevel = 5;

	public ConfigEnums.CardClassType CardClass => ConfigEnums.CardClassType.None;

	public RectTransform ParticleRectTransform => null;

	public event Action<ConfigEnums.CardClassType> OnItemSelected
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Setup(IDataModelCardClass? classData)
	{
	}

	public override void ResetElement()
	{
	}

	public void EnableSelectStateImage(bool isEnable)
	{
	}

	public void SelectCardClassItemTap()
	{
	}
}
