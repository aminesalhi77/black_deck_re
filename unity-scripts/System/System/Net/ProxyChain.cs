using System.Collections;
using System.Collections.Generic;

namespace System.Net;

internal abstract class ProxyChain : IEnumerable<Uri>, IEnumerable, IDisposable
{
	private class ProxyEnumerator : IEnumerator<Uri>, IDisposable, IEnumerator
	{
		private ProxyChain m_Chain;

		private bool m_Finished;

		private int m_CurrentIndex;

		private bool m_TriedDirect;

		public Uri Current => null;

		object IEnumerator.Current => null;

		internal ProxyEnumerator(ProxyChain chain)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public void Dispose()
		{
		}
	}

	private List<Uri> m_Cache;

	private bool m_CacheComplete;

	private ProxyEnumerator m_MainEnumerator;

	private Uri m_Destination;

	private HttpAbortDelegate m_HttpAbortDelegate;

	internal IEnumerator<Uri> Enumerator => null;

	internal Uri Destination => null;

	internal HttpAbortDelegate HttpAbortDelegate => null;

	protected ProxyChain(Uri destination)
	{
	}

	public IEnumerator<Uri> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public virtual void Dispose()
	{
	}

	internal virtual void Abort()
	{
	}

	internal bool HttpAbort(HttpWebRequest request, WebException webException)
	{
		return false;
	}

	protected abstract bool GetNextProxy(out Uri proxy);
}
