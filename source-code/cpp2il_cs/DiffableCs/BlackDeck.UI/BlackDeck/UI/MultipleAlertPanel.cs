namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MultipleAlertPanel : AlertPanel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<AlertPanel, IEnumerable`1<AlertType>> <>9__3_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<AlertType> <get_AlertTypes>b__3_1(AlertPanel p) { }

	}

	[SerializeField]
	private List<AlertPanel> alertPanels; //Field offset: 0x58
	[SerializeField]
	private bool isActiveInHierarchy; //Field offset: 0x60

	public virtual IEnumerable<AlertType> AlertTypes
	{
		 get { } //Length: 376
	}

	public MultipleAlertPanel() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <get_AlertTypes>b__3_0(AlertPanel p) { }

	public virtual IEnumerable<AlertType> get_AlertTypes() { }

}

