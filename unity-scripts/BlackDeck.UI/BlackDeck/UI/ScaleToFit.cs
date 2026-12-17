using UnityEngine;

namespace BlackDeck.UI;

[ExecuteInEditMode]
public class ScaleToFit : MonoBehaviour
{
	private enum FitMode
	{
		Height = 0,
		Width = 1
	}

	[SerializeField]
	private FitMode fitMode;

	[SerializeField]
	private float designWidth;

	[SerializeField]
	private float designHeight;

	private RectTransform _rect;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void CalculateAndApplyScaling()
	{
	}
}
