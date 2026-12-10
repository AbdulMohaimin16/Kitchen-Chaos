using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Recipe", menuName = "ScriptableObjects/RecipeScriptableObject")]
public class RecipeScriptableObject : ScriptableObject
{
    public List<KitchenObjectScriptableObject> kitchenObjectSOList;
    public string recipeName;
}
