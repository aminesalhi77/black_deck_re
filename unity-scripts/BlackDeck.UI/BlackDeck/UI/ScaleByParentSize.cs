using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

[ExecuteInEditMode]
public class ScaleByParentSize : MonoBehaviour
{
	[SerializeField]
	private RectTransform parent;

	[SerializeField]
	private Vector2 startSize;

	[Space]
	[SerializeField]
	private List<RectTransform> objects;

	private void OnEnable()
	{
	}

	private void UpdateScale()
	{
	}
}
