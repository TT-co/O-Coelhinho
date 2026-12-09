using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Gera, com blocos, o "Nível 2: Setor Industrial, Pressão e Provas Mortais":
/// 1) Início + Máquina de Ponto, 2) Sala de Pressão/Válvulas/Mini Coelhos,
/// 3) Sala de Lasers + Caixas, 4) Plataforma Destruída + Quadro,
/// 5) Caminho das Duas Portas (3 Salas + Poema) e Saída.
/// Menu: Jogo > Blockout > Nivel 2 - Industrial e Provas.
/// </summary>
public class BlockoutNivel2 : ScriptableWizard
{
    [Header("Medidas (lidas da cena; podes alterar)")]
    public float alturaJogador = 1.5f;
    public float alturaSalto = 3f;
    public float tamanhoCamara = 5f;
    public string layerChao = "Ground";

    static readonly Color corChao = new Color(0.22f, 0.25f, 0.30f);
    static readonly Color corLimite = new Color(0.14f, 0.16f, 0.20f);
    static readonly Color corFundo = new Color(0.11f, 0.14f, 0.18f);
    static readonly Color corMaquina = new Color(0.76f, 0.64f, 0.54f);
    static readonly Color corItem = new Color(0.95f, 0.65f, 0.25f);
    static readonly Color corMecanismo = new Color(0.35f, 0.55f, 0.70f);
    static readonly Color corValvula = new Color(0.60f, 0.46f, 0.47f);
    static readonly Color corCoelho = new Color(0.76f, 0.84f, 0.90f);
    static readonly Color corCaixa = new Color(0.55f, 0.40f, 0.25f);
    static readonly Color corLaser = new Color(0.90f, 0.25f, 0.30f, 0.65f);
    static readonly Color corQuadro = new Color(0.51f, 0.38f, 0.44f);
    static readonly Color corPorta = new Color(0.31f, 0.29f, 0.37f);
    static readonly Color corSaida = new Color(0.96f, 0.84f, 0.74f);

    [MenuItem("Jogo/Blockout/Nivel 2 - Industrial e Provas")]
    static void Abrir()
    {
        BlockoutNivel2 w = DisplayWizard<BlockoutNivel2>("Blockout: Nível 2", "Gerar");
        w.LerDaCena();
    }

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
            Debug.LogWarning("Blockout Nível 2: a layer '" + layerChao + "' não existe. Os blocos ficam na layer Default.");
            layer = 0;
        }

        Sprite quadrado = ObterSpriteQuadrado();
        ItemData chaveInglesa = ObterItem("ChaveInglesa");

        float hp = Mathf.Max(0.5f, alturaJogador);
        float saltoReal = Mathf.Max(hp * 0.8f, alturaSalto);
        float saltoUtil = Mathf.Min(saltoReal, hp * 2.5f);
        float c = tamanhoCamara;
        float alturaZona = 2f * c;
        float centroY = c - 1f;

        GameObject raiz = new GameObject("BLOCKOUT_Nivel2");
        Undo.RegisterCreatedObjectUndo(raiz, "Blockout Nível 2");
        Transform r = raiz.transform;

        float xAtual = 0f;

        // ---------------- 1. INÍCIO E CHECKPOINT ----------------
        float inicioComp = 14f;
        CriarSecaoChao(r, "01_Inicio", xAtual, inicioComp, corChao, corLimite, corFundo, quadrado, layer);
        CriarZona(r, "ZONA_CAMARA_01_Inicio", xAtual + inicioComp / 2f, centroY, inicioComp, alturaZona);

        Marcador(r, "SPAWN_Nivel2", new Vector2(xAtual + 2f, 0.2f), 3);
        CriarMaquinaPonto(r, "MAQUINA_PONTO_01_Inicio", new Vector2(xAtual + 7f, 0.8f), quadrado);

        xAtual += inicioComp;

        // ---------------- 2. SALA DE PRESSÃO, VÁLVULAS E MINI COELHOS ----------------
        float pressaoComp = 32f;
        CriarSecaoChao(r, "02_SalaPressao", xAtual, pressaoComp, corChao, corLimite, corFundo, quadrado, layer);
        CriarZona(r, "ZONA_CAMARA_02_Pressao", xAtual + pressaoComp / 2f, centroY, pressaoComp, alturaZona);

        GameObject objChave = Bloco(r, "CHAVE_INGLESA (item)", new Vector2(xAtual + 4f, 0.35f), new Vector2(0.8f, 0.4f), corItem, quadrado, 5, false, 0);
        objChave.AddComponent<BoxCollider2D>().isTrigger = true;
        ItemColetavel coletavel = objChave.AddComponent<ItemColetavel>();
        Definir(coletavel, "item", chaveInglesa);

        BlocoTrigger(r, "PAINEL_ELETRICO", new Vector2(xAtual + 9f, 1.0f), new Vector2(1.2f, 1.8f), corMecanismo, quadrado, 2);
        BlocoTrigger(r, "PISTA_PRESSAO (poema/dica)", new Vector2(xAtual + 13.5f, 1.4f), new Vector2(1.4f, 1.2f), corQuadro, quadrado, 2);

        BlocoTrigger(r, "VALVULA_1 (3 posicoes, ~1.5s)", new Vector2(xAtual + 18f, 1.0f), new Vector2(1.2f, 1.4f), corValvula, quadrado, 2);
        BlocoTrigger(r, "VALVULA_2 (3 posicoes, ~1.5s)", new Vector2(xAtual + 22f, 1.0f), new Vector2(1.2f, 1.4f), corValvula, quadrado, 2);
        BlocoTrigger(r, "BOMBA_PRESSAO", new Vector2(xAtual + 26f, 1.0f), new Vector2(1.5f, 1.5f), corMecanismo, quadrado, 2);

        Bloco(r, "PORTA_PRESSAO (abre na zona verde)", new Vector2(xAtual + pressaoComp - 1.2f, hp * 1.1f), new Vector2(0.8f, hp * 2.2f), corPorta, quadrado, 3, true, layer);

        Marcador(r, "GRELHA_MINI_COELHOS (1 a cada ~10s, max 3)", new Vector2(xAtual + 20f, 4.5f), 0);
        Bloco(r, "MINI_COELHO_Exemplo", new Vector2(xAtual + 20f, 0.5f), new Vector2(0.9f, 0.8f), corCoelho, quadrado, 4, false, 0);

        xAtual += pressaoComp;

        // ---------------- 3. SALA DE LASERS + CAIXAS ----------------
        float lasersComp = 28f;
        CriarSecaoChao(r, "03_SalaLasersCaixas", xAtual, lasersComp, corChao, corLimite, corFundo, quadrado, layer);
        CriarZona(r, "ZONA_CAMARA_03_Lasers", xAtual + lasersComp / 2f, centroY, lasersComp, alturaZona);

        float tamCaixa = Mathf.Max(1.0f, hp * 0.9f);
        Bloco(r, "CAIXA_Empurrar_1 (isPushing)", new Vector2(xAtual + 5f, tamCaixa / 2f), new Vector2(tamCaixa, tamCaixa), corCaixa, quadrado, 3, true, layer);
        Bloco(r, "CAIXA_Empurrar_2 (isPushing)", new Vector2(xAtual + 12f, tamCaixa / 2f), new Vector2(tamCaixa, tamCaixa), corCaixa, quadrado, 3, true, layer);

        BlocoTrigger(r, "SENSOR_Laser_1", new Vector2(xAtual + 9f, 0.15f), new Vector2(1.4f, 0.3f), corMecanismo, quadrado, 1);
        BlocoTrigger(r, "SENSOR_Laser_2", new Vector2(xAtual + 17f, 0.15f), new Vector2(1.4f, 0.3f), corMecanismo, quadrado, 1);

        BlocoTrigger(r, "LASER_1", new Vector2(xAtual + 15f, hp * 0.9f), new Vector2(0.35f, hp * 1.8f), corLaser, quadrado, 4);
        BlocoTrigger(r, "LASER_2", new Vector2(xAtual + 23f, hp * 0.9f), new Vector2(0.35f, hp * 1.8f), corLaser, quadrado, 4);

        xAtual += lasersComp;

        // ---------------- 4. PLATAFORMA DESTRUÍDA + QUADRO ----------------
        float quadroComp = 26f;
        float larguraVao = Mathf.Min(saltoUtil * 2.2f, 7.5f);
        float inicioVao = xAtual + 11f;
        float fimVao = inicioVao + larguraVao;

        // Chão antes e depois do vão (sem chão sob o vão para ser uma plataforma destruída)
        Bloco(r, "CHAO_04_A", new Vector2(xAtual + (inicioVao - xAtual) / 2f, -1f), new Vector2(inicioVao - xAtual, 2f), corChao, quadrado, 0, true, layer);
        Bloco(r, "CHAO_04_B", new Vector2(fimVao + (xAtual + quadroComp - fimVao) / 2f, -1f), new Vector2(xAtual + quadroComp - fimVao, 2f), corChao, quadrado, 0, true, layer);
        Bloco(r, "FUNDO_04_Quadro", new Vector2(xAtual + quadroComp / 2f, 5f), new Vector2(quadroComp, 10f), corFundo, quadrado, -10, false, 0);
        CriarZona(r, "ZONA_CAMARA_04_Quadro", xAtual + quadroComp / 2f, centroY, quadroComp, alturaZona);

        CriarMaquinaPonto(r, "MAQUINA_PONTO_04_Quadro", new Vector2(xAtual + 3f, 0.8f), quadrado);
        BlocoTrigger(r, "QUADRO_EstruturaCompleta (entrar)", new Vector2(xAtual + 7.5f, 2.2f), new Vector2(2.4f, 2.0f), corQuadro, quadrado, 2);

        // Peças da plataforma destruída (colisão ativa quando reconstruídas)
        int pecas = 3;
        float largPeca = larguraVao / pecas;
        for (int p = 0; p < pecas; p++)
        {
            Bloco(r, "PLATAFORMA_Reconstruir_" + (p + 1),
                new Vector2(inicioVao + largPeca * (p + 0.5f), -0.25f),
                new Vector2(largPeca - 0.1f, 0.5f), corCaixa, quadrado, 2, true, layer);
        }

        Marcador(r, "OBSTACULOS_Quadro (caixas/tabuas a remover)", new Vector2(xAtual + 7.5f, 3.8f), 2);

        xAtual += quadroComp;

        // ---------------- 5. CAMINHO DAS DUAS PORTAS (3 SALAS + POEMA) ----------------
        float compSala = 14f;
        float portasComp = 6f + compSala * 3f + 8f;

        Bloco(r, "CHAO_05_Portas", new Vector2(xAtual + portasComp / 2f, -1f), new Vector2(portasComp, 2f), corChao, quadrado, 0, true, layer);
        Bloco(r, "FUNDO_05_Portas", new Vector2(xAtual + portasComp / 2f, 5f), new Vector2(portasComp, 10f), corFundo, quadrado, -10, false, 0);
        Bloco(r, "LIMITE_Direito_Nivel2", new Vector2(xAtual + portasComp + 0.5f, 6f), new Vector2(1f, 14f), corLimite, quadrado, 0, true, layer);
        CriarZona(r, "ZONA_CAMARA_05_Portas", xAtual + portasComp / 2f, centroY, portasComp, alturaZona);

        CriarMaquinaPonto(r, "MAQUINA_PONTO_05_AntesPortas", new Vector2(xAtual + 3f, 0.8f), quadrado);

        float xSala = xAtual + 7f;
        for (int s = 1; s <= 3; s++)
        {
            BlocoTrigger(r, "SALA_" + s + "_POEMA_PAREDE", new Vector2(xSala + 2f, 1.5f), new Vector2(1.4f, 1.4f), corQuadro, quadrado, 2);
            BlocoTrigger(r, "SALA_" + s + "_PORTA_A", new Vector2(xSala + 7f, hp * 0.95f), new Vector2(hp * 1.2f, hp * 1.9f), corPorta, quadrado, 3);
            BlocoTrigger(r, "SALA_" + s + "_PORTA_B", new Vector2(xSala + 10.5f, hp * 0.95f), new Vector2(hp * 1.2f, hp * 1.9f), corPorta, quadrado, 3);

            if (s < 3)
                Bloco(r, "PAREDE_Divisoria_" + s, new Vector2(xSala + compSala - 0.3f, 5f), new Vector2(0.6f, 10f), corLimite, quadrado, 1, true, layer);

            xSala += compSala;
        }

        BlocoTrigger(r, "SAIDA_NIVEL_2", new Vector2(xSala + 2.5f, hp * 0.95f), new Vector2(1.6f, hp * 1.9f), corSaida, quadrado, 4);

        Selection.activeGameObject = raiz;
        Debug.Log("Blockout do Nível 2 gerado. Coloca o jogador em SPAWN_Nivel2 para testar.");
    }

    // ---------------- Ajudantes ----------------

    static void CriarSecaoChao(Transform pai, string nome, float xInicio, float comprimento,
                               Color corChao, Color corLimite, Color corFundo, Sprite sprite, int layer)
    {
        Bloco(pai, "CHAO_" + nome, new Vector2(xInicio + comprimento / 2f, -1f), new Vector2(comprimento, 2f), corChao, sprite, 0, true, layer);
        Bloco(pai, "LIMITE_Esq_" + nome, new Vector2(xInicio - 0.5f, 6f), new Vector2(1f, 14f), corLimite, sprite, 0, true, layer);
        Bloco(pai, "FUNDO_" + nome, new Vector2(xInicio + comprimento / 2f, 5f), new Vector2(comprimento, 10f), corFundo, sprite, -10, false, 0);
    }

    static void CriarMaquinaPonto(Transform pai, string nome, Vector2 pos, Sprite sprite)
    {
        GameObject m = Bloco(pai, nome, pos, new Vector2(0.9f, 1.6f), corMaquina, sprite, 2, false, 0);
        m.AddComponent<BoxCollider2D>().isTrigger = true;
        m.AddComponent<MaquinaPonto>();
    }

    static GameObject BlocoTrigger(Transform pai, string nome, Vector2 centro, Vector2 tamanho, Color cor, Sprite sprite, int ordem)
    {
        GameObject go = Bloco(pai, nome, centro, tamanho, cor, sprite, ordem, false, 0);
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        return go;
    }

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

    static void CriarZona(Transform pai, string nome, float centroX, float centroY, float largura, float altura)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        go.transform.position = new Vector3(centroX, centroY, 0f);

        go.AddComponent<ZonaCamara>();
        BoxCollider2D col = go.GetComponent<BoxCollider2D>();
        col.size = new Vector2(largura, altura);
        col.isTrigger = true;
    }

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
        importador.spritePixelsPerUnit = 4f;
        importador.filterMode = FilterMode.Point;
        importador.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(caminho);
    }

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