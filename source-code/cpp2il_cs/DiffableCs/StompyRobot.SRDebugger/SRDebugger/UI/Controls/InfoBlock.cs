namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
public class InfoBlock : SRMonoBehaviourEx
{
	[RequiredField]
	public Text Content; //Field offset: 0x30
	[RequiredField]
	public Text Title; //Field offset: 0x38

	public InfoBlock() { }

}

