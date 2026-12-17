using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class TextInputValidatorData
{
	[SerializeField]
	private TextInputType[] inputTypes;

	[SerializeField]
	private string specialChars;

	[SerializeField]
	private bool isSpaceAllow;

	public TextInputType[] InputTypes => null;

	public string SpecialChars => null;

	public bool IsSpaceAllow => false;
}
