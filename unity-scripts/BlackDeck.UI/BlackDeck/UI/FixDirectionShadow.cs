using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

[RequireComponent(typeof(Shadow))]
public class FixDirectionShadow : BaseElement
{
	[SerializeField]
	private Shadow shadow;

	[SerializeField]
	[Space]
	private float _offsetX;

	[SerializeField]
	private float _offsetY;

	private bool _isEnabled;

	public void EnableShadow(bool isEnabled)
	{
	}

	private void Update()
	{
	}

	public override void ResetElement()
	{
	}
}
