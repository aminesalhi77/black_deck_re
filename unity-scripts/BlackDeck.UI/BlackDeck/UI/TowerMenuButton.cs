using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TowerMenuButton : MonoBehaviour
{
	[Space]
	[SerializeField]
	private Material grayScale;

	[Space]
	[SerializeField]
	private Color greyColor;

	[SerializeField]
	private Color whiteColor;

	[Space]
	[SerializeField]
	private List<Sprite> buttonBackgroundYellow;

	[SerializeField]
	private List<Sprite> buttonBackgroundGrey;

	[SerializeField]
	[Space]
	private RectTransform towerRect;

	[SerializeField]
	private ParticlePlay towerLight;

	[SerializeField]
	private TimerBarUI towerTimer;

	[SerializeField]
	private TMP_Text towerLabel;

	[SerializeField]
	private TMP_Text towerLock;

	[SerializeField]
	private Image towerIcon;

	[SerializeField]
	private List<Image> towerBackground;

	private const string TowerKey = "TowerBTN";

	private IFeatureRank _featureRank;

	public void Setup()
	{
	}

	public void ResetElement()
	{
	}

	public void UpdateStateTower()
	{
	}

	private void SetState(bool state, Image icon, TMP_Text label, TMP_Text lockAt, List<Image> background = null, List<Sprite> spritesActive = null, List<Sprite> spritesDisable = null)
	{
	}

	private void ShowInfo(RectTransform rect, string id, IRankLock rank)
	{
	}

	public void OnClickTower()
	{
	}
}
