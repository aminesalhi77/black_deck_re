//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class UITexturePacker
{
	[NullableContext(0)]
	internal enum FreeRectChoiceHeuristic
	{
		RectBestShortSideFit = 0,
		RectBestLongSideFit = 1,
		RectBestAreaFit = 2,
		RectBottomLeftRule = 3,
		RectContactPointRule = 4,
	}

	[NullableContext(0)]
	private struct Storage
	{
		public Rect rect; //Field offset: 0x0
		public bool paddingX; //Field offset: 0x10
		public bool paddingY; //Field offset: 0x11

	}

	public int binWidth; //Field offset: 0x10
	public int binHeight; //Field offset: 0x14
	public bool allowRotations; //Field offset: 0x18
	public List<Rect> usedRectangles; //Field offset: 0x20
	public List<Rect> freeRectangles; //Field offset: 0x28

	public UITexturePacker(int width, int height, bool rotations) { }

	private int CommonIntervalLength(int i1start, int i1end, int i2start, int i2end) { }

	private int ContactPointScoreNode(int x, int y, int width, int height) { }

	private Rect FindPositionForNewNodeBestAreaFit(int width, int height, ref int bestAreaFit, ref int bestShortSideFit) { }

	private Rect FindPositionForNewNodeBestLongSideFit(int width, int height, ref int bestShortSideFit, ref int bestLongSideFit) { }

	private Rect FindPositionForNewNodeBestShortSideFit(int width, int height, ref int bestShortSideFit, ref int bestLongSideFit) { }

	private Rect FindPositionForNewNodeBottomLeft(int width, int height, ref int bestY, ref int bestX) { }

	private Rect FindPositionForNewNodeContactPoint(int width, int height, ref int bestContactScore) { }

	public void Init(int width, int height, bool rotations) { }

	public void Insert(List<Rect> rects, List<Rect> dst, FreeRectChoiceHeuristic method) { }

	public Rect Insert(int width, int height, FreeRectChoiceHeuristic method) { }

	private bool IsContainedIn(Rect a, Rect b) { }

	public float Occupancy() { }

	public static Rect[] PackTextures(Texture2D texture, Texture2D[] textures, int width, int height, int padding, int maxSize) { }

	public static Rect[] PackTextures(Texture2D texture, Texture2D[] textures, int padding, int maxSize) { }

	private void PlaceRect(Rect node) { }

	private void PruneFreeList() { }

	private Rect ScoreRect(int width, int height, FreeRectChoiceHeuristic method, ref int score1, ref int score2) { }

	private bool SplitFreeNode(Rect freeNode, ref Rect usedNode) { }

}

