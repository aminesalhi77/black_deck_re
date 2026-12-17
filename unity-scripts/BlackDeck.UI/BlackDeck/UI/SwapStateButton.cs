using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class SwapStateButton : DefaultButton
{
	[SerializeField]
	[Space]
	protected List<GameObject> stateObject;

	private bool state;

	public bool State => false;

	protected override void Awake()
	{
	}

	public void SwapState(bool disableRayCast = true)
	{
	}

	public void SetState(bool isEnable)
	{
	}

	public void SwapState(bool state, bool disableRayCast = true)
	{
	}

	public void SwapStateOff(bool disableRayCast = true)
	{
	}

	public void SwapStateOn()
	{
	}

	public override void SetMaterialDirty()
	{
	}

	public override void SetVerticesDirty()
	{
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}
}
