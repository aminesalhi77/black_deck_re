using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardFragmentItem : PoolElement
{
	[CompilerGenerated]
	private static Action<CardFragmentItem> m_SelectCardFragmentAction;

	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private Image borderImage;

	[SerializeField]
	private Image selectedImage;

	[SerializeField]
	private GameObject infoButton;

	[SerializeField]
	[Space]
	private TMP_Text countText;

	private IConfigCard _configCard;

	public IConfigCard ConfigCard => null;

	public static event Action<CardFragmentItem> SelectCardFragmentAction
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

	public override void ResetElement()
	{
	}

	public void Setup(IConfigCard configCard, Color borderColor, string cardSpriteName, string countString)
	{
	}

	public void EnableSelectedState(bool isEnable)
	{
	}

	public void CardFragmentOnClick()
	{
	}

	public void OnInfoTap()
	{
	}
}
