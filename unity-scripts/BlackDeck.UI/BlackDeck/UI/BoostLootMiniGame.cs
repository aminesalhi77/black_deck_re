using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BoostLootMiniGame : BaseLootMiniGame
{
	[Header("Boost")]
	[SerializeField]
	private TextMeshProUGUI _factorText;

	private const float SHOW_DURATION = 0.4f;

	protected override void SetupConfig()
	{
	}

	public Tween GetShowTween(Vector3 startPosition)
	{
		return null;
	}

	private void SetBoostText(IConfigLootFactorMiniGame lootFactor)
	{
	}
}
