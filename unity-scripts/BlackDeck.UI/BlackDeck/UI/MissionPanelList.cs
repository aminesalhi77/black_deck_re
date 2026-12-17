using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MissionPanelList : MonoBehaviour
{
	[SerializeField]
	private RectTransform container;

	[SerializeField]
	private ScrollRect scrollRect;

	protected List<MissionPanel> missionPanels;

	public List<MissionPanel> MissionPanels => null;

	public void Setup(IEnumerable<IDataModelMission> missions, IEnumerable<IDataModelMission> rawMissions, bool resetScroll = true)
	{
	}

	public void ResetElement()
	{
	}
}
