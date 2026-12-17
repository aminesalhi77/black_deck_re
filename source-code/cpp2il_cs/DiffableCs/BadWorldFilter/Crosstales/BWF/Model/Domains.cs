namespace Crosstales.BWF.Model;

[Nullable(0)]
[NullableContext(1)]
public class Domains
{
	public Source Source; //Field offset: 0x10
	public List<String> DomainList; //Field offset: 0x18

	public Domains(Source source, IEnumerable<String> domainList) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

