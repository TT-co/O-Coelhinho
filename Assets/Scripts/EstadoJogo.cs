using UnityEngine;

/*
Estado global simples: diz aos scripts do jogador se devem ignorar o input
(puzzles, menus, etc.) e trata de pausar/retomar o tempo.
*/
public static class EstadoJogo
{
    public static bool InputBloqueado { get; private set; }

    private static bool tempoPausado;
    private static float escalaTempoAnterior = 1f;

    //garante que o estado não "sobrevive" entre execuções no editor (Enter Play Mode sem domain reload)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        InputBloqueado = false;
        tempoPausado = false;
        escalaTempoAnterior = 1f;
    }

    public static void Bloquear()
    {
        if (InputBloqueado) 
            return;

        InputBloqueado = true;
        tempoPausado = true;
        escalaTempoAnterior = Time.timeScale;
        Time.timeScale = 0f;
    }

    //bloqueia só o input, o tempo continua a correr (ex.: o jogador anda sozinho até às escadas)
    public static void BloquearApenasInput()
    {
        if (InputBloqueado) 
            return;

        InputBloqueado = true;
        tempoPausado = false;
    }

    public static void Libertar()
    {
        if (!InputBloqueado) 
            return;

        InputBloqueado = false;

        if (tempoPausado)
        {
            Time.timeScale = escalaTempoAnterior;
            tempoPausado = false;
        }
    }
}
