using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Google.Protobuf.Reflection;

internal sealed class FeatureSetDescriptor
{
	private static readonly ConcurrentDictionary<FeatureSet, FeatureSetDescriptor> cache;

	private static readonly IReadOnlyDictionary<Edition, FeatureSetDescriptor> descriptorsByEdition;

	internal FeatureSet Proto { get; }

	internal FeatureSet.Types.FieldPresence FieldPresence => FeatureSet.Types.FieldPresence.Unknown;

	internal FeatureSet.Types.MessageEncoding MessageEncoding => FeatureSet.Types.MessageEncoding.Unknown;

	private static IReadOnlyDictionary<Edition, FeatureSetDescriptor> BuildEditionDefaults()
	{
		return null;
	}

	internal static FeatureSetDescriptor GetEditionDefaults(Edition edition)
	{
		return null;
	}

	private FeatureSetDescriptor(FeatureSet proto)
	{
	}

	public FeatureSetDescriptor MergedWith(FeatureSet overrides)
	{
		return null;
	}
}
