using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TowerDot : PoolElement
{
	[SerializeField]
	private Sprite dotEnable;

	[SerializeField]
	private Sprite dotDisable;

	[Space]
	[SerializeField]
	private Image dot;

	[Space]
	[SerializeField]
	private GameObject bestPanel;

	[SerializeField]
	private GameObject lastPanel;

	private TowerDotState _currentType;

	public void SetType(TowerDotState type)
	{
	}

	private void Enable()
	{
	}

	private void Disable()
	{
	}

	private void Best()
	{
	}

	private void Last()
	{
	}

	public override void OnReturnToPool()
	{
	}
}
