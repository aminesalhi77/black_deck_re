using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GradientScrollEffect : MonoBehaviour
{
	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private UIGradient gradient;

	[SerializeField]
	private Color[] colors;

	[SerializeField]
	private bool isDirected;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnValueChangedHandler(Vector2 value)
	{
	}

	private void UpdateScrollPosition(float value)
	{
	}
}
