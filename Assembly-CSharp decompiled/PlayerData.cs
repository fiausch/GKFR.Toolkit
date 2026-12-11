using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerData
{
	public ECharacter Character { get; set; }

	public ECharacter Kart { get; set; }

	public string Custom { get; set; }

	public string Hat { get; set; }

	public int DriverId { get; set; }

	public int NbStars { get; set; }

	public string Pseudo { get; set; }

	public Color Color
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool IsConnected { get; set; }

	public string PlayerOnlineId { get; set; }

	public PlayerData(int driverId, ECharacter pCharacter, ECharacter pKart, string pCustom, string pHat, int iNbStars, string sPseudo, Color cColor)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		DriverId = driverId;
		Character = pCharacter;
		Kart = pKart;
		Custom = pCustom;
		Hat = pHat;
		NbStars = iNbStars;
		Pseudo = sPseudo;
		Color = cColor;
		IsConnected = true;
	}
}
