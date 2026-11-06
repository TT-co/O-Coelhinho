using UnityEngine;

public class EnemyChaser : EnemyBase
{
    protected override void ComportamentoEspecifico()
    {
        //1. move-se sempre em direção ao jogador
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(jogador.position.x, transform.position.y), velocidade * Time.deltaTime);

        //2. vira-se para o jogador
        VirarSpritePara(jogador.position);

        //3. dispara usando o EnemyAttack de forma contínua
        if (ataque != null)
            ataque.TentarAtacar();
    }
}