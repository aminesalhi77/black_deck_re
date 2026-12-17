using UnityEngine;

namespace BlackDeck.UI;

public class AdButton : LootItem
{
	[SerializeField]
	private CanvasGroup animationState;

	[SerializeField]
	private GameObject adSkipTicketLabel;

	[SerializeField]
	private GameObject adRewardLabel;

	private IFeatureAdRewards _featureAdRewards;

	private IConfigAdRewardsBattleRewardLoot _adRewardLoot;

	private bool _isActive;

	private SourceData _source;

	private const float ChangeAnimationDuration = 0.3f;

	private IDataModelItem _reward;

	public override void OnCreate()
	{
	}

	public void Setup(IConfigAdRewardsBattleRewardLoot adRewardLoot, int seed, SourceData source, bool isChangeState)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	public override void ShowInfo(ConfigEnums.CardInfoPage page = ConfigEnums.CardInfoPage.None)
	{
	}

	public void StartChangeAnimation()
	{
	}

	private void ProgressChangeAnimation()
	{
	}
}
