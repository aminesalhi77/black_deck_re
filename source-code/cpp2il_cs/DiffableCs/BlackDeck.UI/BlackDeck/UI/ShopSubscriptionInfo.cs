namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopSubscriptionInfo : BaseElement
{
	[CompilerGenerated]
	private sealed class <GetBonusLabels>d__15 : IEnumerable<Data>, IEnumerable, IEnumerator<Data>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Data <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x30
		[Nullable(0)]
		private IConfigSubscription configSubscription; //Field offset: 0x38
		[Nullable(0)]
		public IConfigSubscription <>3__configSubscription; //Field offset: 0x40
		[Nullable(0)]
		public ShopSubscriptionInfo <>4__this; //Field offset: 0x48

		private override Data System.Collections.Generic.IEnumerator<BlackDeck.UI.SubscriptionBonusLabel.Data>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 20
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 100
		}

		[DebuggerHidden]
		public <GetBonusLabels>d__15(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Data> System.Collections.Generic.IEnumerable<BlackDeck.UI.SubscriptionBonusLabel.Data>.GetEnumerator() { }

		[DebuggerHidden]
		private override Data System.Collections.Generic.IEnumerator<BlackDeck.UI.SubscriptionBonusLabel.Data>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetBonusLabels>d__16 : IEnumerable<Data>, IEnumerable, IEnumerator<Data>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Data <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x30
		[Nullable(0)]
		public ShopSubscriptionInfo <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private IConfigSubscription current; //Field offset: 0x40
		[Nullable(0)]
		public IConfigSubscription <>3__current; //Field offset: 0x48
		[Nullable(0)]
		private IConfigSubscription other; //Field offset: 0x50
		[Nullable(0)]
		public IConfigSubscription <>3__other; //Field offset: 0x58

		private override Data System.Collections.Generic.IEnumerator<BlackDeck.UI.SubscriptionBonusLabel.Data>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 20
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 100
		}

		[DebuggerHidden]
		public <GetBonusLabels>d__16(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Data> System.Collections.Generic.IEnumerable<BlackDeck.UI.SubscriptionBonusLabel.Data>.GetEnumerator() { }

		[DebuggerHidden]
		private override Data System.Collections.Generic.IEnumerator<BlackDeck.UI.SubscriptionBonusLabel.Data>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private TMP_Text nameLabel; //Field offset: 0x30
	[SerializeField]
	private GameObject activeLabel; //Field offset: 0x38
	[SerializeField]
	private GameObject instantBattlePanel; //Field offset: 0x40
	[SerializeField]
	private TMP_Text instantBattleLabel; //Field offset: 0x48
	[SerializeField]
	private SubscriptionBonusLabel[] bonusLabels; //Field offset: 0x50
	[SerializeField]
	private ShopSubscribePanel shopSubscribePanel; //Field offset: 0x58
	[SerializeField]
	private EffectGradientText goldenLabelEffect; //Field offset: 0x60
	[SerializeField]
	private RectTransform instantBattleInfoButton; //Field offset: 0x68
	private IConfigSubscription _configSubscription; //Field offset: 0x70
	private IFeatureSubscribe _featureSubscribe; //Field offset: 0x78

	public ShopSubscriptionInfo() { }

	private Data CreateIconLabelData(string icon, string label) { }

	private string Format(string localizationKey, int value, string valueColor = null) { }

	private string Format(string localizationKey, string value, string valueColor = null) { }

	[IteratorStateMachine(typeof(<GetBonusLabels>d__15))]
	private IEnumerable<Data> GetBonusLabels(IConfigSubscription configSubscription) { }

	[IteratorStateMachine(typeof(<GetBonusLabels>d__16))]
	private IEnumerable<Data> GetBonusLabels(IConfigSubscription current, IConfigSubscription other) { }

	private Data GetShortBonusLabel(int value, string labelId, string icon) { }

	private void OnDestroy() { }

	public void OnSelect() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigSubscription configSubscription, IConfigSubscription otherConfigSubscription = null) { }

	public void ShowInstantBattleInfo() { }

	private void SubscribeChanged() { }

	private int ToPercent(float value) { }

	private bool TryGetBonusLabel(int current, int other, string labelId, string icon, out Data labelData) { }

}

