using System;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public class InAppManager : Singleton<InAppManager>
{
	private AInAppService _inAppService;

	private bool pendingRequest;

	private string[] _productIds;

	public Action<List<InAppProductData>> OnProductDataReceived;

	public Action OnGotFocus;

	public Action OnLostFocus;

	public AInAppService.PurchaseDelegate OnPurchaseSucceed;

	public AInAppService.PurchaseDelegate OnPurchaseFailed;

	public AInAppService.PurchaseDelegate OnPurchaseCancelled;

	public bool InAppAvaible
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			if (_inAppService.CanMakePurchase)
			{
				return (int)Application.internetReachability > 0;
			}
			return false;
		}
	}

	public void CollectStoreInfo(string[] productIds)
	{
		if (!pendingRequest)
		{
			pendingRequest = true;
			if (_inAppService != null)
			{
				_inAppService.Dispose();
			}
			_inAppService = null;
			_productIds = productIds;
			Log.Warning("** NO STORE **" + EDbgCategory.INAPP);
			_inAppService = new DummyInApp(_productIds);
			GetData();
		}
	}

	public void GetData()
	{
		_inAppService.GetData();
	}

	public void ProductListReceived(List<InAppProductData> pProductData)
	{
		pendingRequest = false;
		if (pProductData.Count != 0 && OnProductDataReceived != null)
		{
			OnProductDataReceived(pProductData);
		}
	}

	public void PurchaseProduct(string pProductId)
	{
		_inAppService.PurchaseProduct(pProductId);
		if (OnGotFocus != null)
		{
			OnGotFocus();
		}
	}

	private void PurchaseSucceed(string pProductId)
	{
		if (OnPurchaseSucceed != null)
		{
			OnPurchaseSucceed(pProductId);
		}
		if (OnLostFocus != null)
		{
			OnLostFocus();
		}
	}

	private void PurchaseFailed(string pError)
	{
		if (OnPurchaseFailed != null)
		{
			OnPurchaseFailed(pError);
		}
		if (OnLostFocus != null)
		{
			OnLostFocus();
		}
	}

	private void PurchaseCancelled(string pError)
	{
		if (OnPurchaseCancelled != null)
		{
			OnPurchaseCancelled(pError);
		}
		if (OnLostFocus != null)
		{
			OnLostFocus();
		}
	}

	private void RestoreSucceed()
	{
	}

	private void RestoreFailed(string pError)
	{
	}
}
