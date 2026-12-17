namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerDot : PoolElement
{
	[SerializeField]
	private Sprite dotEnable; //Field offset: 0x50
	[SerializeField]
	private Sprite dotDisable; //Field offset: 0x58
	[SerializeField]
	[Space]
	private Image dot; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject bestPanel; //Field offset: 0x68
	[SerializeField]
	private GameObject lastPanel; //Field offset: 0x70
	private TowerDotState _currentType; //Field offset: 0x78

	public TowerDot() { }

	private void Best() { }

	private void Disable() { }

	private void Enable() { }

	private void Last() { }

	public virtual void OnReturnToPool() { }

	public void SetType(TowerDotState type) { }

}

