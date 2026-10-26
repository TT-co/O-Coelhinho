using System.Collections;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    [Header("Configuração de Tempo (Ciclo)")]
    public float tempoLigada = 5f;
    public float tempoDesligada = 3f;

    private bool estaLigada = true;

    void Start()
    {
        StartCoroutine(CicloCamaraRoutine());
    }

    IEnumerator CicloCamaraRoutine()
    {
        while (true)
        {
            estaLigada = true;
            yield return new WaitForSeconds(tempoLigada);
            
            estaLigada = false;
            yield return new WaitForSeconds(tempoDesligada);
        }
    }

    public bool EstaCamaraLigada()
    {
        return estaLigada;
    }
}