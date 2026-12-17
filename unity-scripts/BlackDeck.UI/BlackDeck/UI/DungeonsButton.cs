using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class DungeonsButton : MonoBehaviour
{
	[SerializeField]
	private GameObject activeButton;

	[SerializeField]
	private GameObject lockedButton;

	[Space]
	[SerializeField]
	private TextMeshProUGUI lockText;

	private string ketEvent;

	private string lockTextRankCache;

	private string lockTextStageCache;

	private IFeatureRank _featureRank;

	private void Start()
	{
	}

	public void UpdateState()
	{
	}

	private void OnDestroy()
	{
	}
}
