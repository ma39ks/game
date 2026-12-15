using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;

// Best-effort UPnP port mapping: discovers the internet gateway device via SSDP
// and asks it to forward the game port (TCP), so a direct connection works over
// LAN and over the internet without manual router configuration. Fails silently
// when the router has no UPnP.
public static class Upnp
{
	private const string SoapAction = "urn:schemas-upnp-org:service:WANIPConnection:1#AddPortMapping";

	public static void MapPort(int port)
	{
		try
		{
			string location = Discover();
			if (location == null)
			{
				Debug.Log("Upnp: no gateway found, port " + port + " stays manual");
				return;
			}
			string controlUrl = FindControlUrl(location, out string serviceType);
			if (controlUrl == null)
			{
				Debug.Log("Upnp: no WANIPConnection service on " + location);
				return;
			}
			string localIp = GetLocalIp();
			string body = "<?xml version=\"1.0\"?>" +
				"<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\" s:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\">" +
				"<s:Body><u:AddPortMapping xmlns:u=\"" + serviceType + "\">" +
				"<NewRemoteHost></NewRemoteHost>" +
				"<NewExternalPort>" + port + "</NewExternalPort>" +
				"<NewProtocol>TCP</NewProtocol>" +
				"<NewInternalPort>" + port + "</NewInternalPort>" +
				"<NewInternalClient>" + localIp + "</NewInternalClient>" +
				"<NewEnabled>1</NewEnabled>" +
				"<NewPortMappingDescription>TimberAndStone</NewPortMappingDescription>" +
				"<NewLeaseDuration>0</NewLeaseDuration>" +
				"</u:AddPortMapping></s:Body></s:Envelope>";
			Uri uri = new Uri(controlUrl);
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
			request.Method = "POST";
			request.ContentType = "text/xml";
			request.Headers["SOAPAction"] = SoapAction;
			byte[] bytes = Encoding.UTF8.GetBytes(body);
			request.ContentLength = bytes.Length;
			request.GetRequestStream().Write(bytes, 0, bytes.Length);
			using HttpWebResponse response = (HttpWebResponse)request.GetResponse();
			Debug.Log("Upnp: mapped TCP " + port + " on " + uri.Host + " (" + response.StatusCode + ")");
		}
		catch (Exception ex)
		{
			Debug.Log("Upnp: mapping failed: " + ex.Message);
		}
	}

	private static string Discover()
	{
		try
		{
			using UdpClient udp = new UdpClient();
			udp.Client.ReceiveTimeout = 3000;
			udp.Client.SendTimeout = 3000;
			byte[] request = Encoding.ASCII.GetBytes(
				"M-SEARCH * HTTP/1.1\r\n" +
				"HOST: 239.255.255.250:1900\r\n" +
				"MAN: \"ssdp:discover\"\r\n" +
				"ST: urn:schemas-upnp-org:device:InternetGatewayDevice:1\r\n" +
				"MX: 2\r\n" +
				"\r\n");
			udp.Send(request, request.Length, new IPEndPoint(IPAddress.Parse("239.255.255.250"), 1900));
			DateTime deadline = DateTime.UtcNow.AddSeconds(3);
			while (DateTime.UtcNow < deadline)
			{
				IPEndPoint remote = null;
				byte[] reply = udp.Receive(ref remote);
				string text = Encoding.ASCII.GetString(reply);
				Match match = Regex.Match(text, @"LOCATION:\s*(\S+)", RegexOptions.IgnoreCase);
				if (match.Success)
				{
					return match.Groups[1].Value;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static string FindControlUrl(string location, out string serviceType)
	{
		serviceType = null;
		using WebClient web = new WebClient();
		string xml = web.DownloadString(location);
		Match device = Regex.Match(xml, "<deviceType>urn:schemas-upnp-org:device:InternetGatewayDevice:1</deviceType>");
		Match service = Regex.Match(xml, "<serviceType>urn:schemas-upnp-org:service:(WANIPConnection|WANPPPConnection):1</serviceType>");
		if (!service.Success)
		{
			return null;
		}
		serviceType = "urn:schemas-upnp-org:service:" + service.Groups[1].Value + ":1";
		// the controlURL of that service: find the <serviceType> match, then the nearest controlURL after it
		int idx = xml.IndexOf(service.Groups[0].Value, StringComparison.Ordinal);
		Match control = Regex.Match(xml.Substring(idx), "<controlURL>([^<]+)</controlURL>");
		if (!control.Success)
		{
			return null;
		}
		string url = control.Groups[1].Value;
		if (url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			return url;
		}
		Uri baseUri = new Uri(location);
		return baseUri.Scheme + "://" + baseUri.Host + ":" + baseUri.Port + (url.StartsWith("/") ? url : "/" + url);
	}

	private static string GetLocalIp()
	{
		try
		{
			using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			socket.Connect("8.8.8.8", 53);
			return ((IPEndPoint)socket.LocalEndPoint).Address.ToString();
		}
		catch (Exception)
		{
			return "127.0.0.1";
		}
	}
}