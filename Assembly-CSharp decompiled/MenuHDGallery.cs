using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDGallery : AbstractMenuHD
{
	private enum STATE
	{
		LIST,
		ARTWORK_DETAIL
	}

	[Serializable]
	private class TrackArtworks : EnumArray<TrackId, GalleryArtwork>
	{
	}

	private const int NB_TRACKS = 16;

	[SerializeField]
	private TextMeshProUGUI m_titleLabel;

	[SerializeField]
	[Tooltip("We use Canvas to hide list without losing the background selection.")]
	private Canvas m_listCanvas;

	[SerializeField]
	private TrackArtworks m_trackArtworks;

	[SerializeField]
	private GalleryArtwork m_detailedArtwork;

	[SerializeField]
	private InfoBox m_infoBox;

	[Header("Anims")]
	[SerializeField]
	private Animator m_artworkAnim;

	[SerializeField]
	private Animator m_leftArrowAnim;

	[SerializeField]
	private Animator m_rightArrowAnim;

	[Header("Footer")]
	[SerializeField]
	private GameObject m_submitButton;

	private STATE m_state;

	private Navigation[] m_navigations = new Navigation[16];

	private TrackId selectedArtworkTrack = TrackId.NONE;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		InitArtworks();
		m_detailedArtwork.Menu = this;
	}

	public override void Enter(bool useLastSelection)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		base.Enter(useLastSelection);
		((TMP_Text)m_titleLabel).text = Localization.instance.Get("MENU_MAIN_GALLERY");
		for (int i = 0; i < m_navigations.Length; i++)
		{
			m_navigations[i] = ((Selectable)m_trackArtworks[i].Button).navigation;
		}
		SetState(STATE.LIST);
		ShowUnlockedArtworks();
		SelectButtonOnEnter((Selectable)(object)m_trackArtworks[0].Button, useLastSelection);
	}

	public override void OnCancelAction()
	{
		if (m_state == STATE.ARTWORK_DETAIL)
		{
			DelayBackToList();
		}
		else
		{
			AskPreviousMenu(this);
		}
	}

	public void OnSelectArtwork(TrackId track)
	{
		UpdateInfoBox(track);
		if (m_state == STATE.ARTWORK_DETAIL)
		{
			UpdateArrowAnim(selectedArtworkTrack, track);
			m_artworkAnim.SetTrigger("GalleryArtworkDisplay_next");
			UpdateDetailedArtwork(track);
		}
		selectedArtworkTrack = track;
	}

	public void OnSubmitArtwork(TrackId track)
	{
		SetState(STATE.ARTWORK_DETAIL);
		UpdateDetailedArtwork(track);
	}

	public void OnFinishOutArtworkAnim()
	{
		SetState(STATE.LIST);
	}

	private void InitArtworks()
	{
		for (int i = 0; i < 16; i++)
		{
			m_trackArtworks[i].Menu = this;
			m_trackArtworks[i].InitButton();
			m_trackArtworks[i].Track = (TrackId)i;
		}
	}

	private void ShowUnlockedArtworks()
	{
		for (int i = 0; i < 16; i++)
		{
			m_trackArtworks[i].UpdateUnlockedPuzzlePieces();
		}
	}

	private void UpdateInfoBox(TrackId track)
	{
		string text = ((int)(track + 1)).ToString("00");
		string text2 = Localization.instance.Get("TRACK_NAME_" + track);
		m_infoBox.SetText(text + " - " + text2);
	}

	private void UpdateDetailedArtwork(TrackId track)
	{
		m_detailedArtwork.Track = track;
		Sprite sprite = m_trackArtworks[(int)track].ArtworkImage.sprite;
		m_detailedArtwork.SetSprite(sprite);
		m_detailedArtwork.UpdateUnlockedPuzzlePieces();
	}

	private void SetState(STATE state)
	{
		m_state = state;
		bool flag = state == STATE.LIST;
		((Behaviour)m_listCanvas).enabled = flag;
		((Component)m_detailedArtwork).gameObject.SetActive(!flag);
		m_submitButton.gameObject.SetActive(flag);
		if (state == STATE.ARTWORK_DETAIL)
		{
			SetDetailedArtworkNavigation();
		}
		else
		{
			SetListNavigation();
		}
	}

	private void SetDetailedArtworkNavigation()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 16; i++)
		{
			Navigation navigation = default;
			navigation.mode = (Mode)4;
			navigation.selectOnLeft = (Selectable)(object)((i != 0) ? m_trackArtworks[i - 1].Button : m_trackArtworks[15].Button);
			navigation.selectOnRight = (Selectable)(object)((i != 15) ? m_trackArtworks[i + 1].Button : m_trackArtworks[0].Button);
			((Selectable)m_trackArtworks[i].Button).navigation = navigation;
		}
	}

	private void SetListNavigation()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < m_navigations.Length; i++)
		{
			((Selectable)m_trackArtworks[i].Button).navigation = m_navigations[i];
		}
	}

	private void UpdateArrowAnim(TrackId oldTrack, TrackId newTrack)
	{
		bool flag = Mathf.Abs(newTrack - oldTrack) > 1;
		if (newTrack > oldTrack != flag)
		{
			m_rightArrowAnim.SetTrigger("BounceEffect");
		}
		else
		{
			m_leftArrowAnim.SetTrigger("BounceEffect");
		}
	}

	private void DelayBackToList()
	{
		m_artworkAnim.SetTrigger("GalleryArtworkDisplay_out");
	}
}
