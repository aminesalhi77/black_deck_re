using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BattlePassLevelElement : PoolElement
{
	[SerializeField]
	private BattlePassRewardItem freeReward;

	[SerializeField]
	private BattlePassRewardItem defaultReward;

	[SerializeField]
	private BattlePassRewardItem premiumReward;

	[SerializeField]
	private BattlePassRewardItem freeZeroReward;

	[SerializeField]
	private BattlePassRewardItem defaultZeroReward;

	[SerializeField]
	private BattlePassRewardItem premiumZeroReward;

	[SerializeField]
	private BattlePassRewardItem chestReward;

	[SerializeField]
	private GameObject defaultLevelState;

	[SerializeField]
	private GameObject zeroLevelState;

	[SerializeField]
	private GameObject bonusLevelState;

	[SerializeField]
	private TMP_Text levelIndex;

	[SerializeField]
	private GameObject buyLevelPanel;

	[SerializeField]
	private GameObject bonusLevelPanel;

	[SerializeField]
	private GameObject lockedBackground;

	[SerializeField]
	private GameObject starIcon;

	[SerializeField]
	private GameObject blackGradient;

	[SerializeField]
	private GameObject goldGradient;

	[SerializeField]
	private GameObject bottomChain;

	public void Setup(BattlePassDynamicGridController controller)
	{
	}

	public void OnBuyLevelClicked()
	{
	}
}
