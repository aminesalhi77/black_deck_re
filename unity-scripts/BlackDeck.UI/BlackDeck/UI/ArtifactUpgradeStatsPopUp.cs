using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class ArtifactUpgradeStatsPopUp : InfoPopUp
{
	[Serializable]
	public class UpIcon
	{
		public Sprite sprite;

		public int level;

		public bool isLight;
	}

	[SerializeField]
	private Image icon;

	[SerializeField]
	private GameObject lightState;

	[SerializeField]
	private ArtifactUpgradeStats upgradeStats;

	[SerializeField]
	private UpIcon[] icons;

	public void Setup(IDataModelEquipment dataEquipment, int toLevel, RectTransform rect)
	{
	}

	protected override void ResetWindow()
	{
	}
}
