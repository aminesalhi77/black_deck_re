namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigLuckyBoard", menuName = "ScriptableObject/Configs/ConfigLuckyBoard")]
[Nullable(0)]
[NullableContext(1)]
internal class ConfigLuckyBoard : BaseConfig, IConfigLuckyBoard
{
	[SerializeField]
	private Int32[] bestRewardSlots; //Field offset: 0x18

	public override IReadOnlyList<Int32> BestRewardSlots
	{
		 get { } //Length: 8
	}

	public ConfigLuckyBoard() { }

	public override IReadOnlyList<Int32> get_BestRewardSlots() { }

}

