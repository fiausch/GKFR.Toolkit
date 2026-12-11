using System.Collections.Generic;
using Photon.Pun;

public static class GkNetRpc
{
	private static Dictionary<string, byte> s_rpcs;

	public static byte GetRpcId(string rpcName)
	{
		if (s_rpcs.TryGetValue(rpcName, out var value))
		{
			return value;
		}
		return byte.MaxValue;
	}

	public static string GetRpcName(byte rpcId)
	{
		foreach (string key in s_rpcs.Keys)
		{
			if (s_rpcs[key] == rpcId)
			{
				return key;
			}
		}
		return "***";
	}

	static GkNetRpc()
	{
		s_rpcs = new Dictionary<string, byte>();
		byte b = 0;
		foreach (string rpc in PhotonNetwork.PhotonServerSettings.RpcList)
		{
			s_rpcs.Add(rpc, b);
			b++;
		}
	}
}
