using UnityEngine;

/*
Qualquer coisa que possa levar dano: jogador, inimigos, projéteis, boss...
*/
public interface IDanificavel
{
    void ReceberDano(int dano);
}
