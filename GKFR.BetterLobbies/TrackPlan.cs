using System;
using System.Collections.Generic;

namespace GKFR.BetterLobbies
{
    /// <summary>
    /// Builds the list of tracks the lobby votes on.
    ///
    /// The game keeps it in the Photon room property "t": an array of TrackId. The vanilla layout has 5 entries:
    /// 4 tracks (vote buttons 0-3) and entry 4, the track the RANDOM button leads to. Votes are indexes into that
    /// array, and when nobody votes the LAST entry wins, so the layout below keeps those two rules true:
    ///
    ///   up to 4 choices : [t0, t1, t2, t3, R]          (unused slots repeat a track; they are hidden for players with this mod)
    ///   5 to 8 choices  : [t0, t1, t2, t3, R, t4 .. t(n-1), R]
    ///
    /// Players without this mod still see the first five entries and can vote on all of them.
    /// </summary>
    internal static class TrackPlan
    {
        static readonly System.Random Rng = new System.Random();

        public static List<TrackId> AllTracks()
        {
            var all = new List<TrackId>();
            foreach (TrackId id in Enum.GetValues(typeof(TrackId)))
            {
                if (id != TrackId.NONE && id != TrackId.COUNT)
                {
                    all.Add(id);
                }
            }

            return all;
        }

        public static HashSet<TrackId> Banned()
        {
            var banned = new HashSet<TrackId>();
            foreach (string part in Settings.Banned.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                try
                {
                    banned.Add((TrackId)Enum.Parse(typeof(TrackId), part.Trim(), true));
                }
                catch (ArgumentException)
                {
                }
            }

            return banned;
        }

        public static void SaveBanned(HashSet<TrackId> banned)
        {
            var names = new List<string>();
            foreach (TrackId id in AllTracks())
            {
                if (banned.Contains(id))
                {
                    names.Add(id.ToString());
                }
            }

            Settings.Banned.Value = string.Join(",", names.ToArray());
        }

        public static TrackId[] Build()
        {
            HashSet<TrackId> banned = Banned();
            var pool = new List<TrackId>();
            foreach (TrackId id in AllTracks())
            {
                if (!banned.Contains(id))
                {
                    pool.Add(id);
                }
            }

            if (pool.Count == 0)
            {
                Plugin.Log.LogWarning("Every track is banned: ignoring the bans for this draw.");
                pool = AllTracks();
            }

            // Fisher-Yates shuffle.
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = Rng.Next(i + 1);
                TrackId swap = pool[i];
                pool[i] = pool[j];
                pool[j] = swap;
            }

            int choices = Math.Max(1, Math.Min(8, Settings.Choices.Value));
            choices = Math.Min(choices, pool.Count);
            TrackId random = pool[Rng.Next(pool.Count)];

            if (choices <= 4)
            {
                var plan = new TrackId[5];
                for (int i = 0; i < 4; i++)
                {
                    plan[i] = pool[i % choices];
                }

                plan[4] = random;
                return plan;
            }

            var big = new TrackId[choices + 2];
            for (int i = 0; i < 4; i++)
            {
                big[i] = pool[i];
            }

            big[4] = random;
            for (int i = 4; i < choices; i++)
            {
                big[i + 1] = pool[i];
            }

            big[choices + 1] = random;
            return big;
        }

        /// <summary>How many of the 4 normal vote buttons are real choices (the rest only repeat earlier tracks).</summary>
        public static bool IsDuplicateSlot(TrackId[] tracks, int index)
        {
            for (int j = 0; j < index; j++)
            {
                if (tracks[j] == tracks[index])
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Number of extra tracks beyond the 4 buttons (entries 5 .. Length-2).</summary>
        public static int ExtraCount(TrackId[] tracks)
        {
            return tracks != null && tracks.Length > 5 ? tracks.Length - 6 : 0;
        }
    }
}
