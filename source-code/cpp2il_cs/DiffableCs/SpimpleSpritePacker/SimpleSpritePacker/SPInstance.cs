namespace SimpleSpritePacker;

[Nullable(0)]
[NullableContext(1)]
public class SPInstance : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public object resource; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal bool <QueueAction_AddSprite>b__0(SPAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		[Nullable(0)]
		public SPSpriteInfo spriteInfo; //Field offset: 0x10

		public <>c__DisplayClass42_0() { }

		internal bool <QueueAction_RemoveSprite>b__0(SPAction a) { }

	}

	[NullableContext(0)]
	internal enum PackingMethod
	{
		MaxRects = 0,
		Unity = 1,
		Custom = 2,
	}

	[SerializeField]
	private Texture2D m_Texture; //Field offset: 0x18
	[SerializeField]
	private int m_Padding; //Field offset: 0x20
	[SerializeField]
	private int m_MaxSize; //Field offset: 0x24
	[SerializeField]
	private PackingMethod m_PackingMethod; //Field offset: 0x28
	[SerializeField]
	private SpriteAlignment m_DefaultPivot; //Field offset: 0x2C
	[SerializeField]
	private Vector2 m_DefaultCustomPivot; //Field offset: 0x30
	[SerializeField]
	private object m_SourceFolder; //Field offset: 0x38
	[SerializeField]
	[Space]
	private List<SPSpriteInfo> m_Sprites; //Field offset: 0x40
	[SerializeField]
	private List<SPAction> m_PendingActions; //Field offset: 0x48

	public List<SPSpriteInfo> copyOfSprites
	{
		 get { } //Length: 500
	}

	public Vector2 defaultCustomPivot
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SpriteAlignment defaultPivot
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int maxSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PackingMethod packingMethod
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int padding
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<SPAction> pendingActions
	{
		 get { } //Length: 8
	}

	public object sourceFolder
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string sourceFolderPath
	{
		 get { } //Length: 72
	}

	public List<SPSpriteInfo> sprites
	{
		 get { } //Length: 8
	}

	public Texture2D texture
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SPInstance() { }

	public void AddSprite(SPSpriteInfo spriteInfo) { }

	public void AutoRebuildAtlas(string folderPath) { }

	public void ChangeSpriteSource(SPSpriteInfo spriteInfo, object newSource) { }

	public void ClearActions() { }

	public void ClearSprites() { }

	public List<SPSpriteInfo> get_copyOfSprites() { }

	public Vector2 get_defaultCustomPivot() { }

	public SpriteAlignment get_defaultPivot() { }

	public int get_maxSize() { }

	public PackingMethod get_packingMethod() { }

	public int get_padding() { }

	public List<SPAction> get_pendingActions() { }

	public object get_sourceFolder() { }

	public string get_sourceFolderPath() { }

	public List<SPSpriteInfo> get_sprites() { }

	public Texture2D get_texture() { }

	protected List<SPAction> GetAddSpriteActions() { }

	private List<Object> GetAllSpritesFromSourceFolder(string folderPath) { }

	protected List<SPAction> GetRemoveSpriteActions() { }

	public List<SPSpriteInfo> GetSpriteListWithAppliedActions() { }

	public void QueueAction_AddSprite(object resource) { }

	public void QueueAction_AddSprites(Object[] resources) { }

	public void QueueAction_RemoveSprite(SPSpriteInfo spriteInfo) { }

	public void set_defaultCustomPivot(Vector2 value) { }

	public void set_defaultPivot(SpriteAlignment value) { }

	public void set_maxSize(int value) { }

	public void set_packingMethod(PackingMethod value) { }

	public void set_padding(int value) { }

	public void set_sourceFolder(object value) { }

	public void set_texture(Texture2D value) { }

	public void UnqueueAction(SPAction action) { }

}

