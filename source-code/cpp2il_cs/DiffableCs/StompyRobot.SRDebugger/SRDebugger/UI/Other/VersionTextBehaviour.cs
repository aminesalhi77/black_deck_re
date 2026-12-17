namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class VersionTextBehaviour : SRMonoBehaviourEx
{
	public string Format; //Field offset: 0x30
	[RequiredField]
	public Text Text; //Field offset: 0x38

	public VersionTextBehaviour() { }

	protected virtual void Start() { }

}

