using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SubscriptionBonusLabel : BaseElement
{
	public struct Data
	{
		public bool isGoldenText;

		public string spriteName;

		public string text;
	}

	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text label;

	public TMP_Text Label => null;

	public void Setup(string spriteName, string text)
	{
	}

	public void Setup(Data data)
	{
	}

	public override void ResetElement()
	{
	}
}
