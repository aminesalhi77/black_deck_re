using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleCardEffectInfoPanel : MonoBehaviour
{
	private readonly List<IPoolElement> _dynamicItems;

	[SerializeField]
	private CardTitlePanel cardTitlePanel;

	[SerializeField]
	private BattleCardEffectButtonPanel buttonPanel;

	[SerializeField]
	private GameObject cardInfo;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	private UnitTypeIcon unitTypeIcon;

	[SerializeField]
	private ScrollRect scrollRect;

	private IReadOnlyList<IBattleCardEffectUIData> _effectsData;

	private IFeatureCardEffectInfo _featureCardEffectInfo;

	private IFeatureCardCollection _featureCardCollection;

	public IBattleCard BattleCardData { get; private set; }

	public void Setup(IBattleCard battleCard)
	{
	}

	public void Reset()
	{
	}

	public void ToggleState()
	{
	}

	private void SetState(bool isEffectInfo)
	{
	}

	private void SetupInfoPanel()
	{
	}

	private void SetupEffects(ConfigEnums.AbilityEffectQualityType effectQualityType)
	{
	}

	private BattleCardEffectInfoTitleRow CreateHeader(Color color, string text)
	{
		return null;
	}
}
