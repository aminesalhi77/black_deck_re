using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ShopPanel : PoolElement
{
	[SerializeField]
	private TextMeshProUGUI label;

	[SerializeField]
	private Transform shopPacksParent;

	[SerializeField]
	private GameObject labelBar;

	[SerializeField]
	private GridLayoutGroup gridLayout;

	private int _defaultConstraintCount;

	private Vector2 _defaultCellSize;

	public Transform GetShopPacksParent => null;

	public void SetActiveTopBar(bool state)
	{
	}

	public void SetLabel(string text)
	{
	}

	public void SetContentCount(int length)
	{
	}

	public override void OnReturnToPool()
	{
	}
}
