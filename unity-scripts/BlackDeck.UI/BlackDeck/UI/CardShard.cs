using UnityEngine;

namespace BlackDeck.UI;

[ExecuteInEditMode]
public class CardShard : PoolElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private RarityFrame rarityFrame;

	[SerializeField]
	private GameObject shadowState;

	[SerializeField]
	private RectTransform shadowRect;

	[SerializeField]
	[Space]
	private RectTransform transformRect;

	private bool _isShadow;

	public void Setup(IConfigCard configCard, bool isShadow = true)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateUI()
	{
	}
}
