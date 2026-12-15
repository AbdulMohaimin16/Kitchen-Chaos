using System;
using UnityEngine;

public class BaseCounter : MonoBehaviour, IKitchenObjectParent
{
    public static event EventHandler OnAnyObjectPlacedHere;


    [SerializeField] private Transform counterTopPoint;

    private GetKitchenObjectType getKitchenObjectType;
    public virtual void Interact(Player player)
    {
        Debug.LogError("BaseCounter.Interact();");
    }
    public virtual void InteractAlternate(Player player)
    {
        //Debug.LogError("BaseCounter.InteractAlternate();");
    }


    public Transform GetKitchenObjectFollowTransform()
    {
        return counterTopPoint;
    }

    public void SetKitchenObject(GetKitchenObjectType getKitchenObjectType)
    {
        this.getKitchenObjectType = getKitchenObjectType;

        if (getKitchenObjectType != null)
        {
            OnAnyObjectPlacedHere?.Invoke(this, EventArgs.Empty);
        }
    }

    public GetKitchenObjectType GetKitchenObject()
    {
        return getKitchenObjectType;
    }

    public void ClearKitchenObject()
    {
        getKitchenObjectType = null;
    }

    public bool HasKitchenObject()
    {
        return getKitchenObjectType != null;
    }
}
