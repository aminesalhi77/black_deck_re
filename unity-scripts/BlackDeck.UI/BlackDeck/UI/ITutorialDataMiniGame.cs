using System;
using UnityEngine;

namespace BlackDeck.UI;

public interface ITutorialDataMiniGame
{
	RectTransform Rect { get; }

	Action OnHide { get; set; }
}
