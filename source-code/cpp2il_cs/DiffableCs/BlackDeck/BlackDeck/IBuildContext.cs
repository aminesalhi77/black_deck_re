namespace BlackDeck;

[NullableContext(1)]
public interface IBuildContext
{

	public IReadOnlyList<ScriptableObject> AllConfigs
	{
		 get { } //Length: 0
	}

	public IEnumerable<String> AllLocalSprites
	{
		 get { } //Length: 0
	}

	public IEnumerable<String> AllRemoteSprites
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ScriptableObject> get_AllConfigs() { }

	public IEnumerable<String> get_AllLocalSprites() { }

	public IEnumerable<String> get_AllRemoteSprites() { }

	public bool IsLocalSpriteExist(string spriteName) { }

	public bool IsRemoteSpriteExist(string spriteName) { }

	public bool IsSpriteExist(string spriteName) { }

}

