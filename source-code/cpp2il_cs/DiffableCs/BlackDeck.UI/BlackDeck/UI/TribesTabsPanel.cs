namespace BlackDeck.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class TribesTabsPanel : TabsPanel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ITribe tribe; //Field offset: 0x10
		public TribesTabsPanel <>4__this; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <SetupTribeTabs>b__0() { }

	}

	[SerializeField]
	private int lineCapacity; //Field offset: 0x44
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IconTab[] _tribeTabs; //Field offset: 0x48

	public TribesTabsPanel() { }

	public virtual void Setup() { }

	public void SetupTribeTabs() { }

	private void UpdateLayout() { }

}

