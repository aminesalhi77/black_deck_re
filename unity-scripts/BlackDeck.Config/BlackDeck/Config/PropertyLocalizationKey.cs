using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class PropertyLocalizationKey : IPropertyLocalizationKey
{
	[SerializeField]
	private CardPropertyType property;

	[SerializeField]
	private string key;

	[SerializeField]
	private string leftValue;

	[SerializeField]
	private string rightValue;

	public CardPropertyType Property => CardPropertyType.None;

	public string Key => null;

	public string LeftValue => null;

	public string RightValue => null;
}
