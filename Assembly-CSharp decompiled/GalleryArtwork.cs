using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GalleryArtwork : MonoBehaviour
{
	[SerializeField]
	private Image m_image;

	[SerializeField]
	private Image[] m_puzzlePieces = new Image[3];

	public TrackId Track { get; set; } = TrackId.NONE;

	public BetterButton Button { get; private set; }

	public Image ArtworkImage => m_image;

	public MenuHDGallery Menu { get; set; }

	public void InitButton()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		Button = ((Component)this).GetComponent<BetterButton>();
		((UnityEvent)Button.SelectAction).AddListener((UnityAction)OnSelect);
		((UnityEvent)((Button)Button).onClick).AddListener((UnityAction)OnSubmit);
	}

	public void UpdateUnlockedPuzzlePieces()
	{
		string text = Track.ToString();
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		for (int i = 0; i < 3; i++)
		{
			bool flag = instance.IsPuzzlePieceUnlocked(text + "_" + i);
			((Component)m_puzzlePieces[i]).gameObject.SetActive(!flag);
		}
	}

	public void SetSprite(Sprite sprite)
	{
		m_image.sprite = sprite;
	}

	public void OnFinishOutAnim()
	{
		Menu.OnFinishOutArtworkAnim();
	}

	private void OnSelect()
	{
		Menu.OnSelectArtwork(Track);
	}

	private void OnSubmit()
	{
		Menu.OnSubmitArtwork(Track);
	}
}
