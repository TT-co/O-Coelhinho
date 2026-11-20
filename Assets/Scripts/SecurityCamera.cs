using System.Collections;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    [Header("Configuração de Tempo (Ciclo)")]
    public float tempoLigada = 5f;
    public float tempoDesligada = 3f;

    private bool estaLigada = true;
    private CameraFollow camFollow;

    void Start()
    {
        camFollow = FindAnyObjectByType<CameraFollow>();
        StartCoroutine(CicloCamaraRoutine());
    }

    IEnumerator CicloCamaraRoutine()
    {
        while (true)
        {
            Debug.Log(camFollow);
            
            estaLigada = true;
            if (camFollow != null) camFollow.DefinirFalhaEnergia(false); // ao voltar a energia
            yield return new WaitForSeconds(tempoLigada);
            
            estaLigada = false;
            if (camFollow != null) camFollow.DefinirFalhaEnergia(true);  // ao apagar
            yield return new WaitForSeconds(tempoDesligada);
        }
    }

    public bool EstaCamaraLigada()
    {
        return estaLigada;
    }
}