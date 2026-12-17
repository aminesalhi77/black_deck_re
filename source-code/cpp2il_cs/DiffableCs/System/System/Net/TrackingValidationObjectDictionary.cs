namespace System.Net;

[DefaultMember("Item")]
internal sealed class TrackingValidationObjectDictionary : StringDictionary
{
	public sealed class ValidateAndParseValue : MulticastDelegate
	{

		public ValidateAndParseValue(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(object valueToValidate, AsyncCallback callback, object object) { }

		public override object EndInvoke(IAsyncResult result) { }

		public override object Invoke(object valueToValidate) { }

	}

	private readonly Dictionary<String, ValidateAndParseValue> _validators; //Field offset: 0x18
	private Dictionary<String, Object> _internalObjects; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsChanged>k__BackingField; //Field offset: 0x28

	internal bool IsChanged
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	public virtual string Item
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal TrackingValidationObjectDictionary(Dictionary<String, ValidateAndParseValue> validators) { }

	public virtual void Add(string key, string value) { }

	public virtual void Clear() { }

	[CompilerGenerated]
	internal bool get_IsChanged() { }

	public virtual string get_Item(string key) { }

	internal object InternalGet(string key) { }

	internal void InternalSet(string key, object value) { }

	private void PersistValue(string key, string value, bool addValue) { }

	public virtual void Remove(string key) { }

	[CompilerGenerated]
	internal void set_IsChanged(bool value) { }

	public virtual void set_Item(string key, string value) { }

}

