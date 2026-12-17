namespace Sentry.Internal;

[NullableContext(1)]
internal interface IEnumeration : IComparable
{

	internal string Value
	{
		internal get { } //Length: 0
	}

	internal string get_Value() { }

}

