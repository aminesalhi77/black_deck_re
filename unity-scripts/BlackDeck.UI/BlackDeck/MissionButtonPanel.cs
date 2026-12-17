using BlackDeck.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck;

public class MissionButtonPanel : BaseElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TextMeshProUGUI description;

	[SerializeField]
	private GameObject goldView;

	[SerializeField]
	private GameObject root;

	[SerializeField]
	private RectTransform rootPosition;

	[SerializeField]
	private float rootPositionYBase;

	[SerializeField]
	private float rootPositionY;

	[SerializeField]
	private Image light;

	[SerializeField]
	[Header("Shine Animation")]
	private RectTransform shineMaskRect;

	[SerializeField]
	private RectTransform shineRect;

	[SerializeField]
	private Image shineImage;

	private IFeatureMissions _featureMissions;

	private IFeatureAlerts _featureAlerts;

	private IFeaturePlayer _featurePlayer;

	private Sequence _sequence;

	private Sequence _shineSequance;

	private Sequence _shineFadeSequance;

	private float _shineSpeed;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void LightAnimation()
	{
	}

	private void ShineAnimation()
	{
	}

	private void OnRankChanged(int rank)
	{
	}

	private void OnMissionsChanged()
	{
	}

	public void OnClick()
	{
	}
}
