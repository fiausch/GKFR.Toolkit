using System;
using System.Collections.Generic;

namespace Aube;

public abstract class SaveManager : Singleton<SaveManager>
{
	public class BaseRequest
	{
	}

	public class BaseResponse
	{
		public enum ReturnCodeEnum
		{
			Ok,
			Generic_Error,
			Load_Generic_Error,
			Save_Generic_Error,
			File_Not_Found,
			File_Corrupted,
			Disk_Full,
			Save_Too_Big
		}

		public ReturnCodeEnum ReturnCode { get; set; }

		public BaseResponse()
		{
			ReturnCode = ReturnCodeEnum.Ok;
		}
	}

	public class LoadRequest : BaseRequest
	{
		public List<string> Filenames { get; set; }

		public Action<LoadResponse> DoneCallback { get; set; }

		public LoadRequest()
		{
			Filenames = new List<string>();
		}
	}

	public class LoadResponse : BaseResponse
	{
		public Dictionary<string, byte[]> FilesData;

		public LoadResponse()
		{
			FilesData = new Dictionary<string, byte[]>();
		}
	}

	public class SaveRequest : BaseRequest
	{
		public Dictionary<string, byte[]> FilesData;

		public Action<SaveResponse> DoneCallback { get; set; }

		public SaveRequest()
		{
			FilesData = new Dictionary<string, byte[]>();
		}
	}

	public class SaveResponse : BaseResponse
	{
	}

	public class DeleteRequest : BaseRequest
	{
		public List<string> Filenames { get; set; }

		public Action<BaseResponse> DoneCallback { get; set; }

		public DeleteRequest()
		{
			Filenames = new List<string>();
		}
	}

	public abstract void initialize(Action<bool> initCallback, BasePlayerHandle.PlayerId playerId);

	public virtual void Save(byte[] dataByteToSave, string filename, Action<bool> saveCallback)
	{
	}

	public virtual void Save(SaveRequest request)
	{
		Log.Warning("Using fallback SaveManager.Save fonction, implement it correctly for your platform, this will only save the first file in the request");
		if (request.FilesData.Count > 0)
		{
			using (Dictionary<string, byte[]>.KeyCollection.Enumerator enumerator = request.FilesData.Keys.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					Save(request.FilesData[current], current, (bool result) =>
					{
						SaveResponse obj = new SaveResponse
						{
							ReturnCode = ((!result) ? BaseResponse.ReturnCodeEnum.Save_Generic_Error : BaseResponse.ReturnCodeEnum.Ok)
						};
						request.DoneCallback?.Invoke(obj);
					});
				}
				return;
			}
		}
		SaveResponse saveResponse = new SaveResponse();
		saveResponse.ReturnCode = BaseResponse.ReturnCodeEnum.Ok;
		request.DoneCallback?.Invoke(saveResponse);
	}

	public virtual void Load(string filename, Action<bool, byte[]> loadCallback)
	{
	}

	public virtual void Load(LoadRequest request)
	{
		Log.Warning("Using fallback SaveManager.Load fonction, implement it correctly for your platform, this will only load the first file in the request");
		if (request.Filenames.Count > 0)
		{
			Load(request.Filenames[0], (bool result, byte[] data) =>
			{
				LoadResponse obj = new LoadResponse
				{
					ReturnCode = ((!result) ? BaseResponse.ReturnCodeEnum.Load_Generic_Error : BaseResponse.ReturnCodeEnum.Ok)
				};
				request.DoneCallback?.Invoke(obj);
			});
		}
		else
		{
			LoadResponse loadResponse = new LoadResponse();
			loadResponse.ReturnCode = BaseResponse.ReturnCodeEnum.Ok;
			request.DoneCallback?.Invoke(loadResponse);
		}
	}

	public abstract void Delete(DeleteRequest request);

	public abstract void CleanUp();
}
