using UnityEngine;

public class PuzzlePiece : MonoBehaviour
{
	public Kart Player;

	private Transform m_pTransform;

	public float DistThreshold = 30f;

	private AudioSource m_pAudio;

	public void Start()
	{
		Player = null;
		m_pTransform = ((Component)this).transform;
		m_pAudio = ((Component)this).GetComponent<AudioSource>();
	}

	public void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Player != (Object)null))
		{
			return;
		}
		Vector3 val = m_pTransform.position - Player.Transform.position;
		if (val.sqrMagnitude < DistThreshold)
		{
			if (!((Behaviour)m_pAudio).enabled)
			{
				((Behaviour)m_pAudio).enabled = true;
			}
		}
		else if (((Behaviour)m_pAudio).enabled)
		{
			((Behaviour)m_pAudio).enabled = false;
		}
	}
}
