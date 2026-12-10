using UnityEngine;
using UnityEngine.UI;

/*
Mostra corações e peluches. Só ouve os eventos do PlayerHealth (o PlayerHealth não conhece a UI).
O peluche ativo fica no último slot visível; os que já morreram desaparecem da direita para a esquerda.
*/
public class HudVidas : MonoBehaviour
{
    [SerializeField] private PlayerHealth vida;
    [SerializeField] private Image[] coracoesUI;
    [SerializeField] private Image[] slotsPeluches;

    void OnEnable()
    {
        if (vida == null) 
            return;

        vida.OnCoracoesMudaram += AtualizarCoracoes;
        vida.OnEquipaMudou += AtualizarPeluches;

        vida.ReemitirEstado();
    }

    void OnDisable()
    {
        if (vida == null) 
            return;

        vida.OnCoracoesMudaram -= AtualizarCoracoes;
        vida.OnEquipaMudou -= AtualizarPeluches;
    }

    void AtualizarCoracoes(int atuais, int maximo)
    {
        for (int i = 0; i < coracoesUI.Length; i++)
        {
            if (coracoesUI[i] != null)
                coracoesUI[i].gameObject.SetActive(i < atuais);
        }
    }

    void AtualizarPeluches(Peluche[] equipa, int idxAtivo)
    {
        int n = equipa.Length;

        for (int s = 0; s < slotsPeluches.Length; s++)
        {
            Image slot = slotsPeluches[s];
            if (slot == null) 
                continue;

            int k = n - 1 - s; //posição deste slot na ordem de jogo
            bool existe = k >= 0 && k < n;
            bool visivel = existe && k >= idxAtivo;

            slot.gameObject.SetActive(visivel);

            if (!visivel)
                continue;

            Sprite sp = equipa[k].sprite;
            slot.sprite = sp;
            slot.preserveAspect = true;

            bool ehAtivo = (k == idxAtivo);
            slot.color = ehAtivo ? corAtivo : corInativo;

            AplicarProporcao(slot, sp, ehAtivo);
        }
    }

    // Author: Claude AI
    private float tamanhoBaseSlot = 28f; // referência base em pixels UI
    private float escalaMinima = 0.7f;
    private float escalaMaxima = 0.7f;
    private float multiplicadorAtivo = 0.85f;
    private float multiplicadorInativo = 0.85f;
    private Color corAtivo = Color.white;
    private Color corInativo = new Color(0.6f, 0.55f, 0.65f, 0.85f);

    private void AplicarProporcao(Image slot, Sprite sp, bool ehAtivo)
    {
        if (sp == null)
            return;

        float w = Mathf.Max(1f, sp.rect.width);
        float h = Mathf.Max(1f, sp.rect.height);
        float maiorLado = Mathf.Max(w, h);

        // Proporção controlada em relação ao tamanho original do sprite
        float proporcao = Mathf.Clamp(maiorLado / Mathf.Max(1f, tamanhoBaseSlot), escalaMinima, escalaMaxima);
        float destaque = ehAtivo ? multiplicadorAtivo : multiplicadorInativo;

        float largura = w * proporcao;
        float altura = h * proporcao;

        slot.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, largura);
        slot.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, altura);
        slot.rectTransform.localScale = Vector3.one * destaque;
    }
}
