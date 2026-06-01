using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using TMG.Data;
using UnityEngine;

// Token: 0x0200001D RID: 29
public static class AsyncFileAPI
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x0600011D RID: 285 RVA: 0x000069B4 File Offset: 0x00004BB4
	// (remove) Token: 0x0600011E RID: 286 RVA: 0x000069E8 File Offset: 0x00004BE8
	public static event Action OnFileWriteErrorEvent;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x0600011F RID: 287 RVA: 0x00006A1C File Offset: 0x00004C1C
	// (remove) Token: 0x06000120 RID: 288 RVA: 0x00006A50 File Offset: 0x00004C50
	public static event Action OnFileWrittenEvent;

	// Token: 0x06000121 RID: 289 RVA: 0x00006A84 File Offset: 0x00004C84
	public static void SaveData(GameData gameData, string fileName)
	{
		if (AsyncFileAPI._started)
		{
			Debug.LogError("SaveData call already in progress on file '" + AsyncFileAPI._fileName + "'...");
			return;
		}
		AsyncFileAPI._fileName = fileName;
		AsyncFileAPI._data = gameData;
		AsyncFileAPI._thread = new Thread(new ThreadStart(AsyncFileAPI.ThreadedSave));
		AsyncFileAPI._thread.Start();
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00006AE0 File Offset: 0x00004CE0
	private static void ThreadedSave()
	{
		AsyncFileAPI._started = true;
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		byte[] array;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			binaryFormatter.Serialize(memoryStream, AsyncFileAPI._data);
			array = memoryStream.ToArray();
		}
		AsyncFileAPI.manualEvent = new ManualResetEvent(false);
		FileStream fileStream = new FileStream(AsyncFileAPI._fileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None, 4096, true);
		fileStream.BeginWrite(array, 0, array.Length, new AsyncCallback(AsyncFileAPI.EndWriteCallback), new AsyncFileAPI.State(fileStream, array, AsyncFileAPI.manualEvent));
		AsyncFileAPI.manualEvent.WaitOne();
		if (AsyncFileAPI.OnFileWrittenEvent != null)
		{
			AsyncFileAPI.OnFileWrittenEvent();
		}
		AsyncFileAPI._started = false;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00006B94 File Offset: 0x00004D94
	private static void EndWriteCallback(IAsyncResult asyncResult)
	{
		AsyncFileAPI.State state = (AsyncFileAPI.State)asyncResult.AsyncState;
		FileStream fstream = state.FStream;
		fstream.EndWrite(asyncResult);
		fstream.Position = 0L;
		asyncResult = fstream.BeginRead(state.ReadArray, 0, state.ReadArray.Length, new AsyncCallback(AsyncFileAPI.EndReadCallback), state);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00006BE8 File Offset: 0x00004DE8
	private static void EndReadCallback(IAsyncResult asyncResult)
	{
		AsyncFileAPI.State state = (AsyncFileAPI.State)asyncResult.AsyncState;
		int num = state.FStream.EndRead(asyncResult);
		int i = 0;
		while (i < num)
		{
			if (state.ReadArray[i] != state.WriteArray[i++])
			{
				Console.WriteLine("Error writing data.");
				Debug.LogError("Error writing data.");
				state.FStream.Close();
				return;
			}
		}
		state.FStream.Close();
		state.ManualEvent.Set();
	}

	// Token: 0x040000D3 RID: 211
	public static Thread _thread;

	// Token: 0x040000D4 RID: 212
	private static bool _started;

	// Token: 0x040000D5 RID: 213
	private static string _fileName;

	// Token: 0x040000D6 RID: 214
	private static GameData _data;

	// Token: 0x040000D7 RID: 215
	private static ManualResetEvent manualEvent;

	// Token: 0x020004E5 RID: 1253
	private class State
	{
		// Token: 0x06002923 RID: 10531 RVA: 0x00101D3E File Offset: 0x000FFF3E
		public State(FileStream fStream, byte[] writeArray, ManualResetEvent manualEvent)
		{
			this.fStream = fStream;
			this.writeArray = writeArray;
			this.manualEvent = manualEvent;
			this.readArray = new byte[writeArray.Length];
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x00101D69 File Offset: 0x000FFF69
		public FileStream FStream
		{
			get
			{
				return this.fStream;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06002925 RID: 10533 RVA: 0x00101D71 File Offset: 0x000FFF71
		public byte[] WriteArray
		{
			get
			{
				return this.writeArray;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06002926 RID: 10534 RVA: 0x00101D79 File Offset: 0x000FFF79
		public byte[] ReadArray
		{
			get
			{
				return this.readArray;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06002927 RID: 10535 RVA: 0x00101D81 File Offset: 0x000FFF81
		public ManualResetEvent ManualEvent
		{
			get
			{
				return this.manualEvent;
			}
		}

		// Token: 0x0400203E RID: 8254
		private FileStream fStream;

		// Token: 0x0400203F RID: 8255
		private byte[] writeArray;

		// Token: 0x04002040 RID: 8256
		private byte[] readArray;

		// Token: 0x04002041 RID: 8257
		private ManualResetEvent manualEvent;
	}
}
