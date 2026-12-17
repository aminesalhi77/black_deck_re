namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ConditionButton : BaseElement
{
	private readonly List<IPoolElement> _dynamicElements; //Field offset: 0x30
	[SerializeField]
	private Transform conditionContainer; //Field offset: 0x38
	[Nullable(2)]
	private IConfigShopPack _packConfig; //Field offset: 0x40

	public ConditionButton() { }

	public virtual void ResetElement() { }

	public void Setup(string packId) { }

	public void ShowInfoPopUp() { }

}

