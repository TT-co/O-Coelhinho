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

    void AtualizarPeluches(Peluche[] equipa, int indiceAtivo)
    {
        Debug.Log("estou aqui");
        int n = equipa.Length;

        for (int s = 0; s < slotsPeluches.Length; s++)
        {
            Image slot = slotsPeluches[s];
            if (slot == null) 
                continue;

            int k = n - 1 - s; //posição deste slot na ordem de jogo
            bool existe = k >= 0 && k < n;

            slot.gameObject.SetActive(existe && k >= indiceAtivo);

            if (existe)
                slot.sprite = equipa[k].sprite;
        }
    }
}
