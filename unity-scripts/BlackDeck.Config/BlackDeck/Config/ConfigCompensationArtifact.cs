using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigCompensationArtifact : ConfigCompensationBase, IConfigCompensationArtifact, IConfigCompensationBase
{
	[SerializeField]
	private string setId;

	[SerializeField]
	private int countForCompensation;

	[SerializeField]
	private bool isEquipped;

	public string SetId => null;

	public int CountForCompensation => 0;

	public bool IsEquipped => false;
}
