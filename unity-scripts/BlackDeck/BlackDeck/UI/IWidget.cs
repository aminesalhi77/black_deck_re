using UnityEngine;

namespace BlackDeck.UI;

public interface IWidget
{
	RectTransform RectTransform { get; }

	bool Visible { get; }

	void Show();

	void Hide();
}
