using UnityEngine;


/*
Qualquer coisa com que o jogador interage ao carregar em E (portas, puzzles...)
*/
public interface IInteragivel
{
    void Interagir(GameObject interagidor);
    bool PodeInteragir { get; }
    void TocarSom(AudioClip clip);
}
