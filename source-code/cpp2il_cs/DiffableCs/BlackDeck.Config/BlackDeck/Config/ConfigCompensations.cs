namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigCompensation", menuName = "ScriptableObject/Compensation/ConfigCompensation")]
[Nullable(0)]
[NullableContext(1)]
public class ConfigCompensations : BaseConfig, IConfigCompensations
{
	[SerializeField]
	private List<ConfigCompensation> compensations; //Field offset: 0x18

	public override IReadOnlyList<IConfigCompensation> Compensations
	{
		 get { } //Length: 8
	}

	public ConfigCompensations() { }

	public override IReadOnlyList<IConfigCompensation> get_Compensations() { }

}

