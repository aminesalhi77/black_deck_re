namespace Google.Protobuf.Reflection;

internal sealed class FeatureSetDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Edition, Edition> <>9__2_0; //Field offset: 0x8
		public static Func<FeatureSet, FeatureSetDescriptor> <>9__14_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Edition <BuildEditionDefaults>b__2_0(Edition x) { }

		internal FeatureSetDescriptor <MergedWith>b__14_0(FeatureSet clone) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public FeatureSetDefaults featureSetDefaults; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <BuildEditionDefaults>b__1(Edition e) { }

		internal FeatureSetDescriptor <BuildEditionDefaults>g__MaybeCreateDescriptor|2(Edition edition) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public Edition edition; //Field offset: 0x10

		public <>c__DisplayClass2_1() { }

		internal bool <BuildEditionDefaults>b__3(FeatureSetEditionDefault d) { }

	}

	private static readonly ConcurrentDictionary<FeatureSet, FeatureSetDescriptor> cache; //Field offset: 0x0
	private static readonly IReadOnlyDictionary<Edition, FeatureSetDescriptor> descriptorsByEdition; //Field offset: 0x8
	[CompilerGenerated]
	private readonly FeatureSet <Proto>k__BackingField; //Field offset: 0x10

	internal FieldPresence FieldPresence
	{
		internal get { } //Length: 24
	}

	internal MessageEncoding MessageEncoding
	{
		internal get { } //Length: 24
	}

	internal FeatureSet Proto
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	private static FeatureSetDescriptor() { }

	private FeatureSetDescriptor(FeatureSet proto) { }

	private static IReadOnlyDictionary<Edition, FeatureSetDescriptor> BuildEditionDefaults() { }

	internal FieldPresence get_FieldPresence() { }

	internal MessageEncoding get_MessageEncoding() { }

	[CompilerGenerated]
	internal FeatureSet get_Proto() { }

	internal static FeatureSetDescriptor GetEditionDefaults(Edition edition) { }

	public FeatureSetDescriptor MergedWith(FeatureSet overrides) { }

}

