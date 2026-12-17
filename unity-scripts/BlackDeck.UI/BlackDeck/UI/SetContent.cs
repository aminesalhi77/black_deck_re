using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SetContent : PoolElement
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private GridLayoutGroup gridLayoutGroup;

	[SerializeField]
	private float otherSize;

	private readonly List<IDataModelEquipment> _slots;

	private bool _isVisible;

	public void Setup(IConfigSetEquipment configSetEquipment)
	{
	}

	public override void ResetElement()
	{
	}

	public void AddEquipment(IDataModelEquipment dataEquipment)
	{
	}

	public void UpdateSize()
	{
	}

	public void SetVisible(bool isVisible)
	{
	}
}
