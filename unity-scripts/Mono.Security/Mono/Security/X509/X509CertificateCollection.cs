using System;
using System.Collections;

namespace Mono.Security.X509;

[Serializable]
public class X509CertificateCollection : CollectionBase, IEnumerable
{
	public class X509CertificateEnumerator : IEnumerator
	{
		private IEnumerator enumerator;

		public X509Certificate Current => null;

		object IEnumerator.Current => null;

		public X509CertificateEnumerator(X509CertificateCollection mappings)
		{
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public X509Certificate this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public X509CertificateCollection()
	{
	}

	public X509CertificateCollection(X509Certificate[] value)
	{
	}

	public X509CertificateCollection(X509CertificateCollection value)
	{
	}

	public int Add(X509Certificate value)
	{
		return 0;
	}

	public void AddRange(X509Certificate[] value)
	{
	}

	public void AddRange(X509CertificateCollection value)
	{
	}

	public bool Contains(X509Certificate value)
	{
		return false;
	}

	public void CopyTo(X509Certificate[] array, int index)
	{
	}

	public new X509CertificateEnumerator GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public int IndexOf(X509Certificate value)
	{
		return 0;
	}

	public void Insert(int index, X509Certificate value)
	{
	}

	public void Remove(X509Certificate value)
	{
	}

	private bool Compare(byte[] array1, byte[] array2)
	{
		return false;
	}
}
