namespace Crosstales.BWF.Model;

[Nullable(0)]
[NullableContext(1)]
public class BadWords
{
	public Source Source; //Field offset: 0x10
	public List<String> BadWordList; //Field offset: 0x18

	public BadWords(Source source, IEnumerable<String> badWordList) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

