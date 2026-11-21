using System.Linq;
using UnityEngine;

public class GestorNivel : MonoBehaviour
{
    public int QuantiaInimigos {  get; private set; }
    public int QuantiaMoedas { get; private set; }

    private GameObject jogador;
    private DadosJogador dadosJogador;
    private SistemaDeVida sistemaVidaJogador;

    private bool jaGameOver;
    private bool jaVitoria;

    private void Awake()
    {
        var coletaveis = FindObjectsByType<ItemColetavel>(FindObjectsSortMode.None);
        var moedas = coletaveis.Where(Item => Item.Tipo == ItemColetavel.TipoItem.Moeda);

        var inimigos = FindObjectsByType<GameObject>(FindObjectsSortMode.None).Where(Obj => Obj.CompareTag("Inimigo"));        

        QuantiaMoedas = moedas.Count();
        QuantiaInimigos = inimigos.Count();

        jogador = FindAnyObjectByType<MovimentacaoJogador>().gameObject;
        dadosJogador = jogador.GetComponent<DadosJogador>();
        sistemaVidaJogador = jogador.GetComponent<SistemaDeVida>();
    }

    private void FixedUpdate()
    {
        if (dadosJogador.MoedasColetadas == QuantiaMoedas && dadosJogador.InimigosMortos == QuantiaInimigos)
        {
            Vitoria();
        }

        if (sistemaVidaJogador.EstaMorto)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        if (jaGameOver)
            return;

        jaGameOver = true;
        Debug.Log("Game Over");
    }

    private void Vitoria()
    {
        if (jaVitoria) 
            return;

        jaVitoria = true;
        Debug.Log("Vitória");
    }

}
