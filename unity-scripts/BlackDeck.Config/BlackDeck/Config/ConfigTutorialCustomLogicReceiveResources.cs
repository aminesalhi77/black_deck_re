using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CustomLogic_ReceiveResources", menuName = "ScriptableObject/Tutorial/CustomLogic/ReceiveResources")]
public class ConfigTutorialCustomLogicReceiveResources : ConfigTutorialCustomLogicBase
{
	[SerializeField]
	private List<ResourceCount> resources;

	public List<ResourceCount> Resources => null;
}
