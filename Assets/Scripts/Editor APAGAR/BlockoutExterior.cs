using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gera, com blocos, a zona "Exterior e Entrada na Fábrica" do nível 1: chão, fachada, obstáculo de salto,
/// pedra, caixote, janela interativa, o interior onde se cai, a máquina de ponto e as zonas de câmara.
/// Menu: Jogo > Blockout > Nivel 1 - Exterior e Entrada.
/// As medidas são lidas do jogador que estiver na cena (altura e altura do salto), por isso o nível
/// fica à tua escala. Pode ser corrido várias vezes: apaga o objeto BLOCKOUT_Nivel1_Exterior antes de gerar de novo.
/// </summary>
public class BlockoutExterior : ScriptableWizard
{
    [Header("Medidas (lidas da cena; podes alterar)")]
    public float alturaJogador = 1.5f;
    public float alturaSalto = 3f;
    public float tamanhoCamara = 5f;
    public string layerChao = "Ground";

    static readonly Color corChao = new Color(0.25f, 0.25f, 0.29f);
    static readonly Color corLimite = new Color(0.16f, 0.16f, 0.19f);
    static readonly Color corFachada = new Color(0.20f, 0.23f, 0.28f);
    static readonly Color corCaixote = new Color(0.55f, 0.40f, 0.25f);
    static readonly Color corPedra = new Color(0.95f, 0.60f, 0.20f);
    static readonly Color corPorta = new Color(0.20f, 0.30f, 0.60f);
    static readonly Color corJanela = new Color(0.50f, 0.75f, 0.90f, 0.6f);
    static readonly Color corInterior = new Color(0.30f, 0.27f, 0.24f);
    static readonly Color corFundoInterior = new Color(0.14f, 0.13f, 0.12f);
    static readonly Color corMaquina = new Color(0.75f, 0.60f, 0.70f);

    [MenuItem("Jogo/Blockout/Nivel 1 - Exterior e Entrada")]
    static void Abrir()
    {
        BlockoutExterior w = DisplayWizard<BlockoutExterior>("Blockout: Exterior e Entrada", "Gerar");
        w.LerDaCena();
    }

    //lê a altura do jogador e a altura do salto (calculada pela física) a partir do jogador na cena
    void LerDaCena()
    {
        PlayerController jogador = FindFirstObjectByType<PlayerController>();

        if (jogador != null)
        {
            if (jogador.TryGetComponent(out Collider2D col))
                alturaJogador = col.bounds.size.y;

            SerializedObject so = new SerializedObject(jogador);
            SerializedProperty forca = so.FindProperty("forcaSalto");

            if (forca != null && jogador.TryGetComponent(out Rigidbody2D rb))
            {
                float g = Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale;
                float v0 = forca.floatValue / Mathf.Max(rb.mass, 0.0001f);
                if (g > 0.0001f)
                    alturaSalto = v0 * v0 / (2f * g);
            }
        }

        Camera cam = Camera.main;
        if (cam != null && cam.orthographic)
            tamanhoCamara = cam.orthographicSize;
    }

    void OnWizardCreate()
    {
        int layer = LayerMask.NameToLayer(layerChao);
        if (layer < 0)
        {
            Debug.LogWarning("Blockout: a layer '" + layerChao + "' não existe (Edit > Project Settings > Tags and Layers). " +
                             "Os blocos ficam na layer Default e o jogador não vai detetar o chão.");
            layer = 0;
        }

        Sprite quadrado = ObterSpriteQuadrado();
        ItemData pedra = ObterItem("Pedra");

        float hp = Mathf.Max(0.5f, alturaJogador);
        float saltoReal = Mathf.Max(hp * 0.8f, alturaSalto);
        float saltoUtil = Mathf.Min(saltoReal, hp * 2.5f); //evita níveis gigantes se o salto for enorme
        float c = tamanhoCamara;

        Debug.Log("Blockout: altura do jogador = " + hp.ToString("0.00") + ", altura do salto = " +
                  saltoReal.ToString("0.00") + " (usada: " + saltoUtil.ToString("0.00") + ")");

        GameObject raiz = new GameObject("BLOCKOUT_Nivel1_Exterior");
        Undo.RegisterCreatedObjectUndo(raiz, "Blockout Exterior");
        Transform r = raiz.transform;

        // ---------------- EXTERIOR ----------------
        float xEsq = -18f, xDir = 50f;
        float xFachada = 32f;
        float xCaixote = 41f;

        float alturaCaixote = Mathf.Min(Mathf.Max(0.5f * saltoUtil, 1.25f * hp), 0.8f * saltoReal);
        float janelaLargura = 2.6f;
        float janelaAltura = hp * 1.6f;
        float janelaBase = alturaCaixote + 0.1f;

        Bloco(r, "CHAO_Exterior", new Vector2((xEsq + xDir) / 2f, -1f), new Vector2(xDir - xEsq, 2f), corChao, quadrado, 0, true, layer);
        Bloco(r, "LIMITE_Esquerdo", new Vector2(xEsq - 0.5f, 6f), new Vector2(1f, 14f), corLimite, quadrado, 0, true, layer);
        Bloco(r, "LIMITE_Direito", new Vector2(xDir + 0.5f, 6f), new Vector2(1f, 14f), corLimite, quadrado, 0, true, layer);

        //fachada da fábrica (fundo, sem colisão) com a porta principal trancada
        Bloco(r, "FACHADA_fundo", new Vector2((xFachada + xDir) / 2f, 5f), new Vector2(xDir - xFachada, 10f), corFachada, quadrado, -10, false, 0);
        Bloco(r, "PORTA_PRINCIPAL (trancada, sem energia)", new Vector2(xFachada + 3.5f, hp * 0.95f), new Vector2(hp * 1.4f, hp * 1.9f), corPorta, quadrado, -5, false, 0);

        //obstáculo para ensinar a saltar
        float alturaObstaculo = Mathf.Clamp(0.45f * saltoReal, 0.5f, 1.2f * hp);
        Bloco(r, "OBSTACULO_saltar", new Vector2(19f, alturaObstaculo / 2f), new Vector2(1.4f, alturaObstaculo), corCaixote, quadrado, 1, true, layer);

        //pedra para apanhar (por contacto)
        GameObject objPedra = Bloco(r, "PEDRA (item)", new Vector2(9f, 0.2f), new Vector2(0.5f, 0.4f), corPedra, quadrado, 5, false, 0);
        BoxCollider2D triggerPedra = objPedra.AddComponent<BoxCollider2D>();
        triggerPedra.isTrigger = true;
        ItemColetavel coletavel = objPedra.AddComponent<ItemColetavel>();
        Definir(coletavel, "item", pedra);

        //caixote por baixo da janela
        Bloco(r, "CAIXOTE_para_a_janela", new Vector2(xCaixote, alturaCaixote / 2f), new Vector2(2f, alturaCaixote), corCaixote, quadrado, 1, true, layer);

        // ---------------- INTERIOR (mais à direita na mesma cena) ----------------
        float x0 = 80f;
        float comprimento = 34f;

        Bloco(r, "CHAO_Interior", new Vector2(x0 + comprimento / 2f, -1f), new Vector2(comprimento, 2f), corInterior, quadrado, 0, true, layer);
        Bloco(r, "LIMITE_Interior_Esq", new Vector2(x0 - 0.5f, 6f), new Vector2(1f, 14f), corLimite, quadrado, 0, true, layer);
        Bloco(r, "LIMITE_Interior_Dir", new Vector2(x0 + comprimento + 0.5f, 6f), new Vector2(1f, 14f), corLimite, quadrado, 0, true, layer);
        Bloco(r, "FUNDO_Interior", new Vector2(x0 + comprimento / 2f, 5f), new Vector2(comprimento, 10f), corFundoInterior, quadrado, -10, false, 0);

        GameObject destino = Marcador(r, "DESTINO_da_janela (cai do teto)", new Vector2(x0 + 5f, 6.5f), 1);

        //janela: precisa da pedra; depois do vidro partir, carrega-se outra vez em E para passar
        GameObject janela = Bloco(r, "JANELA (pedra + E; depois E para passar)",
            new Vector2(xCaixote, janelaBase + janelaAltura / 2f), new Vector2(janelaLargura, janelaAltura), corJanela, quadrado, -4, false, 0);
        BoxCollider2D triggerJanela = janela.AddComponent<BoxCollider2D>();
        triggerJanela.isTrigger = true;
        PassagemInterativa passagem = janela.AddComponent<PassagemInterativa>();
        Definir(passagem, "itemNecessario", pedra);
        Definir(passagem, "visual", janela.GetComponent<SpriteRenderer>());
        Definir(passagem, "destino", destino.transform);

        //primeira máquina de ponto, logo após a entrada
        GameObject maquina = Bloco(r, "MAQUINA_DE_PONTO", new Vector2(x0 + 22f, 0.8f), new Vector2(0.9f, 1.6f), corMaquina, quadrado, 2, false, 0);
        BoxCollider2D triggerMaquina = maquina.AddComponent<BoxCollider2D>();
        triggerMaquina.isTrigger = true;
        maquina.AddComponent<MaquinaPonto>();

        // ---------------- ZONAS DE CÂMARA ----------------
        float alturaZona = 2f * c;
        float centroY = c - 1f; //o chão (y = 0) fica 1 unidade acima do fundo do ecrã
        CriarZona(r, "ZONA_CAMARA_Exterior", new Vector2((xEsq + xDir) / 2f, centroY), new Vector2(xDir - xEsq, alturaZona));
        CriarZona(r, "ZONA_CAMARA_Interior", new Vector2(x0 + comprimento / 2f, centroY), new Vector2(comprimento, alturaZona));

        // ---------------- MARCADORES (guia do que montar) ----------------
        Marcador(r, "SPAWN_do_jogador (põe o Jogador aqui)", new Vector2(0f, 0.2f), 3);
        Marcador(r, "1_ANDAR (zona livre, sem perigo)", new Vector2(4f, 1.5f), 2);
        Marcador(r, "2_APANHAR_A_PEDRA", new Vector2(9f, 1.5f), 2);
        Marcador(r, "3_SALTAR (obstáculo)", new Vector2(19f, 2.5f), 2);
        Marcador(r, "4_ATACAR_opcional (inimigo de patrulha lento, ensina o F)", new Vector2(27f, 1.5f), 0);
        Marcador(r, "5_JANELA (sobe ao caixote, seleciona a pedra, E)", new Vector2(xCaixote, janelaBase + janelaAltura + 1.5f), 2);
        Marcador(r, "SECCAO_2 -> passadico partido (continua aqui)", new Vector2(x0 + comprimento - 3f, 1.5f), 4);

        Selection.activeGameObject = raiz;
        Debug.Log("Blockout gerado. Pões o Jogador no marcador SPAWN e carregas em Play.");
    }

    // ---------------- Ajudantes ----------------

    static GameObject Bloco(Transform pai, string nome, Vector2 centro, Vector2 tamanho, Color cor, Sprite sprite, int ordem, bool solido, int layer)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        go.transform.position = new Vector3(centro.x, centro.y, 0f);
        go.transform.localScale = new Vector3(tamanho.x, tamanho.y, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = cor;
        sr.sortingOrder = ordem;

        if (solido)
        {
            go.layer = layer;
            go.AddComponent<BoxCollider2D>();
        }

        return go;
    }

    static GameObject Marcador(Transform pai, string nome, Vector2 posicao, int icone)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        go.transform.position = new Vector3(posicao.x, posicao.y, 0f);

        Texture2D textura = EditorGUIUtility.IconContent("sv_label_" + icone).image as Texture2D;
        if (textura != null)
            EditorGUIUtility.SetIconForObject(go, textura);

        return go;
    }

    static void CriarZona(Transform pai, string nome, Vector2 centro, Vector2 tamanho)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        go.transform.position = new Vector3(centro.x, centro.y, 0f);

        go.AddComponent<ZonaCamara>(); //adiciona o BoxCollider2D (RequireComponent)
        BoxCollider2D col = go.GetComponent<BoxCollider2D>();
        col.size = tamanho;
        col.isTrigger = true;
    }

    //preenche um campo [SerializeField] privado de um componente
    static void Definir(Component alvo, string campo, UnityEngine.Object valor)
    {
        SerializedObject so = new SerializedObject(alvo);
        SerializedProperty p = so.FindProperty(campo);

        if (p == null)
        {
            Debug.LogWarning("Blockout: campo '" + campo + "' não encontrado em " + alvo.GetType().Name);
            return;
        }

        p.objectReferenceValue = valor;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    //sprite quadrado branco de 1x1 unidades, criado uma só vez em Assets/Blockout
    static Sprite ObterSpriteQuadrado()
    {
        const string pasta = "Assets/Blockout";
        const string caminho = pasta + "/Quadrado.png";

        Sprite existente = AssetDatabase.LoadAssetAtPath<Sprite>(caminho);
        if (existente != null) return existente;

        if (!AssetDatabase.IsValidFolder(pasta))
            AssetDatabase.CreateFolder("Assets", "Blockout");

        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] pixeis = new Color[16];
        for (int i = 0; i < pixeis.Length; i++) pixeis[i] = Color.white;
        tex.SetPixels(pixeis);
        File.WriteAllBytes(caminho, tex.EncodeToPNG());
        DestroyImmediate(tex);

        AssetDatabase.ImportAsset(caminho);

        TextureImporter importador = (TextureImporter)AssetImporter.GetAtPath(caminho);
        importador.textureType = TextureImporterType.Sprite;
        importador.spritePixelsPerUnit = 4f; //4 px = 1 unidade
        importador.filterMode = FilterMode.Point;
        importador.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(caminho);
    }

    //asset ItemData em Assets/Items (reutiliza se já existir)
    static ItemData ObterItem(string nome)
    {
        const string pasta = "Assets/Items";
        string caminho = pasta + "/" + nome + ".asset";

        ItemData existente = AssetDatabase.LoadAssetAtPath<ItemData>(caminho);
        if (existente != null) return existente;

        if (!AssetDatabase.IsValidFolder(pasta))
            AssetDatabase.CreateFolder("Assets", "Items");

        ItemData item = ScriptableObject.CreateInstance<ItemData>();
        item.nome = nome;
        AssetDatabase.CreateAsset(item, caminho);
        AssetDatabase.SaveAssets();

        return item;
    }
}