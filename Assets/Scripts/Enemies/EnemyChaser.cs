using UnityEngine;

public class EnemyChaser : EnemyBase
{
    protected override void ComportamentoEspecifico()
    {
        //1. move-se sempre em direção ao jogador
        MoverHorizontalmenteAte(jogador.position.x);

        //2. vira-se para o jogador
        VirarSpritePara(jogador.position.x);

        //3. dispara usando o EnemyAttack de forma contínua
        ataque.TentarAtacar(jogador);
    }
}