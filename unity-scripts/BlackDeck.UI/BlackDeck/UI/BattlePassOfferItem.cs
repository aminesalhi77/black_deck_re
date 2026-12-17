using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BattlePassOfferItem : BaseElement
{
	[SerializeField]
	private float spacing;

	[SerializeField]
	private OfferItem itemView;

	[SerializeField]
	private TMP_Text purchaseText;

	[SerializeField]
	private RectTransform levelsParent;

	[SerializeField]
	private DownloadImage levelIcon;

	[SerializeField]
	private Vector2 iconSize;

	[SerializeField]
	private float offset;

	private IFeatureBattlePass _featureBattlePass;

	private IDataModelItem _item;

	private readonly List<ImageElement> _levelsElements;

	public void Setup(IDataModelItem item)
	{
	}

	public void OnTap()
	{
	}

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}
}
