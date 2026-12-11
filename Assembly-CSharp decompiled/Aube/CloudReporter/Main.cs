using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Aube.CloudReporter;

public static class Main
{
	private class ConnectionState
	{
		public Socket m_dataSocket;

		public byte[] m_buffer = new byte[1024];

		public MessagePool m_messagePool;

		public Message m_pendingMessage;
	}

	private const int SENT_INFO_MAX_PENDING_COUNT = 128;

	private const int RECEIVED_INFO_MAX_PENDING_COUNT = 32;

	private static MessageQueue s_senderQueue = new MessageQueue();

	private static MessageQueue s_receiverQueue = new MessageQueue();

	private static MessagePool s_poolForSending = new MessagePool(1024, 128);

	private static MessagePool s_poolForReceiving = new MessagePool(1024, 32);

	private static Thread s_serverThread = null;

	private static Thread s_senderThread = null;

	private static ManualResetEvent s_readyToProcessConnections = new ManualResetEvent(initialState: false);

	private static Socket s_serverSocket = null;

	private static ConnectionState s_currentConnection = null;

	private static bool s_isInitialized = false;

	private static bool s_isSendMessageEnabled = false;

	private static IReadOnlyDictionary<string, MessageDelegate> s_operationCallbacks = null;

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void InitAsServer(bool isSendMessageEnabled, params KeyValuePair<string, MessageDelegate>[] operationCallbacks)
	{
		InitCommon(isSendMessageEnabled, operationCallbacks);
		CreateServerThread();
		CreateSenderThread();
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void InitAsClient(string targetIP, bool isSendMessageEnabled, params KeyValuePair<string, MessageDelegate>[] operationCallbacks)
	{
		InitCommon(isSendMessageEnabled, operationCallbacks);
		CreateConnectToServerAndSenderThread(targetIP);
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void Terminate()
	{
		if (s_isInitialized)
		{
			s_isInitialized = false;
			TerminateCommunications();
			TerminateSenderThread();
			TerminateServerThread();
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void Update()
	{
		if (!s_isInitialized)
		{
			return;
		}
		while (true)
		{
			Message message = s_receiverQueue.TryDequeueMessage();
			if (message == null)
			{
				break;
			}
			try
			{
				if (message.IsInParameterMode && message.CommandLen > 1)
				{
					string text = Encoding.ASCII.GetString(message.Content, 0, message.CommandLen - 1);
					if (s_operationCallbacks.TryGetValue(text, out var value))
					{
						value(message);
					}
					else
					{
						Debug.LogError((object)("Cloud reporter : incoming message " + text + " was not handled"));
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError((object)("Cloud reporter : exception while processing incoming message : " + ex.ToString()));
			}
			s_poolForReceiving.RecycleMessage(message);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void SendMessage(string command, string strOptional, byte[] bytesOptional)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void SendMessage(string command, string strOptional, byte[] bytesOptional, int w1)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void SendMessage(string command, string strOptional, byte[] bytesOptional, int w1, int w2)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void SendMessage(string command, string strOptional, byte[] bytesOptional, int w1, int w2, int w3)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void SendMessage(string command, string strOptional, byte[] bytesOptional, int w1, int w2, int w3, int w4)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private static void SendMessage(string command, string str, byte[] bytes, int intCount, int w1, int w2, int w3, int w4, int w5, int w6, int w7, int w8, int w9, int w10)
	{
		if (s_currentConnection != null && s_isInitialized && s_isSendMessageEnabled)
		{
			Message message = s_poolForSending.FetchNewMessage(command);
			if (message == null)
			{
				Debug.LogError((object)"Too many messages are being sent");
			}
			else if (message.SetupParameters(str, bytes, intCount, w1, w2, w3, w4, w5, w6, w7, w8, w9, w10))
			{
				s_senderQueue.EnqueueMessage(message);
			}
			else
			{
				s_poolForSending.RecycleMessage(message);
			}
		}
	}

	private static void CreateSenderThread()
	{
		s_senderThread = new Thread(SenderThread);
		s_senderThread.Start();
	}

	private static void CreateServerThread()
	{
		s_serverThread = new Thread(ServerThread);
		s_serverThread.Start();
	}

	private static void TerminateCommunications()
	{
		try
		{
			if (s_currentConnection != null)
			{
				EndConnection(s_currentConnection.m_dataSocket);
			}
		}
		catch (Exception)
		{
		}
		EndConnection(s_serverSocket);
		Thread.Sleep(500);
	}

	private static void TerminateServerThread()
	{
		if (s_serverThread != null)
		{
			s_serverThread.Abort();
		}
	}

	private static void TerminateSenderThread()
	{
		if (s_senderThread != null)
		{
			s_senderThread.Abort();
		}
	}

	private static void CreateConnectToServerAndSenderThread(string targetIP)
	{
		s_senderThread = new Thread(() =>
		{
			ConnectToServerAndSendDataThread(targetIP);
		});
		s_senderThread.Start();
	}

	private static void ConnectToServerAndSendDataThread(string targetAddress)
	{
		try
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(targetAddress);
			foreach (IPAddress obj in hostAddresses)
			{
				IPEndPoint remoteEP = new IPEndPoint(obj, 10111);
				Socket socket = new Socket(obj.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				try
				{
					socket.Connect(remoteEP);
					s_currentConnection = new ConnectionState();
					s_currentConnection.m_dataSocket = socket;
					s_currentConnection.m_messagePool = s_poolForReceiving;
					socket.BeginReceive(s_currentConnection.m_buffer, 0, 1024, SocketFlags.None, ReadIncomingDataCallback, s_currentConnection);
					SenderThread();
					return;
				}
				catch (Exception)
				{
				}
			}
			Console.Error.WriteLine("Cannot connect to {0}", targetAddress);
		}
		catch (Exception)
		{
		}
	}

	private static void SenderThread()
	{
		try
		{
			while (true)
			{
				Message message = s_senderQueue.TryDequeueMessage();
				if (message == null)
				{
					Thread.Sleep(100);
					continue;
				}
				if (s_currentConnection == null)
				{
					Thread.Yield();
				}
				else
				{
					try
					{
						s_currentConnection.m_dataSocket.Send(message.Content, message.ContentSize, SocketFlags.None);
					}
					catch (Exception ex)
					{
						Debug.LogError((object)("Exception " + ex.ToString()));
					}
				}
				s_poolForSending.RecycleMessage(message);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void InitCommon(bool isSendMessageEnabled, params KeyValuePair<string, MessageDelegate>[] operationCallbacks)
	{
		s_isSendMessageEnabled = isSendMessageEnabled;
		Dictionary<string, MessageDelegate> dictionary = new Dictionary<string, MessageDelegate>();
		for (int i = 0; i < operationCallbacks.Length; i++)
		{
			KeyValuePair<string, MessageDelegate> keyValuePair = operationCallbacks[i];
			dictionary.Add(keyValuePair.Key, keyValuePair.Value);
		}
		s_operationCallbacks = dictionary;
		s_isInitialized = true;
	}

	private static void ServerThread()
	{
		IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Loopback, 10111);
		try
		{
			s_serverSocket = new Socket(iPEndPoint.Address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
			s_serverSocket.Bind(iPEndPoint);
			s_serverSocket.Listen(1);
			while (true)
			{
				s_readyToProcessConnections.Reset();
				s_serverSocket.BeginAccept(AcceptConnectionCallback, s_serverSocket);
				s_readyToProcessConnections.WaitOne();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError((object)("Exception " + ex.ToString()));
		}
	}

	private static void AcceptConnectionCallback(IAsyncResult asyncResult)
	{
		Socket socket = ((Socket)asyncResult.AsyncState).EndAccept(asyncResult);
		ConnectionState connectionState = s_currentConnection;
		if (connectionState != null && connectionState.m_dataSocket.Connected)
		{
			socket.Shutdown(SocketShutdown.Both);
			socket.Close();
		}
		else
		{
			s_currentConnection = new ConnectionState();
			s_currentConnection.m_dataSocket = socket;
			s_currentConnection.m_messagePool = s_poolForReceiving;
			socket.BeginReceive(s_currentConnection.m_buffer, 0, 1024, SocketFlags.None, ReadIncomingDataCallback, s_currentConnection);
		}
		s_readyToProcessConnections.Set();
	}

	private static void ReadIncomingDataCallback(IAsyncResult asyncResult)
	{
		ConnectionState connectionState = (ConnectionState)asyncResult.AsyncState;
		Socket dataSocket = connectionState.m_dataSocket;
		int num = dataSocket.EndReceive(asyncResult);
		if (num <= 0)
		{
			EndConnection(connectionState.m_dataSocket);
			return;
		}
		int num2 = 0;
		while (num > 0)
		{
			if (connectionState.m_pendingMessage == null)
			{
				while (true)
				{
					connectionState.m_pendingMessage = connectionState.m_messagePool.FetchNewMessage(null);
					if (connectionState.m_pendingMessage != null)
					{
						break;
					}
					Thread.Yield();
				}
			}
			while (!connectionState.m_pendingMessage.IsInParameterMode && num > 0)
			{
				if (connectionState.m_pendingMessage.AppendNetworkPacketByte(connectionState.m_buffer[num2]))
				{
					num2++;
					num--;
					continue;
				}
				Debug.LogError((object)"Error in message format while fetching command header itself");
				EndConnection(connectionState.m_dataSocket);
				return;
			}
			if (num > 0 && connectionState.m_pendingMessage.IsInParameterMode)
			{
				int num3 = connectionState.m_pendingMessage.RemainingParameterBytes;
				if (num3 > num)
				{
					num3 = num;
				}
				if (num3 > 0)
				{
					int currentOffset = 0;
					byte[] array = connectionState.m_pendingMessage.GrabNewParameterBytes(num3, out currentOffset);
					if (array == null)
					{
						EndConnection(connectionState.m_dataSocket);
						return;
					}
					Buffer.BlockCopy(connectionState.m_buffer, num2, array, currentOffset, num3);
					num2 += num3;
					num -= num3;
				}
			}
			if (connectionState.m_pendingMessage.IsInParameterMode && connectionState.m_pendingMessage.RemainingParameterBytes == 0)
			{
				s_receiverQueue.EnqueueMessage(connectionState.m_pendingMessage);
				connectionState.m_pendingMessage = null;
			}
		}
		dataSocket.BeginReceive(connectionState.m_buffer, 0, 1024, SocketFlags.None, ReadIncomingDataCallback, connectionState);
	}

	private static void EndConnection(Socket s)
	{
		if (s == null)
		{
			return;
		}
		try
		{
			s.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontLinger, optionValue: false);
			s.Shutdown(SocketShutdown.Both);
		}
		catch (Exception)
		{
		}
		try
		{
			s.Close();
		}
		catch (Exception)
		{
		}
	}
}
