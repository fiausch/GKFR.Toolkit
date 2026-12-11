using System;

namespace Polybrush;

public static class z_MeshChannelUtility
{
	public static z_MeshChannel StringToEnum(string str)
	{
		string text = str.ToUpper();
		foreach (object value in Enum.GetValues(typeof(z_MeshChannel)))
		{
			if (text.Equals(((z_MeshChannel)value/*cast due to constrained. prefix*/).ToString().ToUpper()))
			{
				return (z_MeshChannel)value;
			}
		}
		return z_MeshChannel.Null;
	}

	public static int UVChannelToIndex(z_MeshChannel channel)
	{
		return channel switch
		{
			z_MeshChannel.UV0 => 0, 
			z_MeshChannel.UV2 => 1, 
			z_MeshChannel.UV3 => 2, 
			z_MeshChannel.UV4 => 3, 
			_ => -1, 
		};
	}
}
