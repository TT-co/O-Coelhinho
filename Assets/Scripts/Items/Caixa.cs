using UnityEngine;

/// <summary>
/// Caixa que o jogador agarra com E (premido).
/// A caixa precisa de 2 colliders: um sólido (a própria caixa) e um trigger um pouco maior (a zona onde aparece o [E]).
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class Caixa : MonoBehaviour, IInteragivel
{
    public bool PodeInteragir => true;

    public void Interagir(GameObject interagidor)
    {
        if (interagidor.TryGetComponent(out PlayerController jogador))
            jogador.AgarrarCaixa(this);
    }
}