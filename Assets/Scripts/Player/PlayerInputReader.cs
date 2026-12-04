using UnityEngine;

/*
Ponto único de leitura do input do jogador. Devolve "nada" quando o jogo está
bloqueado (puzzle aberto, menu...), por isso os outros scripts não repetem esse if.
*/
public class PlayerInputReader : MonoBehaviour
{
    public float Horizontal => EstadoJogo.InputBloqueado ? 0f : Input.GetAxisRaw("Horizontal");

    public bool SaltoPressionado => !EstadoJogo.InputBloqueado && Input.GetKeyDown(KeyCode.Space);

    public bool AtaquePressionado => !EstadoJogo.InputBloqueado && Input.GetKeyDown(KeyCode.F);

    public bool InteragirPressionado => !EstadoJogo.InputBloqueado && Input.GetKeyDown(KeyCode.E);

    public bool InteragirSegurado => !EstadoJogo.InputBloqueado && Input.GetKey(KeyCode.E);
}
