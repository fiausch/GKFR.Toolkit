using UnityEngine;

public class DisplayChangeProfile : MonoBehaviour
{
	[SerializeField]
	private GameObject m_changeProfile;

	private void Start()
	{
		m_changeProfile.SetActive(false);
	}
}
