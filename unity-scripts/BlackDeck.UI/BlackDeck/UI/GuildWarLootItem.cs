using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarLootItem : LootItem
{
	[Header("MVP")]
	[SerializeField]
	private GameObject mvpPanel;

	[SerializeField]
	private Image mvpBackImage;

	[SerializeField]
	private TMP_Text mvpText;

	public void SetMvpPanel(string text, Sprite backSprite)
	{
	}

	public override void ResetElement()
	{
	}
}
