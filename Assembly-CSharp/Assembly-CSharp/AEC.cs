using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Assets.Scripts.NetworkClient.CommClasses;
using NativeWebSocket;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;

// Token: 0x020003CA RID: 970
public class AEC : MonoBehaviour
{
	// Token: 0x140000A1 RID: 161
	// (add) Token: 0x06001F78 RID: 8056 RVA: 0x000C14A0 File Offset: 0x000BF6A0
	// (remove) Token: 0x06001F79 RID: 8057 RVA: 0x000C14D8 File Offset: 0x000BF6D8
	public event Action<string> OnConnect;

	// Token: 0x140000A2 RID: 162
	// (add) Token: 0x06001F7A RID: 8058 RVA: 0x000C1510 File Offset: 0x000BF710
	// (remove) Token: 0x06001F7B RID: 8059 RVA: 0x000C1548 File Offset: 0x000BF748
	public event Action<string> OnDisconnect;

	// Token: 0x140000A3 RID: 163
	// (add) Token: 0x06001F7C RID: 8060 RVA: 0x000C1580 File Offset: 0x000BF780
	// (remove) Token: 0x06001F7D RID: 8061 RVA: 0x000C15B8 File Offset: 0x000BF7B8
	public event Action<Response> ResponseReceived;

	// Token: 0x06001F7E RID: 8062 RVA: 0x000C15ED File Offset: 0x000BF7ED
	public static AEC getInstance()
	{
		return AEC.instance;
	}

	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x06001F7F RID: 8063 RVA: 0x000C15F4 File Offset: 0x000BF7F4
	public int ServerID
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x06001F80 RID: 8064 RVA: 0x000C15FC File Offset: 0x000BF7FC
	public int ID
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x06001F81 RID: 8065 RVA: 0x000C1604 File Offset: 0x000BF804
	public string IP
	{
		get
		{
			return this.ip;
		}
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x000C160C File Offset: 0x000BF80C
	private void Awake()
	{
		AEC.instance = this;
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x000C1614 File Offset: 0x000BF814
	private void Update()
	{
		List<AEC.AECEvent> obj = this.eventQ;
		lock (obj)
		{
			while (this.eventQ.Count > 0)
			{
				AEC.AECEvent aecevent = this.eventQ[0];
				this.eventQ.RemoveAt(0);
				aecevent.Fire();
			}
			goto IL_5B;
		}
		IL_4A:
		Response response = this.GetResponse();
		if (response != null)
		{
			this.OnResponseReceived(response);
		}
		IL_5B:
		if (this.GetQueueSize() <= 0)
		{
			this.dueRequests.Clear();
			this.sendThrottle.CollectDue(Time.realtimeSinceStartup, this.dueRequests);
			for (int i = 0; i < this.dueRequests.Count; i++)
			{
				this.sendRequestNow(this.dueRequests[i]);
			}
			return;
		}
		goto IL_4A;
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x000C16E0 File Offset: 0x000BF8E0
	private int GetQueueSize()
	{
		object obj = this.lockInputQ;
		int count;
		lock (obj)
		{
			count = this.inputQ.Count;
		}
		return count;
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x000C1728 File Offset: 0x000BF928
	private Response GetResponse()
	{
		object obj = this.lockInputQ;
		lock (obj)
		{
			if (this.inputQ.Count > 0)
			{
				Response result = this.inputQ[0];
				this.inputQ.RemoveAt(0);
				return result;
			}
		}
		return null;
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x000C1790 File Offset: 0x000BF990
	private void queueResponse(Response r)
	{
		object obj = this.lockInputQ;
		lock (obj)
		{
			this.inputQ.Add(r);
		}
	}

	// Token: 0x06001F87 RID: 8071 RVA: 0x000C17D8 File Offset: 0x000BF9D8
	private void queueEvent(AEC.AECEvent evt)
	{
		if (DateTime.UtcNow.Subtract(this.lastDisconnectMessageTimeStamp) < new TimeSpan(0, 0, 1))
		{
			evt.Message = this.disconnectMessage;
			this.disconnectMessage = null;
			this.lastDisconnectMessageTimeStamp = DateTime.MinValue;
		}
		List<AEC.AECEvent> obj = this.eventQ;
		lock (obj)
		{
			this.eventQ.Add(evt);
		}
	}

	// Token: 0x06001F88 RID: 8072 RVA: 0x000C1860 File Offset: 0x000BFA60
	protected void callConnectDelegate(string message)
	{
		if (this.OnConnect != null)
		{
			this.OnConnect(message);
		}
	}

	// Token: 0x06001F89 RID: 8073 RVA: 0x000C1876 File Offset: 0x000BFA76
	protected void DisconnectCallback(string message)
	{
		if (this.OnDisconnect != null)
		{
			this.OnDisconnect(message);
		}
	}

	// Token: 0x06001F8A RID: 8074 RVA: 0x000C188C File Offset: 0x000BFA8C
	protected void OnResponseReceived(Response r)
	{
		if (this.ResponseReceived != null)
		{
			try
			{
				this.ResponseReceived(r);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x000C18C8 File Offset: 0x000BFAC8
	public void connect(string hostname, int port, string wsUrl, int wsPort, int serverid)
	{
		this.id = serverid;
		this.ip = hostname;
		if (!string.IsNullOrEmpty(wsUrl) && wsPort > 0)
		{
			this.connectWebSocket(wsUrl, wsPort);
			return;
		}
		this.connectSocket(hostname, port, serverid);
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x000C18FA File Offset: 0x000BFAFA
	public void close()
	{
		if (this.webSocket != null)
		{
			WebSocket ws = this.webSocket;
			this.webSocket = null;
			AEC.closeWebSocket(ws);
		}
		this.closeSocket();
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x000C191C File Offset: 0x000BFB1C
	private void sendMessage(byte[] message)
	{
		if (this.webSocket != null)
		{
			this.sendWebSocket(this.webSocket, message);
			return;
		}
		this.sendSocketMessage(message);
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x000C193C File Offset: 0x000BFB3C
	private void connectWebSocket(string url, int port)
	{
		if (this.webSocket != null || (this.socket != null && this.socket.Connected))
		{
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "Failure: Socket had already been connected."));
			return;
		}
		this.sendThrottle.Reset();
		Debug.Log("Connecting to: " + url);
		WebSocket ws;
		try
		{
			Dictionary<string, string> headers = new Dictionary<string, string>
			{
				{
					"User-Agent",
					"UnityPlayer/" + Application.unityVersion
				}
			};
			ws = new WebSocket(url, headers);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("WebSocket could not be created for " + url + ": " + ex.Message);
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "The game is unable to connect to the server. Please try again later!"));
			return;
		}
		this.webSocket = ws;
		bool opened = false;
		ws.OnOpen += delegate()
		{
			if (ws != this.webSocket)
			{
				return;
			}
			opened = true;
			Debug.Log("CONNECTED SUCCESS");
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "Success"));
		};
		ws.OnMessage += delegate(byte[] data)
		{
			if (ws != this.webSocket)
			{
				return;
			}
			this.handleWebSocketData(data);
		};
		ws.OnError += delegate(string error)
		{
			Debug.LogWarning("WebSocket error (" + url + "): " + error);
		};
		ws.OnClose += delegate(WebSocketCloseCode code)
		{
			if (ws != this.webSocket)
			{
				return;
			}
			this.webSocket = null;
			if (!opened)
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"WebSocket could not connect to ",
					url,
					" (",
					code.ToString(),
					")"
				}));
				this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "The game is unable to connect to the server. Please try again later!"));
				return;
			}
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.DisconnectCallback), "Connection to the server lost. Please check your internet connection and try again."));
		};
		this.runWebSocket(ws);
		base.StartCoroutine(this.webSocketConnectTimeout(ws));
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x000C1ACC File Offset: 0x000BFCCC
	private void runWebSocket(WebSocket ws)
	{
		AEC.<runWebSocket>d__46 <runWebSocket>d__;
		<runWebSocket>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<runWebSocket>d__.ws = ws;
		<runWebSocket>d__.<>1__state = -1;
		<runWebSocket>d__.<>t__builder.Start<AEC.<runWebSocket>d__46>(ref <runWebSocket>d__);
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x000C1B03 File Offset: 0x000BFD03
	private IEnumerator webSocketConnectTimeout(WebSocket ws)
	{
		yield return new WaitForSecondsRealtime(5f);
		if (ws == this.webSocket && ws.State == WebSocketState.Connecting)
		{
			Debug.LogWarning("WebSocket connection timed out.");
			ws.CancelConnection();
		}
		yield break;
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x000C1B1C File Offset: 0x000BFD1C
	private void handleWebSocketData(byte[] data)
	{
		int num = 0;
		for (int i = 0; i <= data.Length; i++)
		{
			if (i >= data.Length || data[i] == 0)
			{
				int num2 = i - num;
				if (num2 > 0)
				{
					byte[] array = new byte[num2];
					Buffer.BlockCopy(data, num, array, 0, num2);
					this.WrapAndQueueResponse(array);
				}
				num = i + 1;
			}
		}
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x000C1B68 File Offset: 0x000BFD68
	private void sendWebSocket(WebSocket ws, byte[] message)
	{
		AEC.<sendWebSocket>d__49 <sendWebSocket>d__;
		<sendWebSocket>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<sendWebSocket>d__.ws = ws;
		<sendWebSocket>d__.message = message;
		<sendWebSocket>d__.<>1__state = -1;
		<sendWebSocket>d__.<>t__builder.Start<AEC.<sendWebSocket>d__49>(ref <sendWebSocket>d__);
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x000C1BA8 File Offset: 0x000BFDA8
	private static void closeWebSocket(WebSocket ws)
	{
		AEC.<closeWebSocket>d__50 <closeWebSocket>d__;
		<closeWebSocket>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<closeWebSocket>d__.ws = ws;
		<closeWebSocket>d__.<>1__state = -1;
		<closeWebSocket>d__.<>t__builder.Start<AEC.<closeWebSocket>d__50>(ref <closeWebSocket>d__);
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x000C1BE0 File Offset: 0x000BFDE0
	private void connectSocket(string hostname, int port, int serverid)
	{
		if (this.webSocket != null || (this.socket != null && this.socket.Connected))
		{
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "Failure: Socket had already been connected."));
			return;
		}
		this.sendThrottle.Reset();
		Debug.Log("CS AEC Init");
		this.readBuffer = new byte[this.readBufferSize];
		this.messageStream = new MemoryStream();
		this.dataResponses = new List<byte[]>();
		try
		{
			IPHostEntry hostEntry = Dns.GetHostEntry(hostname);
			if (hostEntry.AddressList.Length == 0)
			{
				Debug.Log("Could not resolve server DNS name: AddressList Length zero");
				this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "Hostname could not be resolved. Please check your internet connection and try again."));
			}
			else
			{
				for (int i = 0; i < hostEntry.AddressList.Length; i++)
				{
					IPAddress ipaddress = hostEntry.AddressList[i];
					Debug.Log(string.Concat(new string[]
					{
						"Resolved address: ",
						ipaddress.AddressFamily.ToString(),
						" ",
						ipaddress.ToString(),
						":",
						port.ToString()
					}));
					if ((ipaddress.AddressFamily == AddressFamily.InterNetworkV6 && Socket.OSSupportsIPv6) || (ipaddress.AddressFamily == AddressFamily.InterNetwork && Socket.OSSupportsIPv4))
					{
						try
						{
							Debug.Log(string.Concat(new string[]
							{
								"Connecting to: ",
								ipaddress.AddressFamily.ToString(),
								" ",
								ipaddress.ToString(),
								":",
								port.ToString()
							}));
							this.socket = new Socket(ipaddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
							IPEndPoint remoteEP = new IPEndPoint(ipaddress, port);
							this.socket.BeginConnect(remoteEP, new AsyncCallback(this.handleConnect), this.socket);
							AEC.connectDone.Reset();
							if (!AEC.connectDone.WaitOne(1000, true))
							{
								throw new Exception("Connection timed out.");
							}
							this.socket.BeginReceive(this.readBuffer, 0, this.readBufferSize, SocketFlags.None, new AsyncCallback(this.handleData), this.socket);
							this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "Success"));
							return;
						}
						catch (Exception ex)
						{
							Debug.Log(ex.ToString());
							this.socket.Close();
							this.socket = null;
						}
					}
				}
				Debug.Log("Error: Could not connect to resolved address.");
				this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "The game is unable to connect to the server. Please try again later!"));
			}
		}
		catch (SocketException ex2)
		{
			if (ex2.ErrorCode == 11001)
			{
				this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "Hostname could not be resolved. Please check your internet connection and try again."));
			}
			else
			{
				Debug.LogException(ex2);
				this.queueEvent(new AEC.AECEvent(new Action<string>(this.callConnectDelegate), "The game is unable to connect to the server. Please try again later!"));
			}
		}
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x000C1F0C File Offset: 0x000C010C
	private void handleConnect(IAsyncResult ar)
	{
		try
		{
			((Socket)ar.AsyncState).EndConnect(ar);
			AEC.connectDone.Set();
		}
		catch (Exception ex)
		{
			if (!(ex is ObjectDisposedException))
			{
				Debug.LogException(ex);
			}
		}
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x000C1F58 File Offset: 0x000C0158
	private void closeSocket()
	{
		try
		{
			if (this.socket != null)
			{
				if (this.socket.Connected)
				{
					try
					{
						this.socket.Shutdown(SocketShutdown.Both);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
				this.socket.Close();
				this.socket = null;
			}
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
	}

	// Token: 0x06001F97 RID: 8087 RVA: 0x000C1FC8 File Offset: 0x000C01C8
	private void handleData(IAsyncResult ar)
	{
		int num = 0;
		try
		{
			Socket socket = ar.AsyncState as Socket;
			if (socket != null)
			{
				SocketError socketError;
				num = socket.EndReceive(ar, out socketError);
				if (socketError != SocketError.Success)
				{
					Debug.LogException(new Exception("AQ3DException: Socket.EndReceive(): SocketError:" + socketError.ToString()));
				}
			}
		}
		catch (SocketException ex)
		{
			if (ex.ErrorCode != 10054)
			{
				Debug.LogError("Socket ErrorCode:" + ex.ErrorCode.ToString());
				Debug.LogException(ex);
			}
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.DisconnectCallback), "Connection to the server lost. Please check your internet connection and try again."));
			return;
		}
		catch (Exception ex2)
		{
			if (!(ex2 is ObjectDisposedException))
			{
				Debug.LogException(ex2);
			}
		}
		if (num <= 0)
		{
			Debug.Log("0 bytes received!");
			this.close();
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.DisconnectCallback), "Connection to the server lost. Please check your internet connection and try again."));
			return;
		}
		int num2 = 0;
		int num3 = 0;
		while ((num3 = Array.IndexOf<byte>(this.readBuffer, 0, num3)) > -1 && num3 < num)
		{
			this.messageStream.Write(this.readBuffer, num2, num3 - num2);
			num3++;
			num2 = num3;
			this.dataResponses.Add(this.messageStream.ToArray());
			this.messageStream = new MemoryStream(this.maxMessageLength);
		}
		if (num2 < num)
		{
			this.messageStream.Write(this.readBuffer, num2, num - num2);
		}
		while (this.dataResponses.Count > 0)
		{
			byte[] data = this.dataResponses[0];
			this.dataResponses.RemoveAt(0);
			this.WrapAndQueueResponse(data);
		}
		this.socket.BeginReceive(this.readBuffer, 0, this.readBufferSize, SocketFlags.None, new AsyncCallback(this.handleData), this.socket);
	}

	// Token: 0x06001F98 RID: 8088 RVA: 0x000C21A4 File Offset: 0x000C03A4
	private void sendSocketMessage(byte[] message)
	{
		byte[] array = new byte[message.Length + 1];
		Buffer.BlockCopy(message, 0, array, 0, message.Length);
		array[message.Length] = 0;
		if (this.socket == null)
		{
			Debug.LogError("Error: Attempting to send on null socket.");
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.DisconnectCallback), "Connection to the server lost. Please check your internet connection and try again."));
			return;
		}
		if (!this.socket.Connected)
		{
			Debug.LogError("Error: Socket is not connected.");
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.DisconnectCallback), "Connection to the server lost. Please check your internet connection and try again."));
			return;
		}
		this.socket.BeginSend(array, 0, array.Length, SocketFlags.None, new AsyncCallback(this.sendCallback), this.socket);
	}

	// Token: 0x06001F99 RID: 8089 RVA: 0x000C2258 File Offset: 0x000C0458
	private void sendCallback(IAsyncResult ar)
	{
		try
		{
			((Socket)ar.AsyncState).EndSend(ar);
		}
		catch (Exception ex)
		{
			if (!(ex is ObjectDisposedException))
			{
				Debug.LogException(ex);
			}
			this.queueEvent(new AEC.AECEvent(new Action<string>(this.DisconnectCallback), "Connection to the server lost. Please check your internet connection and try again."));
		}
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x000C22B8 File Offset: 0x000C04B8
	public void Disconnect()
	{
		this.close();
		this.queueEvent(new AEC.AECEvent(new Action<string>(this.DisconnectCallback), "Disconnect"));
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x000C22DC File Offset: 0x000C04DC
	public void sendRequest(Request r)
	{
		ThrottleDecision throttleDecision = this.sendThrottle.Submit(r.type, r.cmd, r, new Func<Request, string>(this.Serialize), Time.realtimeSinceStartup);
		if (throttleDecision == ThrottleDecision.SendNow)
		{
			this.sendRequestNow(r);
			return;
		}
		if (throttleDecision != ThrottleDecision.DroppedQueueFull)
		{
			if (AEC.IsLogEnabled)
			{
				Debug.Log("AEC throttle " + r.type.ToString() + " " + r.cmd.ToString());
			}
			return;
		}
		Debug.LogWarning("AEC send queue full, dropped request type:" + r.type.ToString() + " cmd:" + r.cmd.ToString());
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x000C2380 File Offset: 0x000C0580
	private void sendRequestNow(Request r)
	{
		string text = this.Serialize(r);
		if (AEC.IsLogEnabled)
		{
			Debug.Log("AEC >> " + text);
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		byte[] array = new byte[bytes.Length + 2];
		array[0] = r.type;
		array[1] = r.cmd;
		Buffer.BlockCopy(bytes, 0, array, 2, bytes.Length);
		AEC.EncryptDecrypt(array);
		this.sendMessage(array);
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x000C23F0 File Offset: 0x000C05F0
	private static void EncryptDecrypt(byte[] data)
	{
		byte[] array = new byte[]
		{
			250,
			158,
			179
		};
		for (int i = 0; i < data.Length; i++)
		{
			if (data[i] != array[i % array.Length])
			{
				data[i] ^= array[i % array.Length];
			}
		}
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x000C2438 File Offset: 0x000C0638
	private T Deserialize<T>(string message)
	{
		return JsonConvert.DeserializeObject<T>(message, AEC.deserializersetting);
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x000C2445 File Offset: 0x000C0645
	private string Serialize(object o)
	{
		return JsonConvert.SerializeObject(o, Formatting.None, AEC.serializersetting);
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x000C2454 File Offset: 0x000C0654
	private void WrapAndQueueResponse(byte[] data)
	{
		AEC.EncryptDecrypt(data);
		Com.Type type = (Com.Type)data[0];
		byte b = data[1];
		Com.Type type2 = type;
		string @string = Encoding.UTF8.GetString(data, 2, data.Length - 2);
		if (AEC.IsLogEnabled)
		{
			Debug.Log(string.Concat(new string[]
			{
				"AEC << ",
				type2.ToString(),
				" ",
				b.ToString(),
				" ",
				@string
			}));
		}
		try
		{
			switch (type2)
			{
			case Com.Type.Move:
				this.queueResponse(this.Deserialize<ResponseMovement>(@string));
				break;
			case Com.Type.NpcMove:
				switch (b)
				{
				case 1:
					this.queueResponse(this.Deserialize<ResponseMovePath>(@string));
					break;
				case 2:
					this.queueResponse(this.Deserialize<ResponsePathSpeed>(@string));
					break;
				case 3:
					this.queueResponse(this.Deserialize<ResponsePathStop>(@string));
					break;
				case 4:
					this.queueResponse(this.Deserialize<ResponseStopSync>(@string));
					break;
				}
				break;
			case Com.Type.Login:
			{
				ResponseLogin r = this.Deserialize<ResponseLogin>(@string);
				this.queueResponse(r);
				break;
			}
			case Com.Type.Chat:
			{
				ResponseChat r2 = this.Deserialize<ResponseChat>(@string);
				this.queueResponse(r2);
				break;
			}
			case Com.Type.Channel:
				if (b == 2)
				{
					ResponseChannelAdd r3 = this.Deserialize<ResponseChannelAdd>(@string);
					this.queueResponse(r3);
				}
				else if (b == 3)
				{
					ResponseChannelRemove r4 = this.Deserialize<ResponseChannelRemove>(@string);
					this.queueResponse(r4);
				}
				break;
			case Com.Type.Area:
				if (b == 1)
				{
					ResponseAreaJoin r5 = this.Deserialize<ResponseAreaJoin>(@string);
					this.queueResponse(r5);
				}
				else if (b == 2)
				{
					ResponseAreaRemove r6 = this.Deserialize<ResponseAreaRemove>(@string);
					this.queueResponse(r6);
				}
				else if (b == 3)
				{
					ResponseAreaList r7 = this.Deserialize<ResponseAreaList>(@string);
					this.queueResponse(r7);
				}
				else if (b == 4)
				{
					ResponseWarSync r8 = this.Deserialize<ResponseWarSync>(@string);
					this.queueResponse(r8);
				}
				else if (b == 5)
				{
					ResponseAreaMatchState r9 = this.Deserialize<ResponseAreaMatchState>(@string);
					this.queueResponse(r9);
				}
				else if (b == 7)
				{
					ResponseDynamicScale r10 = this.Deserialize<ResponseDynamicScale>(@string);
					this.queueResponse(r10);
				}
				else if (b == 8)
				{
					ResponseSpeedrun r11 = this.Deserialize<ResponseSpeedrun>(@string);
					this.queueResponse(r11);
				}
				else if (b == 9)
				{
					ResponseSpeedrun r12 = this.Deserialize<ResponseSpeedrun>(@string);
					this.queueResponse(r12);
				}
				break;
			case Com.Type.Cell:
				if (b == 1)
				{
					ResponseCellJoin r13 = this.Deserialize<ResponseCellJoin>(@string);
					this.queueResponse(r13);
				}
				else if (b == 2)
				{
					this.queueResponse(this.Deserialize<ResponseCellAdd>(@string));
				}
				else if (b == 3)
				{
					this.queueResponse(this.Deserialize<ResponseCellRemove>(@string));
				}
				else if (b == 4)
				{
					this.queueResponse(this.Deserialize<ResponseCellTeleport>(@string));
				}
				else if (b == 5)
				{
					this.queueResponse(this.Deserialize<ResponseScoreSync>(@string));
				}
				else if (b == 6)
				{
					this.queueResponse(this.Deserialize<ResponseSoundTrackUpdate>(@string));
				}
				else if (b == 7)
				{
					this.queueResponse(this.Deserialize<ResponseCellTimerPause>(@string));
				}
				else if (b == 8)
				{
					this.queueResponse(this.Deserialize<ResponseCellTimerStart>(@string));
				}
				else if (b == 9)
				{
					this.queueResponse(this.Deserialize<ResponseCellTimerStop>(@string));
				}
				else if (b == 10)
				{
					this.queueResponse(this.Deserialize<ResponseCellTimerUnpause>(@string));
				}
				break;
			case Com.Type.Command:
				if (b == 2)
				{
					this.queueResponse(this.Deserialize<ResponseCommandDialog>(@string));
				}
				else if (b == 4)
				{
					this.queueResponse(this.Deserialize<ResponseCommandHelp>(@string));
				}
				else if (b == 5)
				{
					this.queueResponse(this.Deserialize<ResponseGetChatCommands>(@string));
				}
				break;
			case Com.Type.Item:
				switch (b)
				{
				case 1:
				{
					ResponseItemEquip r14 = this.Deserialize<ResponseItemEquip>(@string);
					this.queueResponse(r14);
					break;
				}
				case 2:
				{
					ResponseItemUnequip r15 = this.Deserialize<ResponseItemUnequip>(@string);
					this.queueResponse(r15);
					break;
				}
				case 3:
				{
					ResponseItemUpdate r16 = this.Deserialize<ResponseItemUpdate>(@string);
					this.queueResponse(r16);
					break;
				}
				case 4:
				{
					ResponseItemRemove r17 = this.Deserialize<ResponseItemRemove>(@string);
					this.queueResponse(r17);
					break;
				}
				case 5:
				{
					ResponseItemAdd r18 = this.Deserialize<ResponseItemAdd>(@string);
					this.queueResponse(r18);
					break;
				}
				case 7:
				{
					ResponseItemLoad r19 = this.Deserialize<ResponseItemLoad>(@string);
					this.queueResponse(r19);
					break;
				}
				case 9:
				{
					ResponseOpenLootBox r20 = this.Deserialize<ResponseOpenLootBox>(@string);
					this.queueResponse(r20);
					break;
				}
				case 10:
				{
					ResponseItemDailyReward r21 = this.Deserialize<ResponseItemDailyReward>(@string);
					this.queueResponse(r21);
					break;
				}
				case 15:
				{
					ResponseItemLog r22 = this.Deserialize<ResponseItemLog>(@string);
					this.queueResponse(r22);
					break;
				}
				case 16:
				{
					ResponseInfusion r23 = this.Deserialize<ResponseInfusion>(@string);
					this.queueResponse(r23);
					break;
				}
				case 17:
				{
					ResponseExtract r24 = this.Deserialize<ResponseExtract>(@string);
					this.queueResponse(r24);
					break;
				}
				case 18:
				{
					ResponseItemInvReload r25 = this.Deserialize<ResponseItemInvReload>(@string);
					this.queueResponse(r25);
					break;
				}
				case 20:
				{
					ResponseItemModifierReroll r26 = this.Deserialize<ResponseItemModifierReroll>(@string);
					this.queueResponse(r26);
					break;
				}
				case 22:
				{
					ResponseItemModifierRerollConfirm r27 = this.Deserialize<ResponseItemModifierRerollConfirm>(@string);
					this.queueResponse(r27);
					break;
				}
				}
				break;
			case Com.Type.Trade:
				if (b == 3)
				{
					ResponseShopLoad r28 = this.Deserialize<ResponseShopLoad>(@string);
					this.queueResponse(r28);
				}
				else if (b == 1)
				{
					ResponseTradeBuy r29 = this.Deserialize<ResponseTradeBuy>(@string);
					this.queueResponse(r29);
				}
				else if (b == 2)
				{
					ResponseTradeSell r30 = this.Deserialize<ResponseTradeSell>(@string);
					this.queueResponse(r30);
				}
				break;
			case Com.Type.Combat:
				switch (b)
				{
				case 4:
				{
					ResponseCombatSpell r31 = this.Deserialize<ResponseCombatSpell>(@string);
					this.queueResponse(r31);
					break;
				}
				case 5:
				{
					ResponseCombatEffectPulse r32 = this.Deserialize<ResponseCombatEffectPulse>(@string);
					this.queueResponse(r32);
					break;
				}
				case 8:
				{
					ResponseMachineSpell r33 = this.Deserialize<ResponseMachineSpell>(@string);
					this.queueResponse(r33);
					break;
				}
				case 10:
				{
					ResponseResetCD r34 = this.Deserialize<ResponseResetCD>(@string);
					this.queueResponse(r34);
					break;
				}
				case 11:
				{
					ResponseAuraUpdate r35 = this.Deserialize<ResponseAuraUpdate>(@string);
					this.queueResponse(r35);
					break;
				}
				}
				break;
			case Com.Type.SpellTemplates:
			{
				ResponseSpellTemplates r36 = this.Deserialize<ResponseSpellTemplates>(@string);
				this.queueResponse(r36);
				break;
			}
			case Com.Type.Quest:
				if (b == 1)
				{
					ResponseQuestLoad r37 = this.Deserialize<ResponseQuestLoad>(@string);
					this.queueResponse(r37);
				}
				else if (b == 5)
				{
					ResponseQuestProgress r38 = this.Deserialize<ResponseQuestProgress>(@string);
					this.queueResponse(r38);
				}
				else if (b == 4)
				{
					ResponseQuestComplete r39 = this.Deserialize<ResponseQuestComplete>(@string);
					this.queueResponse(r39);
				}
				else if (b == 3)
				{
					ResponseQuestAbandon r40 = this.Deserialize<ResponseQuestAbandon>(@string);
					this.queueResponse(r40);
				}
				else if (b == 2)
				{
					ResponseQuestAccept r41 = this.Deserialize<ResponseQuestAccept>(@string);
					this.queueResponse(r41);
				}
				break;
			case Com.Type.Loot:
				if (b == 1)
				{
					ResponseLootAdd r42 = this.Deserialize<ResponseLootAdd>(@string);
					this.queueResponse(r42);
				}
				else if (b == 2)
				{
					ResponseLootRemoveItem r43 = this.Deserialize<ResponseLootRemoveItem>(@string);
					this.queueResponse(r43);
				}
				break;
			case Com.Type.Entity:
				if (b == 1)
				{
					ResponseEntityAddGoldXP r44 = this.Deserialize<ResponseEntityAddGoldXP>(@string);
					this.queueResponse(r44);
				}
				else if (b == 32)
				{
					ResponseGloryXpUpdate r45 = this.Deserialize<ResponseGloryXpUpdate>(@string);
					this.queueResponse(r45);
				}
				else if (b == 2)
				{
					ResponseEntityLevelUp r46 = this.Deserialize<ResponseEntityLevelUp>(@string);
					this.queueResponse(r46);
				}
				else if (b == 21)
				{
					ResponseEntityRankUp r47 = this.Deserialize<ResponseEntityRankUp>(@string);
					this.queueResponse(r47);
				}
				else if (b == 3)
				{
					ResponseEntityUpdate r48 = this.Deserialize<ResponseEntityUpdate>(@string);
					this.queueResponse(r48);
				}
				else if (b == 4)
				{
					ResponsePlayerRespawn r49 = this.Deserialize<ResponsePlayerRespawn>(@string);
					this.queueResponse(r49);
				}
				else if (b == 34)
				{
					ResponseSpectate r50 = this.Deserialize<ResponseSpectate>(@string);
					this.queueResponse(r50);
				}
				else if (b == 6)
				{
					ResponseEntityClass r51 = this.Deserialize<ResponseEntityClass>(@string);
					this.queueResponse(r51);
				}
				else if (b == 7)
				{
					this.queueResponse(this.Deserialize<ResponseMCUpdate>(@string));
				}
				else if (b == 8)
				{
					this.queueResponse(this.Deserialize<ResponseGoldUpdate>(@string));
				}
				else if (b == 9)
				{
					this.queueResponse(this.Deserialize<ResponseBitFlagUpdate>(@string));
				}
				else if (b == 10)
				{
					this.queueResponse(this.Deserialize<ResponseEntityAssetOverride>(@string));
				}
				else if (b == 11)
				{
					this.queueResponse(this.Deserialize<ResponseEntityCustomize>(@string));
				}
				else if (b == 24)
				{
					this.queueResponse(this.Deserialize<ResponseEntityGender>(@string));
				}
				else if (b == 12)
				{
					this.queueResponse(this.Deserialize<ResponseDataSync>(@string));
				}
				else if (b == 15)
				{
					this.queueResponse(this.Deserialize<ResponseEntityAssetUpdate>(@string));
				}
				else if (b == 16)
				{
					this.queueResponse(this.Deserialize<ResponseEntityPortraitUpdate>(@string));
				}
				else if (b == 17)
				{
					this.queueResponse(this.Deserialize<ResponseEntityTitleUpdate>(@string));
				}
				else if (b == 18)
				{
					this.queueResponse(this.Deserialize<ResponseEntityLoadBadges>(@string));
				}
				else if (b == 19)
				{
					this.queueResponse(this.Deserialize<ResponsePetEquip>(@string));
				}
				else if (b == 25)
				{
					this.queueResponse(this.Deserialize<ResponsePetInteract>(@string));
				}
				else if (b == 20)
				{
					this.queueResponse(this.Deserialize<ResponsePetUnequip>(@string));
				}
				else if (b == 22)
				{
					this.queueResponse(this.Deserialize<ResponseAFK>(@string));
				}
				else if (b == 23)
				{
					this.lastDisconnectMessageTimeStamp = DateTime.UtcNow;
					this.disconnectMessage = this.Deserialize<ResponseServerDisconnect>(@string).message;
				}
				else if (b == 26)
				{
					this.queueResponse(this.Deserialize<ResponseEntityWeaponUpdate>(@string));
				}
				else if (b == 27)
				{
					this.queueResponse(this.Deserialize<ResponseEntityToolUpdate>(@string));
				}
				else if (b == 28)
				{
					this.queueResponse(this.Deserialize<ResponsePlayerTradeSkillAddXP>(@string));
				}
				else if (b == 29)
				{
					this.queueResponse(this.Deserialize<ResponsePlayerTradeSkillLevelUp>(@string));
				}
				else if (b == 30)
				{
					this.queueResponse(this.Deserialize<ResponseEntityCapstoneBarFill>(@string));
				}
				else if (b == 31)
				{
					this.queueResponse(this.Deserialize<ResponsePvpActionEquip>(@string));
				}
				break;
			case Com.Type.NPC:
				if (b == 7)
				{
					ResponseNPCPlayAnimation r52 = this.Deserialize<ResponseNPCPlayAnimation>(@string);
					this.queueResponse(r52);
				}
				else if (b == 8)
				{
					ResponseNPCBaited r53 = this.Deserialize<ResponseNPCBaited>(@string);
					this.queueResponse(r53);
				}
				else if (b == 9)
				{
					ResponseNPCMovementBehavior r54 = this.Deserialize<ResponseNPCMovementBehavior>(@string);
					this.queueResponse(r54);
				}
				else if (b == 1)
				{
					ResponseNPCDespawn r55 = this.Deserialize<ResponseNPCDespawn>(@string);
					this.queueResponse(r55);
				}
				else if (b == 4)
				{
					ResponseNPCDialogueEnd r56 = this.Deserialize<ResponseNPCDialogueEnd>(@string);
					this.queueResponse(r56);
				}
				else if (b == 10)
				{
					ResponseNPCNotify r57 = this.Deserialize<ResponseNPCNotify>(@string);
					this.queueResponse(r57);
				}
				else if (b == 2)
				{
					ResponseNPCSpawn r58 = this.Deserialize<ResponseNPCSpawn>(@string);
					this.queueResponse(r58);
				}
				else if (b == 6)
				{
					ResponseNPCTeamEvent r59 = this.Deserialize<ResponseNPCTeamEvent>(@string);
					this.queueResponse(r59);
				}
				else if (b == 5)
				{
					ResponseNPCTurnTo r60 = this.Deserialize<ResponseNPCTurnTo>(@string);
					this.queueResponse(r60);
				}
				break;
			case Com.Type.Machine:
				switch (b)
				{
				case 2:
					this.queueResponse(this.Deserialize<ResponseMachineUpdate>(@string));
					break;
				case 6:
					this.queueResponse(this.Deserialize<ResponseMachineCast>(@string));
					break;
				case 7:
					this.queueResponse(this.Deserialize<ResponseMachinePlayAnimation>(@string));
					break;
				case 8:
					this.queueResponse(this.Deserialize<ResponseMachineAnimatorLayerWeight>(@string));
					break;
				case 9:
					this.queueResponse(this.Deserialize<ResponseMachineAnimatorParameter>(@string));
					break;
				case 10:
					this.queueResponse(this.Deserialize<ResponseMachineAreaFlag>(@string));
					break;
				case 12:
					this.queueResponse(this.Deserialize<ResponseMachineSetCTState>(@string));
					break;
				case 13:
					this.queueResponse(this.Deserialize<ResponseMachineCollision>(@string));
					break;
				case 14:
					this.queueResponse(this.Deserialize<ResponseMachineHarpoonSync>(@string));
					break;
				case 15:
					this.queueResponse(this.Deserialize<ResponseMachineHarpoonFire>(@string));
					break;
				case 16:
					this.queueResponse(this.Deserialize<ResponseMachineListenerUpdate>(@string));
					break;
				case 17:
					this.queueResponse(this.Deserialize<ResponseMachineResourceChannel>(@string));
					break;
				case 19:
					this.queueResponse(this.Deserialize<ResponseMachineResourceDespawn>(@string));
					break;
				case 21:
					this.queueResponse(this.Deserialize<ResponseMachineResourceInteract>(@string));
					break;
				case 22:
					this.queueResponse(this.Deserialize<ResponseMachineResourceInterrupt>(@string));
					break;
				case 23:
					this.queueResponse(this.Deserialize<ResponseMachineResourceSpawn>(@string));
					break;
				case 25:
					this.queueResponse(this.Deserialize<ResponseMachineResourceUsageUpdate>(@string));
					break;
				case 26:
					this.queueResponse(this.Deserialize<ResponseMachineCountUpdate>(@string));
					break;
				case 27:
					this.queueResponse(this.Deserialize<ResponseMachineCinematic>(@string));
					break;
				case 28:
					this.queueResponse(this.Deserialize<ResponseMachineDialogue>(@string));
					break;
				}
				break;
			case Com.Type.PvP:
				if (b == 1)
				{
					ResponsePvPToggle r61 = this.Deserialize<ResponsePvPToggle>(@string);
					this.queueResponse(r61);
				}
				else if (b == 2)
				{
					ResponsePvPDuelChallenge r62 = this.Deserialize<ResponsePvPDuelChallenge>(@string);
					this.queueResponse(r62);
				}
				else if (b == 4)
				{
					ResponsePvPDuelCountdown r63 = this.Deserialize<ResponsePvPDuelCountdown>(@string);
					this.queueResponse(r63);
				}
				else if (b == 5)
				{
					ResponsePvPDuelStart r64 = this.Deserialize<ResponsePvPDuelStart>(@string);
					this.queueResponse(r64);
				}
				else if (b == 6)
				{
					ResponsePvPDuelComplete r65 = this.Deserialize<ResponsePvPDuelComplete>(@string);
					this.queueResponse(r65);
				}
				else if (b == 8)
				{
					ResponsePvPScoreUpdate r66 = this.Deserialize<ResponsePvPScoreUpdate>(@string);
					this.queueResponse(r66);
				}
				else if (b == 9)
				{
					ResponseUpdateCapturePointStatus r67 = this.Deserialize<ResponseUpdateCapturePointStatus>(@string);
					this.queueResponse(r67);
				}
				else if (b == 10)
				{
					ResponsePvPCaptureBarUpdate r68 = this.Deserialize<ResponsePvPCaptureBarUpdate>(@string);
					this.queueResponse(r68);
				}
				else if (b == 15)
				{
					ResponsePvPTimerStart r69 = this.Deserialize<ResponsePvPTimerStart>(@string);
					this.queueResponse(r69);
				}
				else if (b == 12)
				{
					ResponsePvpMatchStart r70 = this.Deserialize<ResponsePvpMatchStart>(@string);
					this.queueResponse(r70);
				}
				else if (b == 13)
				{
					ResponsePvpMatchEnd r71 = this.Deserialize<ResponsePvpMatchEnd>(@string);
					this.queueResponse(r71);
				}
				else if (b == 11)
				{
					ResponsePvpMatchSoundTrackCountdown r72 = this.Deserialize<ResponsePvpMatchSoundTrackCountdown>(@string);
					this.queueResponse(r72);
				}
				else if (b == 16)
				{
					this.queueResponse(this.Deserialize<ResponsePvpFlagPlayers>(@string));
				}
				break;
			case Com.Type.Emote:
			{
				ResponseEmote r73 = this.Deserialize<ResponseEmote>(@string);
				this.queueResponse(r73);
				break;
			}
			case Com.Type._DEBUG:
			{
				ResponseDebug r74 = this.Deserialize<ResponseDebug>(@string);
				this.queueResponse(r74);
				break;
			}
			case Com.Type.Message:
			{
				ResponseMessageBox r75 = this.Deserialize<ResponseMessageBox>(@string);
				this.queueResponse(r75);
				break;
			}
			case Com.Type.CombatClasses:
				if (b == 1)
				{
					ResponseClassAdd r76 = this.Deserialize<ResponseClassAdd>(@string);
					this.queueResponse(r76);
				}
				else if (b == 2)
				{
					ResponseClassEquip r77 = this.Deserialize<ResponseClassEquip>(@string);
					this.queueResponse(r77);
				}
				else if (b == 4)
				{
					this.queueResponse(this.Deserialize<ResponseSpellCooldowns>(@string));
				}
				break;
			case Com.Type.Misc:
				if (b == 1)
				{
					this.queueResponse(this.Deserialize<ResponseNotify>(@string));
				}
				else if (b == 4)
				{
					this.queueResponse(this.Deserialize<ResponseEventDetails>(@string));
				}
				break;
			case Com.Type.Merge:
				if (b == 2)
				{
					ResponseMergeShopLoad r78 = this.Deserialize<ResponseMergeShopLoad>(@string);
					this.queueResponse(r78);
				}
				if (b == 6)
				{
					ResponseMergeAdd r79 = this.Deserialize<ResponseMergeAdd>(@string);
					this.queueResponse(r79);
				}
				if (b == 7)
				{
					ResponseMergeRemove r80 = this.Deserialize<ResponseMergeRemove>(@string);
					this.queueResponse(r80);
				}
				break;
			case Com.Type.Friend:
				if (b == 6)
				{
					ResponseGoto r81 = this.Deserialize<ResponseGoto>(@string);
					this.queueResponse(r81);
				}
				else if (b == 4)
				{
					ResponseFriendList r82 = this.Deserialize<ResponseFriendList>(@string);
					this.queueResponse(r82);
				}
				else if (b == 1)
				{
					ResponseFriend r83 = this.Deserialize<ResponseFriend>(@string);
					this.queueResponse(r83);
				}
				else if (b == 2)
				{
					ResponseFriendAdd r84 = this.Deserialize<ResponseFriendAdd>(@string);
					this.queueResponse(r84);
				}
				else if (b == 5)
				{
					ResponseSummon r85 = this.Deserialize<ResponseSummon>(@string);
					this.queueResponse(r85);
				}
				else if (b == 7)
				{
					ResponseFriendAdded r86 = this.Deserialize<ResponseFriendAdded>(@string);
					this.queueResponse(r86);
				}
				break;
			case Com.Type.Disconnect:
				this.Disconnect();
				break;
			case Com.Type.Party:
				if (b == 1)
				{
					ResponsePartyInvite r87 = this.Deserialize<ResponsePartyInvite>(@string);
					this.queueResponse(r87);
				}
				else if (b == 5)
				{
					ResponsePartyList r88 = this.Deserialize<ResponsePartyList>(@string);
					this.queueResponse(r88);
				}
				else if (b == 3)
				{
					ResponsePartyRemove r89 = this.Deserialize<ResponsePartyRemove>(@string);
					this.queueResponse(r89);
				}
				else if (b == 11)
				{
					ResponsePartyPrivacy r90 = this.Deserialize<ResponsePartyPrivacy>(@string);
					this.queueResponse(r90);
				}
				else if (b == 8)
				{
					this.queueResponse(this.Deserialize<ResponseVoteKickStart>(@string));
				}
				else if (b == 10)
				{
					this.queueResponse(this.Deserialize<ResponseVoteKickEnd>(@string));
				}
				else if (b == 12)
				{
					this.queueResponse(this.Deserialize<ResponsePartyDisconnect>(@string));
				}
				else if (b == 13)
				{
					this.queueResponse(this.Deserialize<ResponsePartyReconnect>(@string));
				}
				break;
			case Com.Type.Bank:
				if (b == 1)
				{
					ResponseBankItems r91 = this.Deserialize<ResponseBankItems>(@string);
					this.queueResponse(r91);
				}
				else if (b == 2)
				{
					ResponseItemTransfer r92 = this.Deserialize<ResponseItemTransfer>(@string);
					this.queueResponse(r92);
				}
				else if (b == 3)
				{
					ResponseBankPurchase r93 = this.Deserialize<ResponseBankPurchase>(@string);
					this.queueResponse(r93);
				}
				else if (b == 4)
				{
					ResponseAllBankItems r94 = this.Deserialize<ResponseAllBankItems>(@string);
					this.queueResponse(r94);
				}
				break;
			case Com.Type.Admin:
				switch (b)
				{
				case 1:
					this.queueResponse(this.Deserialize<ResponseAdminQSSet>(@string));
					goto IL_1BD2;
				case 2:
					this.queueResponse(this.Deserialize<Response>(@string));
					goto IL_1BD2;
				case 3:
					this.queueResponse(this.Deserialize<Response>(@string));
					goto IL_1BD2;
				case 4:
					this.queueResponse(this.Deserialize<Response>(@string));
					goto IL_1BD2;
				case 5:
					this.queueResponse(this.Deserialize<Response>(@string));
					goto IL_1BD2;
				case 6:
					this.queueResponse(this.Deserialize<ResponseMongoReload>(@string));
					goto IL_1BD2;
				case 8:
					this.queueResponse(this.Deserialize<Response>(@string));
					goto IL_1BD2;
				}
				this.queueResponse(this.Deserialize<Response>(@string));
				break;
			case Com.Type.AdWatch:
				this.queueResponse(this.Deserialize<ResponseAdWatch>(@string));
				break;
			case Com.Type.Player:
				switch (b)
				{
				case 1:
					this.queueResponse(this.Deserialize<ResponseProductOfferSet>(@string));
					break;
				case 2:
					this.queueResponse(this.Deserialize<ResponseTimedChoice>(@string));
					break;
				case 3:
					this.queueResponse(this.Deserialize<ResponseTimedChoiceCancel>(@string));
					break;
				case 6:
					this.queueResponse(this.Deserialize<ResponseQueueStatus>(@string));
					break;
				case 7:
					this.queueResponse(this.Deserialize<ResponsePlayerPvPStats>(@string));
					break;
				case 8:
					this.queueResponse(this.Deserialize<ResponseUpdatePvPRecords>(@string));
					break;
				case 9:
					this.queueResponse(this.Deserialize<ResponseActionSlotUpdate>(@string));
					break;
				}
				break;
			case Com.Type.SystemPerformance:
				if (b == 1)
				{
					this.queueResponse(this.Deserialize<ResponsePing>(@string));
				}
				break;
			case Com.Type.Resource:
				this.HandleResourceMessage(@string, (Com.CmdResource)b);
				break;
			case Com.Type.Guild:
				if (b == 2)
				{
					this.queueResponse(this.Deserialize<ResponseGuildInfo>(@string));
				}
				else if (b == 15)
				{
					this.queueResponse(this.Deserialize<ResponseGuildGoldXpInfo>(@string));
				}
				else if (b == 16)
				{
					this.queueResponse(this.Deserialize<ResponseGuildLeaderboardEntries>(@string));
				}
				else if (b == 4)
				{
					this.queueResponse(this.Deserialize<ResponseGuildInvite>(@string));
				}
				else if (b == 5)
				{
					this.queueResponse(this.Deserialize<ResponseEntityGuildUpdate>(@string));
				}
				else if (b == 6)
				{
					this.queueResponse(this.Deserialize<ResponseGuildChangeRole>(@string));
				}
				else if (b == 3)
				{
					this.queueResponse(this.Deserialize<ResponseLeaveGuild>(@string));
				}
				else if (b == 7)
				{
					this.queueResponse(this.Deserialize<ResponseGuildMemberStatus>(@string));
				}
				else if (b == 8)
				{
					this.queueResponse(this.Deserialize<ResponseUpdateGuildName>(@string));
				}
				else if (b == 14)
				{
					this.queueResponse(this.Deserialize<ResponseUpdateGuildTax>(@string));
				}
				else if (b == 9)
				{
					this.queueResponse(this.Deserialize<ResponseUpdateGuildTag>(@string));
				}
				else if (b == 10)
				{
					this.queueResponse(this.Deserialize<ResponseMOTDUpdate>(@string));
				}
				break;
			case Com.Type.DailyTask:
				if (b == 1)
				{
					this.queueResponse(this.Deserialize<ResponseDailyTaskInfo>(@string));
				}
				break;
			case Com.Type.ServerDailyTask:
				if (b == 1)
				{
					this.queueResponse(this.Deserialize<ResponseServerDailyTaskInitialize>(@string));
				}
				break;
			case Com.Type.Leaderboard:
				if (b == 1)
				{
					this.queueResponse(this.Deserialize<ResponseLeaderboard>(@string));
				}
				if (b == 2)
				{
					this.queueResponse(this.Deserialize<ResponsePlayerLeaderboardScore>(@string));
				}
				break;
			case Com.Type.DailyQuestReset:
				this.queueResponse(this.Deserialize<ResponseServerDailyQuest>(@string));
				break;
			case Com.Type.ServerTools:
				if (b == 11)
				{
					ResponseUpdatePosSpawn r95 = this.Deserialize<ResponseUpdatePosSpawn>(@string);
					this.queueResponse(r95);
				}
				else if (b == 12)
				{
					ResponseHijackSpawn r96 = this.Deserialize<ResponseHijackSpawn>(@string);
					this.queueResponse(r96);
				}
				else if (b == 62)
				{
					ResponseDuplicateSpawn r97 = this.Deserialize<ResponseDuplicateSpawn>(@string);
					this.queueResponse(r97);
				}
				else if (b == 13)
				{
					ResponseAddSpawn r98 = this.Deserialize<ResponseAddSpawn>(@string);
					this.queueResponse(r98);
				}
				else if (b == 14)
				{
					ResponseDeleteSpawn r99 = this.Deserialize<ResponseDeleteSpawn>(@string);
					this.queueResponse(r99);
				}
				else if (b == 15)
				{
					ResponseAddNPC r100 = this.Deserialize<ResponseAddNPC>(@string);
					this.queueResponse(r100);
				}
				else if (b == 16)
				{
					ResponseDeleteNPC r101 = this.Deserialize<ResponseDeleteNPC>(@string);
					this.queueResponse(r101);
				}
				else if (b == 17)
				{
					ResponseEditNPC r102 = this.Deserialize<ResponseEditNPC>(@string);
					this.queueResponse(r102);
				}
				else if (b == 18)
				{
					ResponseUpdatePathNPC r103 = this.Deserialize<ResponseUpdatePathNPC>(@string);
					this.queueResponse(r103);
				}
				else if (b == 19)
				{
					ResponseDeletePathNPC r104 = this.Deserialize<ResponseDeletePathNPC>(@string);
					this.queueResponse(r104);
				}
				else if (b == 21)
				{
					ResponseOpenInAdmin r105 = this.Deserialize<ResponseOpenInAdmin>(@string);
					this.queueResponse(r105);
				}
				else if (b == 24)
				{
					ResponseUpdateRequirements r106 = this.Deserialize<ResponseUpdateRequirements>(@string);
					this.queueResponse(r106);
				}
				else if (b == 38)
				{
					ResponseUpdateNPCEvents r107 = this.Deserialize<ResponseUpdateNPCEvents>(@string);
					this.queueResponse(r107);
				}
				else if (b == 26)
				{
					ResponseAddMapEntity r108 = this.Deserialize<ResponseAddMapEntity>(@string);
					this.queueResponse(r108);
				}
				else if (b == 30)
				{
					ResponseUpdateMapEntity r109 = this.Deserialize<ResponseUpdateMapEntity>(@string);
					this.queueResponse(r109);
				}
				else if (b == 28)
				{
					ResponseDeleteMapEntity r110 = this.Deserialize<ResponseDeleteMapEntity>(@string);
					this.queueResponse(r110);
				}
				else if (b == 64)
				{
					ResponseAggroDebug r111 = this.Deserialize<ResponseAggroDebug>(@string);
					this.queueResponse(r111);
				}
				else if (b == 66)
				{
					ResponseSaveItemColors r112 = this.Deserialize<ResponseSaveItemColors>(@string);
					this.queueResponse(r112);
				}
				else if (b == 68)
				{
					this.queueResponse(this.Deserialize<ResponseGetItemVisuals>(@string));
				}
				else if (b == 70)
				{
					this.queueResponse(this.Deserialize<ResponseGetNpcTemplates>(@string));
				}
				else if (b == 72)
				{
					this.queueResponse(this.Deserialize<ResponseGetNpcTemplateVisual>(@string));
				}
				else if (b == 74)
				{
					this.queueResponse(this.Deserialize<ResponseSaveNpcAppearance>(@string));
				}
				else if (b == 76)
				{
					this.queueResponse(this.Deserialize<ResponseGetBundles>(@string));
				}
				else if (b == 78)
				{
					this.queueResponse(this.Deserialize<ResponseSaveDialogue>(@string));
				}
				else if (b == 42)
				{
					ResponseGetSpell r113 = this.Deserialize<ResponseGetSpell>(@string);
					this.queueResponse(r113);
				}
				else if (b == 44)
				{
					ResponseSaveSpell r114 = this.Deserialize<ResponseSaveSpell>(@string);
					this.queueResponse(r114);
				}
				else if (b == 46)
				{
					ResponseDeleteSpell r115 = this.Deserialize<ResponseDeleteSpell>(@string);
					this.queueResponse(r115);
				}
				else if (b == 48)
				{
					ResponseGetMachineSpell r116 = this.Deserialize<ResponseGetMachineSpell>(@string);
					this.queueResponse(r116);
				}
				else if (b == 50)
				{
					ResponseSaveMachineSpell r117 = this.Deserialize<ResponseSaveMachineSpell>(@string);
					this.queueResponse(r117);
				}
				else if (b == 52)
				{
					ResponseDeleteMachineSpell r118 = this.Deserialize<ResponseDeleteMachineSpell>(@string);
					this.queueResponse(r118);
				}
				else if (b == 54)
				{
					ResponseCastMachineSpell r119 = this.Deserialize<ResponseCastMachineSpell>(@string);
					this.queueResponse(r119);
				}
				else if (b == 56)
				{
					ResponseGetEffect r120 = this.Deserialize<ResponseGetEffect>(@string);
					this.queueResponse(r120);
				}
				else if (b == 58)
				{
					ResponseSaveEffect r121 = this.Deserialize<ResponseSaveEffect>(@string);
					this.queueResponse(r121);
				}
				else if (b == 60)
				{
					ResponseDeleteEffect r122 = this.Deserialize<ResponseDeleteEffect>(@string);
					this.queueResponse(r122);
				}
				else if (b == 80)
				{
					this.queueResponse(this.Deserialize<ResponseValidateDoc>(@string));
				}
				else if (b == 90)
				{
					this.queueResponse(this.Deserialize<ResponseLogEngineRequest>(@string));
				}
				else if (b == 92)
				{
					this.queueResponse(this.Deserialize<ResponseGetEngineRequests>(@string));
				}
				else if (b == 94)
				{
					this.queueResponse(this.Deserialize<ResponseGetContent>(@string));
				}
				else if (b == 96)
				{
					this.queueResponse(this.Deserialize<ResponseSearchContent>(@string));
				}
				else if (b == 98)
				{
					this.queueResponse(this.Deserialize<ResponseSaveContent>(@string));
				}
				else if (b == 100)
				{
					this.queueResponse(this.Deserialize<ResponseDeleteContent>(@string));
				}
				else if (b == 102)
				{
					this.queueResponse(this.Deserialize<ResponseFindContentRefs>(@string));
				}
				else if (b == 104)
				{
					this.queueResponse(this.Deserialize<ResponseReloadContent>(@string));
				}
				else if (b == 105)
				{
					this.queueResponse(this.Deserialize<ResponseMapEntityBatch>(@string));
				}
				else if (b == 34)
				{
					ResponseMapAssets r123 = this.Deserialize<ResponseMapAssets>(@string);
					this.queueResponse(r123);
				}
				else if (b == 40)
				{
					ResponseAllMapAssets r124 = this.Deserialize<ResponseAllMapAssets>(@string);
					this.queueResponse(r124);
				}
				else if (b == 36)
				{
					ResponseFavoriteMapAssets r125 = this.Deserialize<ResponseFavoriteMapAssets>(@string);
					this.queueResponse(r125);
				}
				break;
			case Com.Type.Audio:
				this.queueResponse(this.Deserialize<ResponsePlayAudioClip>(@string));
				break;
			case Com.Type.Sheathing:
				this.queueResponse(this.Deserialize<ResponseSheathing>(@string));
				break;
			case Com.Type.Housing:
				switch (b)
				{
				case 1:
					this.queueResponse(this.Deserialize<ResponseHouseItemAdd>(@string));
					break;
				case 2:
					this.queueResponse(this.Deserialize<ResponseHouseItemMove>(@string));
					break;
				case 3:
					this.queueResponse(this.Deserialize<ResponseHouseItemRemove>(@string));
					break;
				case 4:
					this.queueResponse(this.Deserialize<ResponseHouseItemClearAll>(@string));
					break;
				case 7:
				case 25:
				case 26:
					this.queueResponse(this.Deserialize<ResponseHouseCommand>(@string));
					break;
				case 8:
					this.queueResponse(this.Deserialize<ResponseHouseData>(@string));
					break;
				case 9:
					this.queueResponse(this.Deserialize<ResponseHouseAdd>(@string));
					break;
				case 10:
					this.queueResponse(this.Deserialize<ResponseHouseUpdate>(@string));
					break;
				case 14:
					this.queueResponse(this.Deserialize<ResponseHouseItemList>(@string));
					break;
				case 17:
					this.queueResponse(this.Deserialize<ResponseHouseItems>(@string));
					break;
				case 18:
					this.queueResponse(this.Deserialize<ResponseHouseBuild>(@string));
					break;
				case 19:
					this.queueResponse(this.Deserialize<ResponseHouseRoleUpdate>(@string));
					break;
				case 20:
					this.queueResponse(this.Deserialize<ResponseHouseInventoryItemAdd>(@string));
					break;
				case 21:
					this.queueResponse(this.Deserialize<ResponseHouseInventoryItemUpdate>(@string));
					break;
				case 22:
					this.queueResponse(this.Deserialize<ResponseHouseInventoryItemRemove>(@string));
					break;
				}
				break;
			case Com.Type.Mail:
				if (b == 1)
				{
					this.queueResponse(this.Deserialize<ResponseMail>(@string));
				}
				else if (b == 8)
				{
					this.queueResponse(this.Deserialize<ResponseMailSettingUpdate>(@string));
				}
				else if (b == 2)
				{
					this.queueResponse(this.Deserialize<ResponseMailSend>(@string));
				}
				break;
			case Com.Type.BagSpace:
				if (b == 3)
				{
					this.queueResponse(this.Deserialize<ResponseBagSpaceUpdate>(@string));
				}
				break;
			case Com.Type.PhaseChange:
			{
				ResponseEntityPhaseChange r126 = this.Deserialize<ResponseEntityPhaseChange>(@string);
				this.queueResponse(r126);
				break;
			}
			case Com.Type.LiveEvent:
				switch (b)
				{
				case 2:
					this.queueResponse(this.Deserialize<ResponseLiveEventEditor>(@string));
					break;
				case 3:
					this.queueResponse(this.Deserialize<ResponseLiveEventEditorAddUpdate>(@string));
					break;
				case 4:
					this.queueResponse(this.Deserialize<ResponseLiveEventPlay>(@string));
					break;
				case 6:
					this.queueResponse(this.Deserialize<ResponseLiveEventStop>(@string));
					break;
				case 7:
					this.queueResponse(this.Deserialize<ResponseLiveEventData>(@string));
					break;
				}
				break;
			}
			IL_1BD2:;
		}
		catch (Exception ex)
		{
			ErrorReporting.Instance.ReportError("Response Error", "The client has failed to process a message received from the server.", ex.Message, null, "Message: " + @string, ex, true, null, MessageBoxWithDetails.Type.Status);
		}
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x000C4084 File Offset: 0x000C2284
	private void HandleResourceMessage(string message, Com.CmdResource cmd)
	{
		switch (cmd)
		{
		case Com.CmdResource.BobberDespawn:
			this.queueResponse(this.Deserialize<ResponseFishingBobberDespawn>(message));
			return;
		case Com.CmdResource.BobberSpawn:
			this.queueResponse(this.Deserialize<ResponseFishingBobberSpawn>(message));
			return;
		case Com.CmdResource.FishCatch:
			this.queueResponse(this.Deserialize<ResponseFishingFishCatch>(message));
			return;
		case Com.CmdResource.FishHook:
			this.queueResponse(this.Deserialize<ResponseFishingFishHook>(message));
			return;
		case Com.CmdResource.FishRelease:
			this.queueResponse(this.Deserialize<ResponseFishingFishRelease>(message));
			return;
		default:
			return;
		}
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x000C40F3 File Offset: 0x000C22F3
	public bool HasSocket()
	{
		return this.socket != null && this.socket.Connected;
	}

	// Token: 0x040018B4 RID: 6324
	protected List<Response> inputQ = new List<Response>();

	// Token: 0x040018B5 RID: 6325
	protected readonly object lockInputQ = new object();

	// Token: 0x040018B6 RID: 6326
	private List<AEC.AECEvent> eventQ = new List<AEC.AECEvent>();

	// Token: 0x040018B7 RID: 6327
	protected readonly object lockEventtQ = new object();

	// Token: 0x040018B8 RID: 6328
	private readonly OutboundRequestThrottle<Request> sendThrottle = new OutboundRequestThrottle<Request>(1.1f);

	// Token: 0x040018B9 RID: 6329
	private readonly List<Request> dueRequests = new List<Request>();

	// Token: 0x040018BA RID: 6330
	private static JsonSerializerSettings serializersetting = new JsonSerializerSettings
	{
		DefaultValueHandling = DefaultValueHandling.Ignore,
		NullValueHandling = NullValueHandling.Ignore
	};

	// Token: 0x040018BB RID: 6331
	private static JsonSerializerSettings deserializersetting = new JsonSerializerSettings
	{
		TypeNameHandling = TypeNameHandling.Auto,
		Binder = new TypeNameSerializationBinder()
	};

	// Token: 0x040018BC RID: 6332
	public static bool IsLogEnabled;

	// Token: 0x040018BD RID: 6333
	private static AEC instance;

	// Token: 0x040018BE RID: 6334
	private int id;

	// Token: 0x040018BF RID: 6335
	private string ip;

	// Token: 0x040018C0 RID: 6336
	private DateTime lastDisconnectMessageTimeStamp;

	// Token: 0x040018C1 RID: 6337
	private string disconnectMessage;

	// Token: 0x040018C2 RID: 6338
	private const float WebSocketConnectTimeoutSec = 5f;

	// Token: 0x040018C3 RID: 6339
	private WebSocket webSocket;

	// Token: 0x040018C4 RID: 6340
	private Socket socket;

	// Token: 0x040018C5 RID: 6341
	private int readBufferSize = 1024;

	// Token: 0x040018C6 RID: 6342
	private byte[] readBuffer;

	// Token: 0x040018C7 RID: 6343
	private int maxMessageLength = 2048;

	// Token: 0x040018C8 RID: 6344
	private MemoryStream messageStream;

	// Token: 0x040018C9 RID: 6345
	private List<byte[]> dataResponses;

	// Token: 0x040018CA RID: 6346
	private static ManualResetEvent connectDone = new ManualResetEvent(false);

	// Token: 0x02000B4B RID: 2891
	private class AECEvent
	{
		// Token: 0x060045AB RID: 17835 RVA: 0x001B815D File Offset: 0x001B635D
		public AECEvent(Action<string> callback, string message)
		{
			this.callback = callback;
			this.Message = message;
		}

		// Token: 0x060045AC RID: 17836 RVA: 0x001B8173 File Offset: 0x001B6373
		public void Fire()
		{
			this.callback(this.Message);
		}

		// Token: 0x04004537 RID: 17719
		private Action<string> callback;

		// Token: 0x04004538 RID: 17720
		public string Message;
	}
}
