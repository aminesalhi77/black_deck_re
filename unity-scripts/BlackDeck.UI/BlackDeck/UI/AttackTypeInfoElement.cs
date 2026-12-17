using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class AttackTypeInfoElement : BaseElement
{
	[SerializeField]
	private TMP_Text attackTypeEffectText;

	private string _attackTypeEffectValue;

	private string _infoValue;

	private bool _isAttackTypeEffectTextNotNull;

	public override void OnCreate()
	{
	}

	public void Setup(string attackType, IReadOnlyList<string> elements)
	{
	}

	public void ShowInfo()
	{
	}
}
