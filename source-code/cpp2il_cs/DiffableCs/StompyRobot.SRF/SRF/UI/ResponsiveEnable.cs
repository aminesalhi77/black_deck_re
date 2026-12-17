namespace SRF.UI;

[AddComponentMenu("SRF/UI/Responsive (Enable)")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class ResponsiveEnable : ResponsiveBase
{
	[Nullable(0)]
	[NullableContext(1)]
	internal struct Entry
	{
		public Behaviour[] Components; //Field offset: 0x0
		public GameObject[] GameObjects; //Field offset: 0x8
		public Modes Mode; //Field offset: 0x10
		public float ThresholdHeight; //Field offset: 0x14
		public float ThresholdWidth; //Field offset: 0x18

	}

	internal enum Modes
	{
		EnableAbove = 0,
		EnableBelow = 1,
	}

	[Nullable(1)]
	public Entry[] Entries; //Field offset: 0x38

	public ResponsiveEnable() { }

	protected virtual void Refresh() { }

}

