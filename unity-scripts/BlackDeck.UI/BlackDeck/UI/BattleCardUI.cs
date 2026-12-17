using UnityEngine;

namespace BlackDeck.UI;

[RequireComponent(typeof(BattleCardUIButton))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(BattleCardUIFields))]
public class BattleCardUI : CardBaseUI, IBattleCardUI
{
	private BattleCardUILogic _logic;

	private BattleCardUIFX _fx;

	public IFeatureBattle FeatureBattle;

	private IFeatureAdRewards _featureAdRewards;

	public BattleCardUIFields Fields { get; private set; }

	public BattleCardUIButton Button { get; private set; }

	public IBattleCardUILogic Logic => null;

	public IBattleCardUIFX FX => null;

	public Vector3 PositionOnDesk { get; set; }

	public Vector2 ScaleDefault { get; set; }

	public ConfigEnums.CardOrderEffectsType Order { get; set; }

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public virtual void Setup(IBattleCard card)
	{
	}

	public void Release()
	{
	}

	public virtual void OnTap()
	{
	}

	public virtual void OnPress()
	{
	}

	protected override bool RarityFrameVisible()
	{
		return false;
	}
}
