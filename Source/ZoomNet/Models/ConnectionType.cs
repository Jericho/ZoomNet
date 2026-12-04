using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Connection type.</summary>
	public enum ConnectionType
	{
		/// <summary>Unknown.</summary>
		[EnumMember(Value = "")]
		Unknown,

		/// <summary>P2P.</summary>
		[EnumMember(Value = "P2P")]
		P2P,

		/// <summary>TCP.</summary>
		[EnumMember(Value = "TCP")]
		Tcp,

		/// <summary>UDP.</summary>
		[EnumMember(Value = "UDP")]
		Udp,

		/// <summary>Reliable UDP.</summary>
		[EnumMember(Value = "Reliable UDP")]
		ReliableUdp,

		/// <summary>SSL.</summary>
		[EnumMember(Value = "SSL")]
		Ssl,

		/// <summary>HTTP.</summary>
		[EnumMember(Value = "HTTP")]
		Http,

		/// <summary>TCP+Proxy.</summary>
		[EnumMember(Value = "TCP+Proxy")]
		TcpProxy,

		/// <summary>UDP+Proxy.</summary>
		[EnumMember(Value = "UDP+Proxy")]
		UdpProxy,

		/// <summary>Reliable+Proxy.</summary>
		[EnumMember(Value = "Reliable+Proxy")]
		ReliableProxy,

		/// <summary>SSL+Proxy.</summary>
		[EnumMember(Value = "SSL+Proxy")]
		SslProxy,

		/// <summary>HTTP+Proxy.</summary>
		[EnumMember(Value = "HTTP+Proxy")]
		HttpProxy,
	}
}
