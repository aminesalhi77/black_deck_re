namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RightMenuPanel : BaseMenuPanel
{
	[SerializeField]
	private WheelOfFortuneWidget wheelOfFortune; //Field offset: 0x60
	private IFeatureWheelOfFortune _featureWheelOfFortune; //Field offset: 0x68

	public RightMenuPanel() { }

	protected virtual bool IsNeedShow(GameObject go) { }

	public virtual void OnCreate() { }

}

