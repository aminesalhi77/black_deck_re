namespace BlackDeck.Config;

public class ConfigCompensationGlobal : ConfigCompensationBase, IConfigCompensationGlobal, IConfigCompensationBase
{
	[SerializeField]
	private int minRank; //Field offset: 0x1C

	public override int MinRank
	{
		 get { } //Length: 8
	}

	public ConfigCompensationGlobal() { }

	public override int get_MinRank() { }

}

