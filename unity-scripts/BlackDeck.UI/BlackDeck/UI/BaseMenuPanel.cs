using System;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public abstract class BaseMenuPanel : BaseElement
{
	[SerializeField]
	private RectTransform menuContainer;

	[SerializeField]
	[Space]
	private GameObject menuExpandButton;

	[SerializeField]
	private GameObject menuCollapseButton;

	[SerializeField]
	private GameObject mainMenuRoll;

	[SerializeField]
	private BaseWindow window;

	[SerializeField]
	private int menuRollLimit;

	public RectTransform Container => null;

	public bool IsExpandMenu { get; private set; }

	protected virtual bool IsNeedShow(GameObject go)
	{
		return false;
	}

	private int VisibleChildCount()
	{
		return 0;
	}

	public void ExpandMenu()
	{
	}

	public void CollapseMenu()
	{
	}

	public void UpdateState()
	{
	}

	protected virtual void CheckCollapseMenu()
	{
	}

	private void Update()
	{
	}

	private bool IsPressedSelf(params GameObject[] targets)
	{
		return false;
	}
}
