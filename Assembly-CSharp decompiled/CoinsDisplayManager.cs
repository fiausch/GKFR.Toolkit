using UnityEngine;

public class CoinsDisplayManager : MonoBehaviour
{
	private UILabel m_pLabel;

	private static double m_fMoney;

	public double m_fInertia = 0.3;

	public AudioSource CoinsSound;

	private float m_fSoundRequest;

	public float SoundToPlay = 0.1f;

	public void Awake()
	{
		m_pLabel = ((Component)this).GetComponent<UILabel>();
		m_fMoney = (float)Singleton<GameSaveManager>.Instance.GetCoins();
		DisplayMoney();
		m_fSoundRequest = 0f;
	}

	public void Update()
	{
		if (!Object.op_Implicit((Object)(object)m_pLabel))
		{
			return;
		}
		int coins = Singleton<GameSaveManager>.Instance.GetCoins();
		if (coins != (int)(m_fMoney + 0.5))
		{
			float deltaTime = Time.deltaTime;
			m_fMoney = Tricks.ComputeInertia(m_fMoney, coins, m_fInertia, deltaTime);
			m_fSoundRequest += deltaTime;
			DisplayMoney();
			if (Object.op_Implicit((Object)(object)CoinsSound) && m_fSoundRequest > SoundToPlay)
			{
				CoinsSound.Play();
				m_fSoundRequest = 0f;
			}
		}
	}

	public void OnEnable()
	{
		DisplayMoney();
	}

	private void DisplayMoney()
	{
		if (Object.op_Implicit((Object)(object)m_pLabel))
		{
			if (m_fMoney == 0.0)
			{
				m_pLabel.text = "0";
			}
			else
			{
				m_pLabel.text = $"{(int)(m_fMoney + 0.5):# ### ### ###}";
			}
		}
	}
}
