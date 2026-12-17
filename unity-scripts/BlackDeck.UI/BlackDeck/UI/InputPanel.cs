using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class InputPanel : BaseElement
{
	[SerializeField]
	private TMP_InputField inputField;

	[SerializeField]
	private TMP_Text charactersLeftText;

	private int _maxCharacters;

	[CompilerGenerated]
	private Action m_OnChanged;

	public string InputText => null;

	public TMP_InputField InputField => null;

	public event Action OnChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Setup(int maxCharacters, string inputText = "")
	{
	}

	public void OnInputChanged()
	{
	}

	public override void ResetElement()
	{
	}
}
