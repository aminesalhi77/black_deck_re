//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class SeasonWeekAvailabilityUI : MonoBehaviour, ILocalizable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<AnimatorControllerParameter, Boolean> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetAnimatorParameters>b__18_0(AnimatorControllerParameter p) { }

	}

	[CompilerGenerated]
	private sealed class <SetAnimatorParameters>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public SeasonWeekAvailabilityUI <>4__this; //Field offset: 0x20
		public bool isAvailable; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <SetAnimatorParameters>d__18(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Header("SeasonWeekAvailabilityUI")]
	[SerializeField]
	private string localizationKey; //Field offset: 0x20
	[SerializeField]
	private GameObject container; //Field offset: 0x28
	[SerializeField]
	private GameObject availableState; //Field offset: 0x30
	[SerializeField]
	private TMP_Text availableLabel; //Field offset: 0x38
	[SerializeField]
	private GameObject unavailableState; //Field offset: 0x40
	[SerializeField]
	private TMP_Text unavailableLabel; //Field offset: 0x48
	[SerializeField]
	private Animator animator; //Field offset: 0x50
	private ILocalization _localization; //Field offset: 0x58
	private bool _cachedAnimatorAvailableState; //Field offset: 0x60

	private string AvailableKey
	{
		private get { } //Length: 76
	}

	private string UnavailableKey
	{
		private get { } //Length: 76
	}

	public SeasonWeekAvailabilityUI() { }

	private void Awake() { }

	private ValueTuple<String, SeasonWeekAvailabilityUI>[] FindAllPrefabsWithThisComponentInChildren() { }

	private string get_AvailableKey() { }

	private string get_UnavailableKey() { }

	public void Initialize(ILocalization localization) { }

	private void OnEnable() { }

	public void SetActive(bool isActive, bool isAvailable) { }

	[IteratorStateMachine(typeof(<SetAnimatorParameters>d__18))]
	private IEnumerator SetAnimatorParameters(bool isAvailable) { }

	public void Setup(bool isAvailable, Nullable<Int32> weekNumber) { }

	private void SetupTexts(int weekNumber) { }

	public override LocalizationValidationResult ValidateLocalizations(ILocalization localization) { }

}

