namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public static class SKPerformanceTrackerService
{
	[Nullable(0)]
	private class SegmentSampler
	{
		public string Tag; //Field offset: 0x10
		private Int32[] fpsBins; //Field offset: 0x18

		public SegmentSampler() { }

		public Int32[] GetFpsHistogram() { }

		private void Reset() { }

		public void Start() { }

		public void Update(float currentFps) { }

	}

	private static readonly float _histogramStep; //Field offset: 0x0
	private const int HistogramColumns = 12; //Field offset: 0x0
	private static Dictionary<String, SegmentSampler> _dictSamplers; //Field offset: 0x8

	private static SKPerformanceTrackerService() { }

	public static void End(string name, string endTag) { }

	private static void SendEvent(FpsTrackerData data, string extra) { }

	public static void Start(string name, string tag) { }

	public static void Update() { }

}

