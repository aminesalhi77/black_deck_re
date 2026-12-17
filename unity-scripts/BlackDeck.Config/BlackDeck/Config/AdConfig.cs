using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AdConfig", menuName = "ScriptableObject/Configs/AdConfig", order = 0)]
public class AdConfig : BaseConfig, IAdConfig
{
	[SerializeField]
	private int afterBattleButtonsDelayMilliseconds;

	[SerializeField]
	private int redealHideAutoplayDelayMilliseconds;

	[SerializeField]
	private int adResurrectAutoplayDelayMilliseconds;

	[SerializeField]
	private float adResurrectMaxCardPowerRatio;

	public int AfterBattleButtonsDelayMilliseconds => 0;

	public int RedealHideAutoplayDelayMilliseconds => 0;

	public int AdResurrectAutoplayDelayMilliseconds => 0;

	public float AdResurrectMaxCardPowerRatio => 0f;
}
