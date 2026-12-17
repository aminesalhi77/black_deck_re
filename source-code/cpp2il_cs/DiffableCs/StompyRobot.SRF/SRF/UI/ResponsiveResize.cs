namespace SRF.UI;

[AddComponentMenu("SRF/UI/Responsive (Resize)")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class ResponsiveResize : ResponsiveBase
{
	internal struct Element
	{
		internal struct SizeDefinition
		{
			[Tooltip("Width to apply when over the threshold width")]
			public float ElementWidth; //Field offset: 0x0
			[Tooltip("Threshold over which this width will take effect")]
			public float ThresholdWidth; //Field offset: 0x4

		}

		[Nullable(1)]
		public SizeDefinition[] SizeDefinitions; //Field offset: 0x0
		[Nullable(1)]
		public RectTransform Target; //Field offset: 0x8

	}

	[Nullable(1)]
	public Element[] Elements; //Field offset: 0x38

	public ResponsiveResize() { }

	protected virtual void Refresh() { }

}

