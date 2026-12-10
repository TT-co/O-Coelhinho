using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/*
Autosave (PlayerPrefs) com dois níveis:
  - ENTRADA do nível: cena + peluche ativo + corações com que se entrou (fallback, e é o que o game over usa);
  - CHECKPOINT: cena + posição + peluche ativo + corações + inventário + objetos já usados (itens apanhados,
    portas abertas, puzzles resolvidos, passagens desbloqueadas).
 "Continuar" usa o checkpoint se existir; senão, a entrada do nível.
*/
public static class GuardarJogo
{
    private const int VERSAO = 2; //sobe este número se mudares o formato do save: os saves antigos deixam de ser usados

    private const string KEY_VERSAO = "Save_Versao";
    private const string KEY_TEM_SAVE = "Save_Existe";
    private const string KEY_PELUCHE_INICIAL = "Save_PelucheInicial";

    //entrada do nível
    private const string KEY_CENA = "Save_Cena";
    private const string KEY_PELUCHE_ATIVO = "Save_PelucheAtivo";
    private const string KEY_CORACOES = "Save_Coracoes";

    //checkpoint
    private const string KEY_TEM_CHECKPOINT = "Save_TemCheckpoint";
    private const string KEY_CK_CENA = "Save_CkCena";
    private const string KEY_CK_X = "Save_CkX";
    private const string KEY_CK_Y = "Save_CkY";
    private const string KEY_CK_PELUCHE = "Save_CkPeluche";
    private const string KEY_CK_CORACOES = "Save_CkCoracoes";
    private const string KEY_CK_INVENTARIO = "Save_CkInventario";
    private const string KEY_CK_USADOS = "Save_CkUsados";

    private const char SEP_USADOS = '#';


    // ---------- estado em memória ----------

    //objetos do nível já usados nesta tentativa (ids). Vão para o save quando se toca num checkpoint.
    private static readonly HashSet<string> usados = new HashSet<string>();

    //só é verdadeiro entre carregar um checkpoint e o PlayerHealth arrancar:
    //os objetos verificam isto no Awake e desaparecem / ficam resolvidos como estavam
    private static bool aplicarUsados;

    private static bool temPendente;
    private static Vector2 posPendente;
    private static string inventarioPendente;

    // ---------- consultas ----------

    public static bool ExisteSave()
    {
        return PlayerPrefs.GetInt(KEY_TEM_SAVE, 0) == 1
            && PlayerPrefs.GetInt(KEY_VERSAO, 0) == VERSAO;
    }

    public static bool TemCheckpoint()
    {
        return ExisteSave() && PlayerPrefs.GetInt(KEY_TEM_CHECKPOINT, 0) == 1;
    }

    //a cena onde o "Continuar" retoma: a do checkpoint, ou a da entrada do nível
    public static string ObterCenaParaContinuar(string cenaPadrao)
    {
        string cena = PlayerPrefs.GetString(TemCheckpoint() ? KEY_CK_CENA : KEY_CENA, cenaPadrao);
        return Application.CanStreamedLevelBeLoaded(cena) ? cena : cenaPadrao;
    }

    // ---------- guardar ----------

    //novo jogo: o peluche escolhido no menu (é ele que define a ordem da equipa)
    public static void GuardarEscolha(int pelucheInicial)
    {
        PlayerPrefs.SetInt(KEY_PELUCHE_INICIAL, pelucheInicial);
    }

    //início de um nível: guarda o estado com que se entra e deita fora o checkpoint antigo
    public static void GuardarProgresso(int pelucheAtivo, int coracoes)
    {
        PlayerPrefs.SetInt(KEY_VERSAO, VERSAO);
        PlayerPrefs.SetInt(KEY_TEM_SAVE, 1);
        PlayerPrefs.SetString(KEY_CENA, SceneManager.GetActiveScene().name);
        PlayerPrefs.SetInt(KEY_PELUCHE_ATIVO, pelucheAtivo);
        PlayerPrefs.SetInt(KEY_CORACOES, coracoes);
        PlayerPrefs.SetInt(KEY_TEM_CHECKPOINT, 0);
        PlayerPrefs.Save();
    }

    //máquina de ponto: guarda tudo o que é preciso para retomar exatamente aqui
    public static void GuardarCheckpoint(Vector2 posicao, int pelucheAtivo, int coracoes, string inventario)
    {
        PlayerPrefs.SetInt(KEY_VERSAO, VERSAO);
        PlayerPrefs.SetInt(KEY_TEM_SAVE, 1);
        PlayerPrefs.SetInt(KEY_TEM_CHECKPOINT, 1);
        PlayerPrefs.SetString(KEY_CK_CENA, SceneManager.GetActiveScene().name);
        PlayerPrefs.SetFloat(KEY_CK_X, posicao.x);
        PlayerPrefs.SetFloat(KEY_CK_Y, posicao.y);
        PlayerPrefs.SetInt(KEY_CK_PELUCHE, pelucheAtivo);
        PlayerPrefs.SetInt(KEY_CK_CORACOES, coracoes);
        PlayerPrefs.SetString(KEY_CK_INVENTARIO, inventario ?? "");
        PlayerPrefs.SetString(KEY_CK_USADOS, string.Join(SEP_USADOS.ToString(), usados));
        PlayerPrefs.Save();
    }

    //morreram todos os peluches: o próximo "Continuar" / "Tentar novamente" recomeça o nível
    public static void LimparCheckpoint()
    {
        PlayerPrefs.SetInt(KEY_TEM_CHECKPOINT, 0);
        PlayerPrefs.Save();
    }


    // ---------- carregar ----------

    /// <summary>
    /// Reconstrói a equipa na SessaoJogo a partir do save e deixa o checkpoint (se houver) pronto para ser aplicado
    /// quando o nível arrancar. Precisa da lista completa dos peluches, pela mesma ordem do menu de escolha.
    /// Ajusta os nomes ao teu SessaoJogo se forem diferentes.
    /// </summary>
    public static bool RestaurarSessao(Peluche[] todos)
    {
        if (!ExisteSave() || todos == null || todos.Length == 0)
            return false;

        bool checkpoint = TemCheckpoint();
        int n = todos.Length;

        int inicial = Mathf.Clamp(PlayerPrefs.GetInt(KEY_PELUCHE_INICIAL, 0), 0, n - 1);
        int ativo = Mathf.Clamp(PlayerPrefs.GetInt(checkpoint ? KEY_CK_PELUCHE : KEY_PELUCHE_ATIVO, 0), 0, n - 1);
        int coracoes = Mathf.Max(1, PlayerPrefs.GetInt(checkpoint ? KEY_CK_CORACOES : KEY_CORACOES, 1));

        //a mesma regra do CharacterSelector: o escolhido primeiro, depois o anterior da lista (circular)
        Peluche[] ordem = new Peluche[n];
        for (int k = 0; k < n; k++)
            ordem[k] = todos[(inicial - k + n) % n];

        SessaoJogo.Guardar(ordem, ativo, coracoes);

        PrepararPendente(checkpoint);
        return true;
    }

    static void PrepararPendente(bool checkpoint)
    {
        usados.Clear();
        aplicarUsados = false;
        temPendente = false;
        inventarioPendente = null;

        if (!checkpoint) return;

        temPendente = true;
        posPendente = new Vector2(PlayerPrefs.GetFloat(KEY_CK_X, 0f), PlayerPrefs.GetFloat(KEY_CK_Y, 0f));
        inventarioPendente = PlayerPrefs.GetString(KEY_CK_INVENTARIO, "");

        foreach (string id in PlayerPrefs.GetString(KEY_CK_USADOS, "").Split(SEP_USADOS))
            if (!string.IsNullOrEmpty(id))
                usados.Add(id);

        aplicarUsados = true;
    }

    //chamado pelo PlayerHealth quando o nível arranca: devolve a posição do checkpoint a aplicar (uma só vez)
    public static bool TomarCheckpointPendente(out Vector2 posicao)
    {
        posicao = posPendente;
        if (!temPendente) return false;

        temPendente = false;
        aplicarUsados = false; //os objetos do nível já fizeram a sua verificação no Awake
        return true;
    }

    //chamado pelo Inventario quando arranca: devolve os itens guardados (uma só vez)
    public static string TomarInventarioPendente()
    {
        string guardado = inventarioPendente;
        inventarioPendente = null;
        return guardado;
    }

    // ---------- objetos já usados ----------

    //id estável de um objeto do nível: cena + nome + posição. Não mudes o nome nem a posição depois de haver saves.
    static string Id(Component c)
    {
        return c.gameObject.scene.name + "|" + c.gameObject.name + "|"
             + Mathf.RoundToInt(c.transform.position.x * 10f) + "|"
             + Mathf.RoundToInt(c.transform.position.y * 10f);
    }

    public static void MarcarUsado(Component c)
    {
        usados.Add(Id(c));
    }

    //só dá "sim" logo depois de carregar um checkpoint (no Awake dos objetos)
    public static bool FoiUsado(Component c)
    {
        return aplicarUsados && usados.Contains(Id(c));
    }

    //início normal de um nível: esquece o que foi usado na tentativa anterior
    public static void LimparUsados()
    {
        usados.Clear();
        aplicarUsados = false;
    }

    // ---------- apagar ----------

    //apaga só as chaves do save (o DeleteAll também apagava o volume, a resolução, etc.)
    public static void ApagarSave()
    {
        string[] chaves =
        {
            KEY_VERSAO, KEY_TEM_SAVE, KEY_PELUCHE_INICIAL,
            KEY_CENA, KEY_PELUCHE_ATIVO, KEY_CORACOES,
            KEY_TEM_CHECKPOINT, KEY_CK_CENA, KEY_CK_X, KEY_CK_Y,
            KEY_CK_PELUCHE, KEY_CK_CORACOES, KEY_CK_INVENTARIO, KEY_CK_USADOS
        };

        foreach (string chave in chaves)
            PlayerPrefs.DeleteKey(chave);

        PlayerPrefs.Save();

        usados.Clear();
        aplicarUsados = false;
        temPendente = false;
        inventarioPendente = null;

        SessaoJogo.Limpar(); //a equipa em memória também tem de desaparecer
    }
}