using UnityEngine;
using UnityEngine.SceneManagement;

/// <remarks>
/// Author: Gemini
/// </remarks>
public class DebugAtalhos : MonoBehaviour
{
    [Header("Mudar de Cena (Ctrl + F1, F2, F3... ou Ctrl + Shift + 1, 2, 3...)")]
    [SerializeField] private string[] nomesCenas = { "Menu Inicial", "Nivel 1", "Nivel 2", "Nivel 3", "CenaFinal" };

    [Header("Zonas na Cena Atual (Ctrl + 1, 2, 3...)")]
    [SerializeField] private string prefixoZona = "Zona";

    private static DebugAtalhos instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        bool modificador = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)
                        || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        for (int i = 0; i < 9; i++)
        {
            KeyCode teclaTopo = KeyCode.Alpha1 + i;
            KeyCode teclaNumpad = KeyCode.Keypad1 + i;
            KeyCode teclaF = KeyCode.F1 + i;

            // F1..F9 (direto ou com Ctrl/Shift) -> Muda de Cena
            if (Input.GetKeyDown(teclaF))
            {
                IrParaCena(i);
                return;
            }

            // Ctrl + 1..9 OU Shift + 1..9 -> Teletransporta para Zona1..Zona9
            if (modificador && (Input.GetKeyDown(teclaTopo) || Input.GetKeyDown(teclaNumpad)))
            {
                IrParaZona(i + 1);
                return;
            }
        }
    }

    private void IrParaCena(int indice)
    {
        if (nomesCenas == null || indice < 0 || indice >= nomesCenas.Length)
            return;

        string cena = nomesCenas[indice];
        if (string.IsNullOrEmpty(cena))
            return;

        Time.timeScale = 1f;
        EstadoJogo.Libertar();
        SceneManager.LoadScene(cena);
    }

    private void IrParaZona(int numeroZona)
    {
        GameObject zonaObj = GameObject.Find(prefixoZona + numeroZona) ?? GameObject.Find(prefixoZona + " " + numeroZona);
        if (zonaObj == null)
            return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            return;

        Time.timeScale = 1f;
        EstadoJogo.Libertar();

        player.transform.position = zonaObj.transform.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }
}