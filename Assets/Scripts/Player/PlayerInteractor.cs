using System.Collections.Generic;
using UnityEngine;

/*
Trata do "carregar E" para tudo o que seja IInteragivel (portas, puzzles...).
*/
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float margemPrompt = 0.4f;

    private struct Entrada
    {
        public IInteragivel alvo;
        public Collider2D colisor;
    }

    private readonly List<Entrada> objetos = new List<Entrada>();
    private PlayerInputReader input;



    void Awake()
    {
        input = GetComponent<PlayerInputReader>();
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.TryGetComponent(out IInteragivel interagivel)) 
            return;

        for (int i = 0; i < objetos.Count; i++)
            if (objetos[i].alvo == interagivel) return;

        objetos.Add(new Entrada { alvo = interagivel, colisor = outro });
    }

    void OnTriggerExit2D(Collider2D outro)
    {
        if (!outro.TryGetComponent(out IInteragivel interagivel)) 
            return;

        for (int i = objetos.Count - 1; i >= 0; i--)
            if (objetos[i].alvo == interagivel)
                objetos.RemoveAt(i);
    }

    void Update()
    {
        //com um puzzle aberto ou numa transição não há prompt nem interação
        if (EstadoJogo.InputBloqueado) 
            return;

        int melhor = -1;
        float melhorDistancia = float.MaxValue;

        for (int i = objetos.Count - 1; i >= 0; i--)
        {
            Component componente = objetos[i].alvo as Component;

            //objetos destruídos (ex.: porta aberta) saem da lista
            if (componente == null || objetos[i].colisor == null)
            {
                objetos.RemoveAt(i);
                continue;
            }

            if (!objetos[i].alvo.PodeInteragir) continue;

            float d = ((Vector2)componente.transform.position - (Vector2)transform.position).sqrMagnitude;

            if (d < melhorDistancia)
            {
                melhorDistancia = d;
                melhor = i;
            }
        }

        if (melhor < 0) 
            return;

        Entrada escolhida = objetos[melhor];

        Bounds limites = escolhida.colisor.bounds;
        InteracaoUI.Instance.MostrarPrompt(new Vector3(limites.center.x, limites.max.y + margemPrompt, 0f));

        if (input.InteragirPressionado)
            escolhida.alvo.Interagir(gameObject);
    }
}
