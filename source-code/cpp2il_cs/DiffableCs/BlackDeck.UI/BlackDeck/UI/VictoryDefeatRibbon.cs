namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class VictoryDefeatRibbon : MonoBehaviour
{
	[Header("Ribbon")]
	[SerializeField]
	public RectTransform ribbonRect; //Field offset: 0x20
	[SerializeField]
	[Space]
	public TMP_Text ribbonText; //Field offset: 0x28
	[SerializeField]
	[Space]
	public Image ribbonShadow; //Field offset: 0x30
	[SerializeField]
	public Image ribbonLine; //Field offset: 0x38
	[SerializeField]
	public CanvasGroup ribbonStars; //Field offset: 0x40
	[SerializeField]
	[Space]
	public CanvasGroup ribbonFX; //Field offset: 0x48
	[SerializeField]
	[Space]
	public float ribbonTargetPositionY; //Field offset: 0x50
	[SerializeField]
	[Space]
	public AnimationCurve animationCurve; //Field offset: 0x58
	[Header("Victory ribbon")]
	[SerializeField]
	[Space]
	public RectTransform swordRightRect; //Field offset: 0x60
	[SerializeField]
	public RectTransform swordLeftRect; //Field offset: 0x68
	[SerializeField]
	[Space]
	public List<Vector2> swordsStartPos; //Field offset: 0x70
	[SerializeField]
	public List<Vector2> swordsFinishPos; //Field offset: 0x78
	[Header("Defeat ribbon")]
	[SerializeField]
	[Space]
	public RectTransform penaltyIconRect; //Field offset: 0x80

	public VictoryDefeatRibbon() { }

	public void ResetElement() { }

}

