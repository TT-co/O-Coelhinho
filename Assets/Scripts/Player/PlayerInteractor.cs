using System.Collections.Generic;
using UnityEngine;

/*
Trata do "carregar E" para tudo o que seja IInteragivel (portas, puzzles...).
*/
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerInteractor : MonoBehaviour
{
    private readonly List<IInteragivel> objetos = new List<IInteragivel>();
    private PlayerInputReader input;

    void Awake()
    {
        input = GetComponent<PlayerInputReader>();
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.TryGetComponent(out IInteragivel interagivel) && !objetos.Contains(interagivel))
            objetos.Add(interagivel);
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.TryGetComponent(out IInteragivel interagivel))
            objetos.Remove(interagivel);
    }

    void Update()
    {
        if (!input.InteragirPressionado) 
            return;

        IInteragivel maisPerto = null;
        float melhorDistancia = float.MaxValue;

        for (int i = objetos.Count - 1; i >= 0; i--)
        {
            //objetos destruídos (ex.: porta aberta) saem da lista
            Component c = objetos[i] as Component;
            if (c == null)
            {
                objetos.RemoveAt(i);
                continue;
            }

            float d = ((Vector2)c.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (d < melhorDistancia)
            {
                melhorDistancia = d;
                maisPerto = objetos[i];
            }
        }

        if (maisPerto != null)
            maisPerto.Interagir(gameObject);
    }
}
