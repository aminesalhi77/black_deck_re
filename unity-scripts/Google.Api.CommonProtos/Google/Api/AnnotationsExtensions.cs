using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Google.Api;

public static class AnnotationsExtensions
{
	public static readonly Extension<MethodOptions, HttpRule> Http;
}
