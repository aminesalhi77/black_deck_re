using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class VictoryDefeatRibbon : MonoBehaviour
{
	[SerializeField]
	[Header("Ribbon")]
	public RectTransform ribbonRect;

	[Space]
	[SerializeField]
	public TMP_Text ribbonText;

	[Space]
	[SerializeField]
	public Image ribbonShadow;

	[SerializeField]
	public Image ribbonLine;

	[SerializeField]
	public CanvasGroup ribbonStars;

	[SerializeField]
	[Space]
	public CanvasGroup ribbonFX;

	[SerializeField]
	[Space]
	public float ribbonTargetPositionY;

	[SerializeField]
	[Space]
	public AnimationCurve animationCurve;

	[SerializeField]
	[Space]
	[Header("Victory ribbon")]
	public RectTransform swordRightRect;

	[SerializeField]
	public RectTransform swordLeftRect;

	[Space]
	[SerializeField]
	public List<Vector2> swordsStartPos;

	[SerializeField]
	public List<Vector2> swordsFinishPos;

	[Header("Defeat ribbon")]
	[SerializeField]
	[Space]
	public RectTransform penaltyIconRect;

	public void ResetElement()
	{
	}
}
