using UnityEngine;

namespace BlackDeck.UI;

public interface IBaseElement : ICreatable
{
	RectTransform Rect { get; }

	new string ToString();

	void SetName(string value);

	void ResetElement();
}
