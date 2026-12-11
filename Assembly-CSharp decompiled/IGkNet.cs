using System;
using Photon.Pun;
using UnityEngine;

public interface IGkNet
{
	void CleanupAtRaceExit();

	void Connect(bool findBestServer = false);

	void CreateRoom(E_GameModeType gameMode, OSPlatform platform, int friendSlots);

	void Disconnect();

	void EnableTransfers(bool enable);

	void EndSynchronization();

	double GetNetworkTime();

	void GoToRace();

	void GoToResults();

	void JoinRoom(GkNetMgr.Room room);

	void KickPlayer(int playerRoomId);

	void LeaveRoom(Action<bool> callback = null);

	void OpenRoomToNewPlayers(bool open);

	void SetRoomFriendSlots(int friendSlots, int freeFriendSlots);

	void RespawnKart(int driverId);

	void SendInstantiateDriver(Driver driver, Vector3 position, Quaternion rotation);

	void SendBuildDriver(int characterIndex, int kartIndex, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAi, bool isLocal, E_AILevel aiLevel, string nickname, Vector3 color, string playerOnlineId, int multiplayerRankScore);

	void SendEventTimer(float timer, GkNetMgr.TimerState state);

	void SetSynchronizationPoint(GkNetMgr.SynchroPoint point);

	void SetTrack(int gameModeType, int championshipIndex, int trackIndex, int difficulty);

	void SetMenuTracks(TrackId[] trackIds, Action callback);

	void VoteForTrack(int menuTracksIndex);

	int AllocateViewId(GameObject obj);

	void AssignViewId(GameObject obj, int viewId, int ownerDriverId);

	int GetViewId(GameObject obj);

	GameObject GetGameObject(int viewId);

	bool IsGameObjectMine(GameObject obj);

	bool IsGameObjectMyCreation(GameObject obj);

	int GetOwnerDriverId(GameObject obj);

	int AcquireViewId();

	void ReleaseViewId(GameObject obj);

	void TransferOwnership(GameObject obj, int driverId);

	void LoadLevelFinalization();

	void Rpc(MonoBehaviour monoBehaviour, string rpcName, RpcTarget target, object[] parameters);

	void RpcLessImportant(MonoBehaviour monoBehaviour, string rpcName, RpcTarget target, int maxInFifo, object[] parameters);

	bool IsBusy();

	void RequestRoomsList();

	void FindFriends();
}
