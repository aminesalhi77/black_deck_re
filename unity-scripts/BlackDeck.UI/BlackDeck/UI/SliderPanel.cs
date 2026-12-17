using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SliderPanel : BaseElement
{
	[Serializable]
	public class SliderPanelEvent : UnityEvent<int>
	{
	}

	[SerializeField]
	private Slider slider;

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private SwapStateButton incrementButton;

	[SerializeField]
	private SwapStateButton decrementButton;

	[SerializeField]
	private SwapStateButton maxButton;

	[SerializeField]
	private SliderPanelEvent onValueChanged;

	public SliderPanelEvent OnValueChanged => null;

	public int Value => 0;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Setup(int min, int max, int value)
	{
	}

	private void OnValueChangedHandler(float value)
	{
	}

	public void SetMax()
	{
	}

	public void Increment()
	{
	}

	public void Decrement()
	{
	}

	private void Redraw()
	{
	}
}
