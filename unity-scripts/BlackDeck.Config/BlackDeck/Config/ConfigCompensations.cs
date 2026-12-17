using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigCompensation", menuName = "ScriptableObject/Compensation/ConfigCompensation")]
public class ConfigCompensations : BaseConfig, IConfigCompensations
{
	[SerializeField]
	private List<ConfigCompensation> compensations;

	public IReadOnlyList<IConfigCompensation> Compensations => null;
}
