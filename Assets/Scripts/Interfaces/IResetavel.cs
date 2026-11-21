using System.Collections.Generic;

/*
Objetos que voltam ao estado inicial quando o jogador regressa a um checkpoint
*/
public interface IResetavel
{
    void ResetarEstado();
}

/*
Registo central dos objetos resetáveis. Cada objeto regista-se a si próprio
*/
public static class RegistoResetaveis
{
    private static readonly List<IResetavel> objetos = new List<IResetavel>();

    public static void Registar(IResetavel r)
    {
        if (!objetos.Contains(r)) 
            objetos.Add(r);
    }

    public static void Remover(IResetavel r)
    {
        objetos.Remove(r);
    }

    public static void ResetarTodos()
    {
        //trabalha sobre uma cópia: ao resetar, objetos podem destruir-se ou registar-se
        IResetavel[] copia = objetos.ToArray();

        foreach (IResetavel r in copia)
        {
            if (r is UnityEngine.Object o && o == null) 
                continue;
                
            r.ResetarEstado();
        }
    }

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Limpar()
    {
        objetos.Clear();
    }
}
