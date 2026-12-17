using System.Collections.Generic;

namespace Facebook.Unity;

internal class SubscribableCatalogResult : ResultBase, ISubscribableCatalogResult, IResult
{
	public IList<SubscribableProduct> SubscribableProducts { get; private set; }

	public SubscribableCatalogResult(ResultContainer resultContainer)
		: base(null)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
