using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Aube;

public static class PoolManager
{
	public interface IObject
	{
		void Reset();
	}

	public interface IPool
	{
		T Acquire<T>() where T : class, IObject, new();

		T AcquireNoLock<T>() where T : class, IObject, new();

		T AcquireNoLockNoExpand<T>() where T : class, IObject, new();

		T Acquire<T>(Type type) where T : class, IObject;

		void Release<T>(ref T obj) where T : class, IObject;

		void Release<T>(T obj) where T : class, IObject;

		void ReleaseNoLock<T>(T obj) where T : class, IObject;

		void ReleaseNoLockNoCheck<T>(T obj) where T : class, IObject;

		void Reserve<T>(int size) where T : class, IObject, new();

		void Clear();
	}

	public class Pool<T_OBJECT> : IPool where T_OBJECT : class, IObject, new()
	{
		private class DebugInfo
		{
			public bool Used { get; set; }

			public string Stack { get; set; }
		}

		private class EquatableWeakReference : IEquatable<EquatableWeakReference>
		{
			private int m_targetHashCode;

			private WeakReference<IObject> m_reference = new WeakReference<IObject>(null);

			public bool IsAlive => Target != null;

			private IObject Target
			{
				get
				{
					if (!m_reference.TryGetTarget(out var target))
					{
						return null;
					}
					return target;
				}
				set
				{
					m_targetHashCode = ((value != null) ? RuntimeHelpers.GetHashCode(value) : 0);
					m_reference.SetTarget(value);
				}
			}

			public EquatableWeakReference(IObject target)
			{
				Target = target;
			}

			public EquatableWeakReference Setup(IObject target)
			{
				Target = target;
				return this;
			}

			public override int GetHashCode()
			{
				return m_targetHashCode;
			}

			public override bool Equals(object other)
			{
				return Equals(other as EquatableWeakReference);
			}

			public bool Equals(EquatableWeakReference other)
			{
				if (other != null)
				{
					return other.Target == Target;
				}
				return false;
			}
		}

		private static Pool<T_OBJECT> s_instance;

		private Type m_type;

		private List<IObject> m_list = new List<IObject>();

		public static Pool<T_OBJECT> Instance => s_instance ?? new Pool<T_OBJECT>();

		public T Acquire<T>() where T : class, IObject, new()
		{
			T val = null;
			lock (s_lock)
			{
				return AcquireNoLock<T>();
			}
		}

		public T Acquire<T>(Type type) where T : class, IObject
		{
			T val = null;
			lock (s_lock)
			{
				return AcquireNoLock<T>(type);
			}
		}

		public T AcquireNoLock<T>() where T : class, IObject, new()
		{
			T val = null;
			if (m_list.Count > 0)
			{
				return AcquireNoLockNoExpand<T>();
			}
			return CreateObject<T>();
		}

		public T AcquireNoLockNoExpand<T>() where T : class, IObject, new()
		{
			T result = m_list[m_list.Count - 1] as T;
			m_list.RemoveAt(m_list.Count - 1);
			return result;
		}

		private T AcquireNoLock<T>(Type type) where T : class, IObject
		{
			T val = null;
			if (m_list.Count > 0)
			{
				val = m_list[m_list.Count - 1] as T;
				m_list.RemoveAt(m_list.Count - 1);
			}
			else
			{
				val = CreateObject<T>(type) as T;
			}
			return val;
		}

		public void Release<T>(ref T obj) where T : class, IObject
		{
			lock (s_lock)
			{
				ReleaseNoLock(obj);
			}
			obj = null;
		}

		public void Release<T>(T obj) where T : class, IObject
		{
			Release(ref obj);
		}

		public void ReleaseNoLock<T>(T obj) where T : class, IObject
		{
			ReleaseNoLockNoCheck(obj);
		}

		public void ReleaseNoLockNoCheck<T>(T obj) where T : class, IObject
		{
			obj.Reset();
			m_list.Add(obj);
		}

		public void Reserve<T>(int size) where T : class, IObject, new()
		{
			lock (s_lock)
			{
				if (m_list.Count < size)
				{
					m_list.Capacity = size;
					while (m_list.Count < size)
					{
						T item = CreateObject<T>();
						m_list.Add(item);
					}
				}
			}
		}

		public void Clear()
		{
			lock (s_lock)
			{
				m_list.Clear();
			}
		}

		protected Pool()
		{
			lock (s_lock)
			{
				m_type = typeof(T_OBJECT);
				s_instance = this;
				s_pools.Add(m_type, this);
			}
		}

		private T CreateObject<T>() where T : class, IObject, new()
		{
			T val = new T();
			val.Reset();
			return val;
		}

		private IObject CreateObject<T>(Type type) where T : class, IObject
		{
			IObject obj = Activator.CreateInstance(m_type, nonPublic: true) as IObject;
			obj.Reset();
			return obj;
		}
	}

	private static bool s_checkEnabled = true;

	private static bool s_stackEnabled = false;

	private static object s_lock = new object();

	private static Dictionary<Type, IPool> s_pools = new Dictionary<Type, IPool>();

	public static bool CheckEnabled
	{
		get
		{
			return s_checkEnabled;
		}
		set
		{
			s_checkEnabled = value;
		}
	}

	public static Pool<T> FindPool<T>() where T : class, IObject, new()
	{
		Pool<T> pool = null;
		lock (s_lock)
		{
			return FindPoolNoLock<T>();
		}
	}

	public static IPool FindPool<T>(Type type) where T : class, IObject
	{
		IPool pool = null;
		lock (s_lock)
		{
			return FindPoolNoLock<T>(type);
		}
	}

	public static T Acquire<T>() where T : class, IObject, new()
	{
		return FindPool<T>().Acquire<T>();
	}

	public static T Acquire<T>(Type type) where T : class, IObject
	{
		return FindPool<T>(type).Acquire<T>(type);
	}

	public static void OnDeserialized<T>(T obj) where T : class, IObject
	{
	}

	public static void Release<T>(T obj) where T : class, IObject
	{
		Release(ref obj);
	}

	public static void Release<T>(ref T obj) where T : class, IObject
	{
		if (obj != null)
		{
			Type type = obj.GetType();
			IPool pool = FindPoolNoCreate<T>(type);
			if (pool != null)
			{
				pool.Release(ref obj);
			}
			else
			{
				Log.Error($"PoolManager: {type.FullName} was released but was not pooled in the first place");
			}
		}
	}

	public static void Reserve<T>(int size, Type type = null) where T : class, IObject, new()
	{
		FindPool<T>().Reserve<T>(size);
	}

	public static void Clear<T>(Type type) where T : class, IObject
	{
		FindPool<T>(type).Clear();
	}

	public static void Clear<T>() where T : class, IObject, new()
	{
		FindPool<T>().Clear();
	}

	public static void Clear()
	{
		lock (s_lock)
		{
			foreach (KeyValuePair<Type, IPool> s_pool in s_pools)
			{
				s_pool.Value.Clear();
			}
		}
	}

	public static AList<T> AcquireListWithCapacity<T>(int capacity, bool prefill = false) where T : class, IObject, new()
	{
		lock (s_lock)
		{
			AList<T> aList = FindPoolNoLock<AList<T>>().AcquireNoLock<AList<T>>();
			if (aList.Capacity < capacity)
			{
				aList.Capacity = capacity;
			}
			if (prefill)
			{
				Pool<T> pool = FindPoolNoLock<T>();
				pool.Reserve<T>(capacity);
				for (int i = 0; i < capacity; i++)
				{
					T item = pool.AcquireNoLockNoExpand<T>();
					aList.Add(item);
				}
			}
			return aList;
		}
	}

	public static AList<T> AcquireListWithCapacity<T>(int capacity)
	{
		lock (s_lock)
		{
			AList<T> aList = FindPoolNoLock<AList<T>>().AcquireNoLock<AList<T>>();
			if (aList.Capacity < capacity)
			{
				aList.Capacity = capacity;
			}
			return aList;
		}
	}

	public static void ReleaseListAndContent<T>(AList<T> list) where T : class, IObject, new()
	{
		lock (s_lock)
		{
			Pool<T> pool = FindPoolNoLock<T>();
			foreach (T item in list)
			{
				pool.ReleaseNoLockNoCheck(item);
			}
			FindPoolNoLock<AList<T>>().ReleaseNoLockNoCheck(list);
		}
	}

	[RuntimeInitializeOnLoadMethod]
	private static void Initialize()
	{
		s_checkEnabled = GamePreferences.PoolManagerCheck.Value;
		s_stackEnabled = GamePreferences.PoolManagerStack.Value;
		GamePreferences.PoolManagerCheck.RegisterStateListener(OnSlowAssertionChanged, register: true);
		GamePreferences.PoolManagerStack.RegisterStateListener(OnPoolStackChanged, register: true);
	}

	private static Pool<T> FindPoolNoLock<T>() where T : class, IObject, new()
	{
		return Pool<T>.Instance;
	}

	private static IPool FindPoolNoLock<T>(Type type) where T : class, IObject
	{
		IPool pool = FindPoolNoLockNoCreate<T>(type);
		if (pool == null)
		{
			pool = Activator.CreateInstance(typeof(Pool<>).MakeGenericType(type), nonPublic: true) as IPool;
		}
		return pool;
	}

	private static IPool FindPoolNoLockNoCreate<T>(Type type) where T : class, IObject
	{
		IPool value = null;
		s_pools.TryGetValue(type, out value);
		return value;
	}

	private static IPool FindPoolNoCreate<T>(Type type) where T : class, IObject
	{
		IPool value = null;
		lock (s_lock)
		{
			s_pools.TryGetValue(type, out value);
			return value;
		}
	}

	private static void OnPoolStackChanged()
	{
	}

	private static void OnSlowAssertionChanged()
	{
	}
}
