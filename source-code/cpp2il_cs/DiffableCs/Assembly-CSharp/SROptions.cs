//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SROptions : INotifyPropertyChanged
{
	[AttributeUsage(192)]
	[NullableContext(0)]
	internal sealed class DisplayNameAttribute : DisplayNameAttribute
	{

		[NullableContext(1)]
		public DisplayNameAttribute(string displayName) { }

	}

	[AttributeUsage(AttributeTargets::Property (128))]
	[NullableContext(0)]
	internal sealed class IncrementAttribute : IncrementAttribute
	{

		public IncrementAttribute(double increment) { }

	}

	[AttributeUsage(AttributeTargets::Property (128))]
	[NullableContext(0)]
	internal sealed class NumberRangeAttribute : NumberRangeAttribute
	{

		public NumberRangeAttribute(double min, double max) { }

	}

	[AttributeUsage(192)]
	[NullableContext(0)]
	internal sealed class SortAttribute : SortAttribute
	{

		public SortAttribute(int priority) { }

	}

	[CompilerGenerated]
	private static SROptions <Current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SROptionsPropertyChanged PropertyChanged; //Field offset: 0x10
	[CompilerGenerated]
	private PropertyChangedEventHandler InterfacePropertyChangedEventHandler; //Field offset: 0x18

	private event PropertyChangedEventHandler InterfacePropertyChangedEventHandler
	{
		[CompilerGenerated]
		private add { } //Length: 156
		[CompilerGenerated]
		private remove { } //Length: 156
	}

	public event SROptionsPropertyChanged PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private override event PropertyChangedEventHandler System.ComponentModel.INotifyPropertyChanged.PropertyChanged
	{
		private add { } //Length: 4
		private remove { } //Length: 4
	}

	public private static SROptions Current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public SROptions() { }

	[CompilerGenerated]
	private void add_InterfacePropertyChangedEventHandler(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	public void add_PropertyChanged(SROptionsPropertyChanged value) { }

	[CompilerGenerated]
	public static SROptions get_Current() { }

	public void OnPropertyChanged(string propertyName) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	public static void OnStartup() { }

	[CompilerGenerated]
	private void remove_InterfacePropertyChangedEventHandler(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	public void remove_PropertyChanged(SROptionsPropertyChanged value) { }

	[CompilerGenerated]
	private static void set_Current(SROptions value) { }

	private override void System.ComponentModel.INotifyPropertyChanged.add_PropertyChanged(PropertyChangedEventHandler value) { }

	private override void System.ComponentModel.INotifyPropertyChanged.remove_PropertyChanged(PropertyChangedEventHandler value) { }

}

