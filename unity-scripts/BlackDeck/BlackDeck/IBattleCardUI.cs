using UnityEngine;

namespace BlackDeck;

public interface IBattleCardUI
{
	RectTransform Rect { get; }

	IBattleCardUILogic Logic { get; }

	IBattleCardUIFX FX { get; }

	Vector3 PositionOnDesk { get; set; }

	Vector2 ScaleDefault { get; set; }

	ConfigEnums.CardOrderEffectsType Order { get; set; }

	void Setup(IBattleCard card);

	void Release();
}
