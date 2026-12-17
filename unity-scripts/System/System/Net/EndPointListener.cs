using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;

namespace System.Net;

internal sealed class EndPointListener
{
	private HttpListener listener;

	private IPEndPoint endpoint;

	private Socket sock;

	private Hashtable prefixes;

	private ArrayList unhandled;

	private ArrayList all;

	private X509Certificate cert;

	private bool secure;

	private Dictionary<HttpConnection, HttpConnection> unregistered;

	internal HttpListener Listener => null;

	public EndPointListener(HttpListener listener, IPAddress addr, int port, bool secure)
	{
	}

	private static void Accept(Socket socket, SocketAsyncEventArgs e, ref Socket accepted)
	{
	}

	private static void ProcessAccept(SocketAsyncEventArgs args)
	{
	}

	private static void OnAccept(object sender, SocketAsyncEventArgs e)
	{
	}

	internal void RemoveConnection(HttpConnection conn)
	{
	}

	public bool BindContext(HttpListenerContext context)
	{
		return false;
	}

	public void UnbindContext(HttpListenerContext context)
	{
	}

	private HttpListener SearchListener(Uri uri, out ListenerPrefix prefix)
	{
		prefix = null;
		return null;
	}

	private HttpListener MatchFromList(string host, string path, ArrayList list, out ListenerPrefix prefix)
	{
		prefix = null;
		return null;
	}

	private void AddSpecial(ArrayList coll, ListenerPrefix prefix)
	{
	}

	private bool RemoveSpecial(ArrayList coll, ListenerPrefix prefix)
	{
		return false;
	}

	private void CheckIfRemove()
	{
	}

	public void Close()
	{
	}

	public void AddPrefix(ListenerPrefix prefix, HttpListener listener)
	{
	}

	public void RemovePrefix(ListenerPrefix prefix, HttpListener listener)
	{
	}
}
