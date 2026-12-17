namespace System.Net;

internal class WebProxyData
{
	internal bool bypassOnLocal; //Field offset: 0x10
	internal bool automaticallyDetectSettings; //Field offset: 0x11
	internal Uri proxyAddress; //Field offset: 0x18
	internal Hashtable proxyHostAddresses; //Field offset: 0x20
	internal Uri scriptLocation; //Field offset: 0x28
	internal ArrayList bypassList; //Field offset: 0x30

	public WebProxyData() { }

}

