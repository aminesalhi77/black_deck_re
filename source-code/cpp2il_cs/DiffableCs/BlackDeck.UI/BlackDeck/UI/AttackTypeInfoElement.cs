namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AttackTypeInfoElement : BaseElement
{
	[SerializeField]
	private TMP_Text attackTypeEffectText; //Field offset: 0x30
	private string _attackTypeEffectValue; //Field offset: 0x38
	private string _infoValue; //Field offset: 0x40
	private bool _isAttackTypeEffectTextNotNull; //Field offset: 0x48

	public AttackTypeInfoElement() { }

	public virtual void OnCreate() { }

	public void Setup(string attackType, IReadOnlyList<String> elements) { }

	public void ShowInfo() { }

}

