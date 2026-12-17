using UnityEngine;

namespace BlackDeck.UI;

public class DropItem : PoolElement
{
	[SerializeField]
	private ArtifactCard artifactCard;

	[SerializeField]
	private DropStat[] stats;

	[SerializeField]
	private GameObject lineState;

	[SerializeField]
	private GameObject bottomState;

	[SerializeField]
	private GameObject bottomLineState;

	public void Setup(IDataModelEquipment equipment, bool isLine, string customName = "")
	{
	}
}
