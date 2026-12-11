using System.Collections.Generic;
using UnityEngine;

public class KartCarac : DrivingCarac
{
	public UnlockableItemSate State;

	[SerializeField]
	private Transform m_anchorDiamondBonus;

	[SerializeField]
	private Transform m_anchorPieBonus;

	[SerializeField]
	private Renderer m_bodyRenderer;

	public Transform AnchorDiamondBonus => m_anchorDiamondBonus;

	public Transform AnchorPieBonus => m_anchorPieBonus;

	public override Renderer CaracRenderer => m_bodyRenderer;

	public List<Renderer> OtherRenderers { get; private set; }

	public override void Start()
	{
		base.Start();
	}

	public static int Compare(KartCarac oItem1, KartCarac oItem2)
	{
		int num = CompareState(oItem1, oItem2);
		if (num == 0)
		{
			num = IconCarac.CompareName(oItem1, oItem2);
		}
		return num;
	}

	private static int CompareState(KartCarac oItem1, KartCarac oItem2)
	{
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		return IconCarac.SuppressNewState(instance.GetKartState(oItem2.Owner)) - IconCarac.SuppressNewState(instance.GetKartState(oItem1.Owner));
	}

	private void Awake()
	{
		OtherRenderers = InitOtherRenderers();
	}
}
