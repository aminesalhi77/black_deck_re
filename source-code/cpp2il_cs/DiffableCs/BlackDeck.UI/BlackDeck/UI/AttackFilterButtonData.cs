namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AttackFilterButtonData
{
	[SerializeField]
	private AttackTypes attackType; //Field offset: 0x10
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x18

	public AttackTypes AttackType
	{
		 get { } //Length: 8
	}

	public SwapStateButton Button
	{
		 get { } //Length: 8
	}

	public AttackFilterButtonData() { }

	public AttackTypes get_AttackType() { }

	public SwapStateButton get_Button() { }

}

