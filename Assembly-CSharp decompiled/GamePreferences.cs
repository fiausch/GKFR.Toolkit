using System;
using System.Reflection;
using Aube;
using Aube.Relays;
using UnityEngine;

public static class GamePreferences
{
	public class ConsoleVariable<T> : IConsoleVariable
	{
		protected T m_value;

		protected string m_desc;

		protected Relay<ConsoleCommand.Parameters> m_commandCallback = new Relay<ConsoleCommand.Parameters>();

		protected Relay m_stateCallback = new Relay();

		public string Name { get; private set; }

		public T Value => m_value;

		public ConsoleVariable(string name, string desc, T defaultValue, Action<ConsoleCommand.Parameters> callback = null)
		{
			Name = name;
			m_desc = desc;
			m_value = AubePreferences.GetValue(Name, defaultValue);
			if (callback != null)
			{
				m_commandCallback.AddListener(callback);
			}
		}

		public void Create()
		{
			Aube.Singleton<ConsoleCommand>.Instance.CreateVariable(Name, m_value, m_desc, OnCommand);
			Aube.Singleton<ConsoleCommand>.Instance.RegisterVariableStateListener<T>(Name, OnVariableChanged, register: true);
		}

		public void RegisterCommandListener(Action<ConsoleCommand.Parameters> callback, bool register)
		{
			m_commandCallback.RegisterListener(callback, register);
		}

		public void RegisterStateListener(Action callback, bool register)
		{
			m_stateCallback.RegisterListener(callback, register);
		}

		public void Destroy()
		{
			Aube.Singleton<ConsoleCommand>.Instance?.RegisterVariableStateListener<T>(Name, OnVariableChanged, register: false);
			Aube.Singleton<ConsoleCommand>.Instance?.DestroyVariable(Name);
			m_commandCallback.RemoveAll();
			m_stateCallback.RemoveAll();
		}

		private T GetValue()
		{
			if (!Aube.Singleton<ConsoleCommand>.IsInstanced)
			{
				return m_value;
			}
			return Aube.Singleton<ConsoleCommand>.Instance.GetVariable(Name, m_value);
		}

		private void OnVariableChanged()
		{
			m_value = GetValue();
			m_stateCallback.Dispatch();
		}

		private void OnCommand(ConsoleCommand.Parameters parameters)
		{
			m_commandCallback.Dispatch(parameters);
		}
	}

	public interface IConsoleVariable
	{
		string Name { get; }

		void Create();

		void Destroy();
	}

	public static readonly ConsoleVariable<Log.Verbosity> LogVerbosity = new ConsoleVariable<Log.Verbosity>("Log.Verbosity", "log verbosity", Log.Verbosity.DEBUG);

	public static readonly ConsoleVariable<bool> LogAnimEvent = new ConsoleVariable<bool>("Log.AnimEvent", "log anim event", defaultValue: false);

	public static readonly ConsoleVariable<bool> LogGameState = new ConsoleVariable<bool>("Log.GameState", "log game state", defaultValue: true);

	public static readonly ConsoleVariable<bool> LogTimestamp = new ConsoleVariable<bool>("Log.Timestamp", "log timestamp", !Application.isEditor);

	public static readonly ConsoleVariable<bool> LogAssetBundle = new ConsoleVariable<bool>("Log.AssetBundle", "log AssetBundle info", defaultValue: false, ResourceManager.OnAssetBundleLog);

	public static readonly ConsoleVariable<bool> PoolManagerCheck = new ConsoleVariable<bool>("Debug.PoolManagerCheck", "Enable pool manager check", defaultValue: true);

	public static readonly ConsoleVariable<bool> PoolManagerStack = new ConsoleVariable<bool>("Debug.PoolManagerStack", "Enable pool manager stack", defaultValue: false);

	private static AList<IConsoleVariable> m_variables = null;

	public static readonly ConsoleVariable<bool> DebugMgr = new ConsoleVariable<bool>("Debug.Manager", "Enable Debug Manager ", defaultValue: true);

	public static readonly ConsoleVariable<bool> LogMgr = new ConsoleVariable<bool>("Debug.LogManager", "Enable Log Manager", defaultValue: false);

	public static readonly ConsoleVariable<bool> BonusAlwaysAvailable = new ConsoleVariable<bool>("Bonus.AlwaysAvailable", "Always have a bonus to launch", defaultValue: false);

	public static readonly ConsoleVariable<bool> DisplayPhysicsValues = new ConsoleVariable<bool>("Debug.DisplayPhysicsValues", "Show speed and other physics info in the HUD.", defaultValue: false);

	public static readonly ConsoleVariable<bool> Multiplayer = new ConsoleVariable<bool>("Multi.Enable", "Enable Multiplayer", defaultValue: true);

	public static readonly ConsoleVariable<bool> UnlockAll = new ConsoleVariable<bool>("UnlockAll", "Unlock all the championships, karts, etc.", defaultValue: false);

	public static readonly ConsoleVariable<bool> AnumanVersion = new ConsoleVariable<bool>("AnumanVersion", "Lock some features for anuman version", defaultValue: true);

	public static readonly ConsoleVariable<bool> PhysicsDebug = new ConsoleVariable<bool>("Physics.Debug", "Display physics debug info and enables real time vehicle tweaking (COG pos, etc)", defaultValue: false);

	public static readonly ConsoleVariable<bool> AIEnableStartBoost = new ConsoleVariable<bool>("AI EnableStartBoost", "Allow AIs to make a boost at the start of the race.", defaultValue: true);

	public static readonly ConsoleVariable<float> AI_ForceAIMaxAccel = new ConsoleVariable<float>("AI Force Max Accel", "Limit accelerator of AI", 1f);

	public static readonly ConsoleVariable<float> AI_PathDropOffset = new ConsoleVariable<float>("AI Path Drop Offset", "Vertical Offset when dropping AI path control points", 0.2f);

	public static readonly ConsoleVariable<bool> AI_Debug = new ConsoleVariable<bool>("AI Debug Tool", "Toggle AI Debug tool", defaultValue: false);

	public static readonly ConsoleVariable<Difficulty> NetAiDifficulty = new ConsoleVariable<Difficulty>("Net.AiDifficulty", "Choose the speed of the AIs in network multiplayer.", Difficulty.HARD);

	public static readonly ConsoleVariable<float> NetBackInTimeDelay = new ConsoleVariable<float>("Net.BackInTimeDelay", "Show the objects positions as they were that many seconds ago.", 0f);

	public static readonly ConsoleVariable<bool> NetCrossPlatform = new ConsoleVariable<bool>("Net.CrossPlatform", "Allow players from different platforms to play together.", defaultValue: false);

	public static readonly ConsoleVariable<bool> NetKinematicRemoteVehicles = new ConsoleVariable<bool>("Net.KinematicRemoteVehicles", "Disable Unity physics on remote vehicles.", defaultValue: true);

	public static readonly ConsoleVariable<bool> NetNewSync = new ConsoleVariable<bool>("Net.NewSync", "Enable the new method for synchronizing the objects positions in multiplayer.", defaultValue: true);

	public static readonly ConsoleVariable<float> NetNewSyncExtrapolationTime = new ConsoleVariable<float>("Net.NewSyncExtrapolationTime", "How far in the future is the point we are moving towards.", 0.4f);

	public static readonly ConsoleVariable<string> NetPhotonRegion = new ConsoleVariable<string>("Net.PhotonRegion", "Force a specific Photon cloud region.", "");

	public static readonly ConsoleVariable<string> NetRoomId = new ConsoleVariable<string>("Net.RoomId", "Force a room ID for network tests.", "");

	public static readonly ConsoleVariable<bool> NetTimers = new ConsoleVariable<bool>("Net.Timers", "Enable the timers that force going to the next state in multiplayer.", defaultValue: true);

	public static readonly ConsoleVariable<HumanPlayersPlacement> PlayersPlacementOnStartLine = new ConsoleVariable<HumanPlayersPlacement>("HumanPlayersPlacement", "Choose where the player karts are placed on the start line (FRONT/MIXED/BACK).", HumanPlayersPlacement.BACK);

	public static readonly ConsoleVariable<bool> DisableWarningAnims = new ConsoleVariable<bool>("DisableWarningAnims", "Disable the anims in the menu to avoid getting warnings all the time.", defaultValue: false);

	public static readonly ConsoleVariable<bool> EnableLocalWireless = new ConsoleVariable<bool>("LW", "Enable the local wireless button in the menu.", defaultValue: true);

	public static IReadList<IConsoleVariable> GetVariables()
	{
		if (m_variables == null)
		{
			m_variables = new AList<IConsoleVariable>();
			FieldInfo[] fields = typeof(GamePreferences).GetFields(BindingFlags.Static | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			{
				if (fields[i].GetValue(null) is IConsoleVariable item)
				{
					m_variables.Add(item);
				}
			}
			m_variables.Sort((IConsoleVariable x, IConsoleVariable y) => string.Compare(x.Name, y.Name));
		}
		return m_variables;
	}
}
