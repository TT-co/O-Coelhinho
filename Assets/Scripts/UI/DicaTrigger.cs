using UnityEngine;

public class DicaTrigger : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string mensagem;
    [SerializeField] private float duracao = 3.5f;
    [SerializeField] private bool apenasUmaVez = false;

    private bool jaMostrou = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (apenasUmaVez && jaMostrou)
            return;

        jaMostrou = true;
        InteracaoUI.Instance.MostrarDica(mensagem, duracao);
    }
}