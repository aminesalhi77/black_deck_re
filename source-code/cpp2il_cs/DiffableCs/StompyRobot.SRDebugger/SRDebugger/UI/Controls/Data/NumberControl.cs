namespace SRDebugger.UI.Controls.Data;

[Nullable(0)]
[NullableContext(1)]
public class NumberControl : DataBoundControl
{
	[NullableContext(0)]
	internal struct ValueRange
	{
		public double MaxValue; //Field offset: 0x0
		public double MinValue; //Field offset: 0x8

	}

	private static readonly Type[] IntegerTypes; //Field offset: 0x0
	private static readonly Type[] DecimalTypes; //Field offset: 0x8
	public static readonly Dictionary<Type, ValueRange> ValueRanges; //Field offset: 0x10
	private string _lastValue; //Field offset: 0x68
	private Type _type; //Field offset: 0x70
	public GameObject[] DisableOnReadOnly; //Field offset: 0x78
	public SRNumberButton DownNumberButton; //Field offset: 0x80
	[RequiredField]
	public SRNumberSpinner NumberSpinner; //Field offset: 0x88
	[RequiredField]
	public Text Title; //Field offset: 0x90
	public SRNumberButton UpNumberButton; //Field offset: 0x98

	private static NumberControl() { }

	public NumberControl() { }

	public virtual bool CanBind(Type type, bool isReadOnly) { }

	protected double GetMaxValue(Type t) { }

	protected double GetMinValue(Type t) { }

	protected static bool IsDecimalType(Type t) { }

	protected static bool IsIntegerType(Type t) { }

	protected virtual void OnBind(string propertyName, Type t) { }

	private void OnValueChanged(string newValue) { }

	protected virtual void OnValueUpdated(object newValue) { }

	protected virtual void Start() { }

}

