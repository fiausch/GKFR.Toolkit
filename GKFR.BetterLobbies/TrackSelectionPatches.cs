using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GKFR.BetterLobbies
{
    /// <summary>
    /// Replaces how the host draws the tracks of a multiplayer lobby (single race only; Grand Prix keeps the cups).
    /// Vanilla: MenuHDTrackSelection.SetShuffledTracksOnline picks 4 random tracks the first time the host opens the
    /// track selection screen. The prefix below draws them with the host's settings instead (bans, number of choices).
    /// </summary>
    [HarmonyPatch(typeof(MenuHDTrackSelection), "SetShuffledTracksOnline")]
    static class DrawTracksPatch
    {
        static bool Prefix()
        {
            try
            {
                if (!Plugin.IsEnabled || global::Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
                {
                    return true;
                }

                // Vanilla draws only once per room; keep that.
                if (GkNetMgr.Instance.CurrentRoom.MenuTracks != null)
                {
                    return false;
                }

                GkNetMgr.Instance.SetMenuTracks(TrackPlan.Build(), () => GkNetMgr.Instance.OpenRoomToNewPlayers(true));
                return false;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Custom track draw failed, using the game's own: " + ex.Message);
                return true;
            }
        }
    }

    /// <summary>After the game fills the vote buttons from the room's tracks: hide unused ones and show extra ones.</summary>
    [HarmonyPatch(typeof(MenuHDTrackSelection), "SetButtonBackgroundOnline")]
    static class ShowTracksPatch
    {
        static void Postfix(MenuHDTrackSelection __instance)
        {
            if (Plugin.IsEnabled)
            {
                TrackUi.Refresh(__instance);
            }
        }
    }

    /// <summary>The game counts votes per button; the extra tiles need their own counters.</summary>
    [HarmonyPatch(typeof(MenuHDTrackSelection), "UpdateVotes")]
    static class ShowVotesPatch
    {
        static void Postfix(MenuHDTrackSelection __instance)
        {
            if (Plugin.IsEnabled)
            {
                TrackUi.RefreshVotes();
            }
        }
    }

    // OnRoomPropertiesUpdate: someone (the host) changed a room property. OnJoinedRoom / OnLeftRoom: enter and leave.
    [HarmonyPatch(typeof(PhotonPun2NetworkMgr), "OnRoomPropertiesUpdate")]
    static class RoomPropertiesPatch
    {
        static void Postfix()
        {
            LobbyRules.SyncFromRoom();
        }
    }

    [HarmonyPatch(typeof(PhotonPun2NetworkMgr), "OnJoinedRoom")]
    static class JoinedRoomPatch
    {
        static void Postfix()
        {
            LobbyRules.OnJoined();
        }
    }

    [HarmonyPatch(typeof(PhotonPun2NetworkMgr), "OnLeftRoom")]
    static class LeftRoomPatch
    {
        static void Postfix()
        {
            LobbyRules.OnLeft();
        }
    }

    // The player limit must be set before the room is created: the game reads GkNetMgr.MaxPlayers while building the room.
    [HarmonyPatch(typeof(PhotonPun2NetworkMgr), "CreatePhotonRoom")]
    static class CreateRoomPatch
    {
        static void Prefix()
        {
            LobbyRules.BeforeCreateRoom();
        }
    }

    /// <summary>Reads and edits the vote screen. Everything is reflection or public API of the game's own classes.</summary>
    internal static class TrackUi
    {
        static readonly FieldInfo ButtonsField = AccessTools.Field(typeof(MenuHDTrackSelection), "m_buttons");
        static readonly FieldInfo TitleField = AccessTools.Field(typeof(MenuHDTrackSelection), "m_textCupCircuit");

        static readonly List<GameObject> Extras = new List<GameObject>();
        static readonly List<HD_TrackSelection_Item> ExtraItems = new List<HD_TrackSelection_Item>();
        static MenuHDTrackSelection owner;

        static Button[] Buttons(MenuHDTrackSelection menu)
        {
            object array = ButtonsField != null ? ButtonsField.GetValue(menu) : null;
            PropertyInfo raw = array != null ? array.GetType().GetProperty("RawArray") : null;
            var buttons = raw != null ? raw.GetValue(array, null) as Array : null;
            if (buttons == null)
            {
                return null;
            }

            var result = new Button[buttons.Length];
            for (int i = 0; i < buttons.Length; i++)
            {
                result[i] = buttons.GetValue(i) as Button;
            }

            return result;
        }

        public static void Refresh(MenuHDTrackSelection menu)
        {
            try
            {
                TrackId[] tracks = GkNetMgr.Instance.CurrentRoom != null ? GkNetMgr.Instance.CurrentRoom.MenuTracks : null;
                Button[] buttons = Buttons(menu);
                if (tracks == null || buttons == null || buttons.Length < 5 ||
                    global::Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.SINGLE)
                {
                    return;
                }

                // 1. Hide vote buttons that only repeat a track (the host asked for fewer than 4 choices).
                var chain = new List<Button>();
                for (int i = 0; i < 4; i++)
                {
                    bool visible = tracks.Length > i && !TrackPlan.IsDuplicateSlot(tracks, i);
                    buttons[i].gameObject.SetActive(visible);
                    if (visible)
                    {
                        chain.Add(buttons[i]);
                    }
                }

                chain.Add(buttons[4]); // RANDOM

                // 2. Extra tiles for choices 5 .. 8.
                int extra = TrackPlan.ExtraCount(tracks);
                EnsureExtras(menu, buttons, extra);
                for (int k = 0; k < Extras.Count; k++)
                {
                    bool used = k < extra;
                    Extras[k].SetActive(used);
                    if (!used)
                    {
                        continue;
                    }

                    int index = 5 + k;
                    int cup, track;
                    GkUtils.GetChampionshipAndTrackFromTrackId(tracks[index], out cup, out track);
                    if (cup >= 0 && cup < PlayerGameEntities.ChampionShipDataList.Count)
                    {
                        ExtraItems[k].ChangeBackground(PlayerGameEntities.ChampionShipDataList[cup].Sprites[track]);
                        ExtraItems[k].SetTrackIdChampionShipIndexTrackIndex(tracks[index], cup, track);
                    }

                    chain.Add(Extras[k].GetComponent<Button>());
                }

                Rewire(chain, buttons);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning("Could not update the track buttons: " + ex);
            }
        }

        static void EnsureExtras(MenuHDTrackSelection menu, Button[] buttons, int needed)
        {
            if (owner != menu)
            {
                Extras.Clear();
                ExtraItems.Clear();
                owner = menu;
            }

            while (Extras.Count < needed)
            {
                int k = Extras.Count;
                Button template = buttons[3];
                GameObject clone = UnityEngine.Object.Instantiate(template.gameObject, template.transform.parent);
                clone.name = "GKFR_ExtraTrack" + k;
                Place((RectTransform)clone.transform, buttons, k);

                int voteIndex = 5 + k;
                Button button = clone.GetComponent<Button>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => menu.OnSubmitTrack(voteIndex));
                AddSelectListener(button, () => ShowTrackName(menu, voteIndex));

                Extras.Add(clone);
                ExtraItems.Add(clone.GetComponent<HD_TrackSelection_Item>());
            }
        }

        // Vanilla tiles are placed by the scene. With a layout group the clone is placed automatically; without one the
        // extra tiles go on a second row below the first four, using the distance between two neighbouring tiles.
        static void Place(RectTransform clone, Button[] buttons, int k)
        {
            Transform parent = clone.parent;
            if (parent.GetComponent<LayoutGroup>() != null)
            {
                clone.SetAsLastSibling();
                return;
            }

            var first = (RectTransform)buttons[0].transform;
            var second = (RectTransform)buttons[1].transform;
            Vector2 pitch = second.anchoredPosition - first.anchoredPosition;
            Vector2 row = pitch.x != 0f ? new Vector2(0f, -(first.rect.height + 24f)) : new Vector2(first.rect.width + 24f, 0f);
            int column = k % 4;
            int line = 1 + k / 4;
            clone.anchoredPosition = first.anchoredPosition + pitch * column + row * line;
            Plugin.Log.LogInfo("Extra track tile " + k + " placed at " + clone.anchoredPosition + " (pitch " + pitch + ")");
        }

        static void AddSelectListener(Button button, UnityAction action)
        {
            // BetterButton.SelectAction is a UnityEvent that fires when the button gets focus.
            PropertyInfo property = button.GetType().GetProperty("SelectAction");
            var evt = property != null ? property.GetValue(button, null) as UnityEvent : null;
            if (evt != null)
            {
                evt.RemoveAllListeners();
                evt.AddListener(action);
            }
        }

        static void ShowTrackName(MenuHDTrackSelection menu, int index)
        {
            try
            {
                TrackId[] tracks = GkNetMgr.Instance.CurrentRoom.MenuTracks;
                int cup, track;
                GkUtils.GetChampionshipAndTrackFromTrackId(tracks[index], out cup, out track);
                ChampionShipData data = PlayerGameEntities.ChampionShipDataList[cup];
                data.Localize();
                object title = TitleField != null ? TitleField.GetValue(menu) : null;
                PropertyInfo text = title != null ? title.GetType().GetProperty("text") : null;
                if (text != null)
                {
                    text.SetValue(title, data.TracksName[track], null);
                }
            }
            catch
            {
            }
        }

        // The vanilla order of explicit navigation: a row (left/right) or a column (up/down). Same axis for every visible tile.
        static void Rewire(List<Button> chain, Button[] original)
        {
            Navigation sample = original[0].navigation;
            bool horizontal = original[1].navigation.selectOnLeft != null || original[1].navigation.selectOnRight != null ||
                              sample.selectOnRight != null;
            for (int i = 0; i < chain.Count; i++)
            {
                var nav = new Navigation();
                nav.mode = Navigation.Mode.Explicit;
                Selectable before = i > 0 ? chain[i - 1] : null;
                Selectable after = i < chain.Count - 1 ? chain[i + 1] : null;
                if (horizontal)
                {
                    nav.selectOnLeft = before;
                    nav.selectOnRight = after;
                }
                else
                {
                    nav.selectOnUp = before;
                    nav.selectOnDown = after;
                }

                chain[i].navigation = nav;
            }
        }

        public static void RefreshVotes()
        {
            try
            {
                for (int k = 0; k < Extras.Count; k++)
                {
                    if (!Extras[k].activeSelf)
                    {
                        continue;
                    }

                    int count = 0;
                    foreach (GkNetMgr.Player player in GkNetMgr.Instance.Players.Values)
                    {
                        if (player.TrackVote == 5 + k)
                        {
                            count++;
                        }
                    }

                    ExtraItems[k].ShowVote(true);
                    ExtraItems[k].SetVote(count);
                }
            }
            catch
            {
            }
        }
    }
}
