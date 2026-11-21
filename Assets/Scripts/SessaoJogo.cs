using UnityEngine;

/*
Estado da equipa de peluches que sobrevive entre cenas.
Guarda o estado À ENTRADA do nível atual: é ele que é restaurado quando se muda de nível
e também quando se recarrega o nível depois de morrerem os 5 peluches (game over).
*/
public static class SessaoJogo
{
    public static Peluche[] equipa { get; private set; }  //peluches pela ordem de jogo
    public static int idxAtivo { get; private set; }
    public static int coracoes { get; private set; }

    public static bool temEquipa => equipa != null && equipa.Length > 0;

    public static void Guardar(Peluche[] peluches, int ativo, int vida)
    {
        equipa = peluches;
        idxAtivo = ativo;
        coracoes = vida;
    }

    //para um "novo jogo" a partir de um menu principal
    public static void Limpar()
    {
        equipa = null;
        idxAtivo = 0;
        coracoes = 0;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        Limpar();
    }
}
