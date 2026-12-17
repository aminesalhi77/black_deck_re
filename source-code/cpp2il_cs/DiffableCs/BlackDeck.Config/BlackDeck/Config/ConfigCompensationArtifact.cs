namespace BlackDeck.Config;

public class ConfigCompensationArtifact : ConfigCompensationBase, IConfigCompensationArtifact, IConfigCompensationBase
{
	[Nullable(1)]
	[SerializeField]
	private string setId; //Field offset: 0x20
	[SerializeField]
	private int countForCompensation; //Field offset: 0x28
	[SerializeField]
	private bool isEquipped; //Field offset: 0x2C

	public override int CountForCompensation
	{
		 get { } //Length: 8
	}

	public override bool IsEquipped
	{
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string SetId
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public ConfigCompensationArtifact() { }

	public override int get_CountForCompensation() { }

	public override bool get_IsEquipped() { }

	[NullableContext(1)]
	public override string get_SetId() { }

}

