using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class MiniMapPlayer : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI m_rankLabel;

	[SerializeField]
	private TextMeshProUGUI m_nameLabel;

	[SerializeField]
	private Image m_characterFace;

	[SerializeField]
	private Image m_hightlightHumanPlayer;

	[SerializeField]
	private Image m_cursor;

	[SerializeField]
	private Image m_cursorColor;

	private RectTransform m_rectTransform;

	private Animator m_animator;

	public TextMeshProUGUI RankLabel => m_rankLabel;

	public TextMeshProUGUI NameLabel => m_nameLabel;

	public Image CharacterFace => m_characterFace;

	public Image HighlightHumanPlayer => m_hightlightHumanPlayer;

	public Image Cursor => m_cursor;

	public Image CursorColor => m_cursorColor;

	public int RenderPriority { get; set; }

	public void Show()
	{
		((Component)this).gameObject.SetActive(true);
	}

	public void Hide()
	{
		((Component)this).gameObject.SetActive(false);
	}

	public void PlayTouchedAnim()
	{
		m_animator.SetTrigger("Touched");
	}

	public void OnFinishRace()
	{
		m_animator.SetBool("Finished", true);
	}

	public void ChangeMiniMapPosition(float positionY)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Transform)m_rectTransform).position;
		position.y = positionY;
		((Transform)m_rectTransform).position = position;
	}

	private void Awake()
	{
		m_rectTransform = ((Component)this).GetComponent<RectTransform>();
		m_animator = ((Component)CharacterFace).GetComponent<Animator>();
	}
}
