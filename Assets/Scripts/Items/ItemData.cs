using UnityEngine;

/*
Cada item do jogo é um asset. Comparar por referencias/tags
*/
[CreateAssetMenu(menuName = "Jogo/Item", fileName = "NovoItem")]
public class ItemData : ScriptableObject
{
    public string nome;
    public Sprite sprite;
}
