using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "RecipeList", menuName = "ScriptableObjects/RecipeListScriptableObject")]
public class RecipeListScriptableObject : ScriptableObject
{
    public List<RecipeScriptableObject> recipeSOList;
}
