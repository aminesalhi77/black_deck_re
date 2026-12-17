using UnityEngine;
using UnityEngine.UIElements;

namespace BlackDeck.UI;

public class CircleLayout : MonoBehaviour
{
	[SerializeField]
	private NavigationMoveEvent.Direction direction;

	[SerializeField]
	private float radius;

	[SerializeField]
	private float offset;

	public void UpdateLayout()
	{
	}

	private void UpdateDirection(Transform child)
	{
	}

	private void OnValidate()
	{
	}
}
