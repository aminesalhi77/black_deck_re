namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CodeContainerJint", menuName = "ScriptableObject/Code/CodeContainerJint", order = 1)]
[Nullable(0)]
[NullableContext(1)]
public class CodeContainerJint : BaseConfig, ICodeContainerJint
{
	[SerializeField]
	private string code; //Field offset: 0x18

	public override string Code
	{
		 get { } //Length: 8
	}

	public CodeContainerJint() { }

	public override string get_Code() { }

}

