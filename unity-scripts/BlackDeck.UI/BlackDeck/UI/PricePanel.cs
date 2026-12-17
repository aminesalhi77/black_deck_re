using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class PricePanel : BaseElement
{
	[CompilerGenerated]
	private static Action<PricePanel> m_OnPlus;

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text countText;

	[SerializeField]
	private string countGoodString;

	[SerializeField]
	private string countBadString;

	private IResourcePrice _resourcePrice;

	public IResourcePrice ResourcePrice => null;

	public static event Action<PricePanel> OnPlus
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

	public void Setup(IResourcePrice resourcePrice)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnPlusTap()
	{
	}
}
