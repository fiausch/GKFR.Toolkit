using System;
using System.Collections;
using Aube.Relays;

namespace Aube;

public abstract class SaveContainer
{
	public enum LoadOption
	{
		HEADER,
		ALL
	}

	private SaveHeader m_header;

	private Relay<SaveContainer> m_synchronizeSaveRelay = new Relay<SaveContainer>();

	private Relay<SaveContainer> m_synchronizeLoadRelay = new Relay<SaveContainer>();

	public abstract Version CurrentVersion { get; }

	public SaveHeader Header
	{
		get
		{
			return m_header;
		}
		protected set
		{
			m_header = value;
		}
	}

	public IRelayLink<SaveContainer> SynchronizeSaveRelay => m_synchronizeSaveRelay;

	public IRelayLink<SaveContainer> SynchronizeLoadRelay => m_synchronizeLoadRelay;

	public SaveContainer(string name)
	{
		Header = CreateHeader(name);
	}

	public abstract IEnumerator LoadData(ISaveFormatter formatter);

	public virtual bool LoadHeader(ISaveFormatter formatter)
	{
		Header = formatter.Deserialize<SaveHeader>();
		return Header != null;
	}

	public abstract void SaveData(ISaveFormatter formatter);

	public virtual void SaveHeader(ISaveFormatter formatter, SaveHeader.Flags flags)
	{
		Header.Update(this, flags);
		formatter.Serialize(Header);
	}

	public void DispatchSaveRelay()
	{
		m_synchronizeSaveRelay.Dispatch(this);
	}

	public void DispatchLoadRelay()
	{
		m_synchronizeLoadRelay.Dispatch(this);
	}

	protected virtual SaveHeader CreateHeader(string name)
	{
		return new SaveHeader(name);
	}

	protected void ClearListeners()
	{
		m_synchronizeSaveRelay.RemoveAll();
		m_synchronizeLoadRelay.RemoveAll();
	}
}
