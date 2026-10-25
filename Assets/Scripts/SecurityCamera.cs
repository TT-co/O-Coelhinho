using System.Collections;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    // configuração de tempo
    public float tempoLigada = 5f;
    public float tempoDesligada = 3f;

    private bool estaLigada = true;

    // componentes
    public GameObject feixeLuz; 
    public Transform pontoInimigo; 
    public GameObject inimigoPrefab;

    public float rotationSpeed = 2f;
    public float maxAngle = 45f;
    private float startAngle;

    
    void Start()
    {
        //startAngle = transform.rotation.eulerAngles.z;
        // Inicia a rotina do ciclo ON/OFF
        StartCoroutine(CicloCamara());
    }

    
    void Update()
    {
        // Cria um movimento de balanço (oscilação) estilo pêndulo
        float angle = startAngle + Mathf.Sin(Time.time * rotationSpeed) * maxAngle;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    // Detetar se o jogador toca na luz da câmara
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Visto pela câmara! BEEP BEEP! Alarme acionado!");
            // chamar a lógica de dano ou ativar o inimigo

            // Procura o script de vida no jogador e tira um coração
            /*PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TomarDano();
            }*/
            // ligar a maquina de estados do inimigo para ele ir investigar
            // Ou fazer spawn de um mini coelho guarda na posição
        }
    }

    IEnumerator CicloCamara()
    {
        while (true)
        {
            // LIGADA
            estaLigada = true;
            if (feixeLuz != null) feixeLuz.SetActive(true);
            yield return new WaitForSeconds(tempoLigada);

            // DESLIGADA
            estaLigada = false;
            if (feixeLuz != null) feixeLuz.SetActive(false);
            yield return new WaitForSeconds(tempoDesligada);
        }
    }
}
