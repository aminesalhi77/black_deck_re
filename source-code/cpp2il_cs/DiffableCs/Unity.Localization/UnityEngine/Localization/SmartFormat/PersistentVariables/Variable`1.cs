namespace UnityEngine.Localization.SmartFormat.PersistentVariables;

[Nullable(0)]
[NullableContext(1)]
public class Variable : IVariableValueChanged, IVariable
{
	[SerializeField]
	private T m_Value; //Field offset: 0x0
	[CompilerGenerated]
	private Action<IVariable> ValueChanged; //Field offset: 0x0

	public override event Action<IVariable> ValueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public T Value
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public Variable`1() { }

	[CompilerGenerated]
	public override void add_ValueChanged(Action<IVariable> value) { }

	public T get_Value() { }

	public override object GetSourceValue(ISelectorInfo _) { }

	[CompilerGenerated]
	public override void remove_ValueChanged(Action<IVariable> value) { }

	private void SendValueChangedEvent() { }

	public void set_Value(T value) { }

	public virtual string ToString() { }

}

