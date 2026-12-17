namespace System.Net;

internal abstract class ProxyChain : IEnumerable<Uri>, IEnumerable, IDisposable
{
	private class ProxyEnumerator : IEnumerator<Uri>, IDisposable, IEnumerator
	{
		private ProxyChain m_Chain; //Field offset: 0x10
		private bool m_Finished; //Field offset: 0x18
		private int m_CurrentIndex; //Field offset: 0x1C
		private bool m_TriedDirect; //Field offset: 0x20

		public override Uri Current
		{
			 get { } //Length: 184
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 4
		}

		internal ProxyEnumerator(ProxyChain chain) { }

		public override void Dispose() { }

		public override Uri get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private List<Uri> m_Cache; //Field offset: 0x10
	private bool m_CacheComplete; //Field offset: 0x18
	private ProxyEnumerator m_MainEnumerator; //Field offset: 0x20
	private Uri m_Destination; //Field offset: 0x28
	private HttpAbortDelegate m_HttpAbortDelegate; //Field offset: 0x30

	internal Uri Destination
	{
		internal get { } //Length: 8
	}

	internal IEnumerator<Uri> Enumerator
	{
		internal get { } //Length: 24
	}

	internal HttpAbortDelegate HttpAbortDelegate
	{
		internal get { } //Length: 144
	}

	protected ProxyChain(Uri destination) { }

	internal override void Abort() { }

	public override void Dispose() { }

	internal Uri get_Destination() { }

	internal IEnumerator<Uri> get_Enumerator() { }

	internal HttpAbortDelegate get_HttpAbortDelegate() { }

	public override IEnumerator<Uri> GetEnumerator() { }

	protected abstract bool GetNextProxy(out Uri proxy) { }

	internal bool HttpAbort(HttpWebRequest request, WebException webException) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

