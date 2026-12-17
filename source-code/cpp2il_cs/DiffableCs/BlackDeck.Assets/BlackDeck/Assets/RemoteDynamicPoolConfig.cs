namespace BlackDeck.Assets;

[CreateAssetMenu(fileName = "RemoteDynamicPoolConfig", menuName = "ScriptableObject/RemoteDynamicPoolConfig")]
[Nullable(0)]
[NullableContext(1)]
public class RemoteDynamicPoolConfig : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public string poolTag; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <TryGetPoolConfig>b__0(PoolConfig poolConfig) { }

	}

	[SerializeField]
	private List<PoolConfig> poolConfigs; //Field offset: 0x18

	public IReadOnlyList<PoolConfig> PoolConfigs
	{
		 get { } //Length: 8
	}

	public RemoteDynamicPoolConfig() { }

	public void AddConfig(PoolConfig poolConfig) { }

	public IReadOnlyList<PoolConfig> get_PoolConfigs() { }

	public void Reset() { }

	public bool TryGetPoolConfig(string poolTag, out PoolConfig poolConfig) { }

}

