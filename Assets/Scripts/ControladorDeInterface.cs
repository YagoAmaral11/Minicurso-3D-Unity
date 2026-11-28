using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControladorDeInterface : MonoBehaviour
{
    [SerializeField] RectTransform objetoBarraDeVidaRectTransform;
    [SerializeField] RectTransform barraVidaPersonagemRectTransform;
    [SerializeField] SistemaDeVida sistemaVidaJogador;
    [SerializeField] TextMeshProUGUI textoContadorMoedas;
    [SerializeField] TextMeshProUGUI textoContadorInimigosMortos;

    [SerializeField] DadosJogador dadosJogador;
    [SerializeField] GestorNivel gestorNivel;

    [SerializeField] float barraVidaVelocidadeAnimação;

    [SerializeField] GameObject GameOver;
    [SerializeField] CanvasGroup GameOverCG;
    [SerializeField] GameObject Victory;
    [SerializeField] CanvasGroup VictoryCG;
    [SerializeField] GameObject gui;

    private float barraVida_ultimaAtt;    
    private float barraVida_alvo;    
    
    void Update()
    {
        AtualizarBarraDeVida();
        AtualizarContadores();
    }


    private void AtualizarBarraDeVida()
    {
        float vidaAtual = CalcularAtualizaçãoVida();
        barraVida_alvo = vidaAtual;
        barraVida_ultimaAtt = Mathf.Lerp(barraVida_ultimaAtt, barraVida_alvo, barraVidaVelocidadeAnimação * Time.deltaTime);

        float porcentagemVida = Mathf.Clamp01(barraVida_ultimaAtt / CalcularVidaMaximaJogador());
        float larguraTotal = objetoBarraDeVidaRectTransform.rect.width;         
        float novoRight = Mathf.Lerp(-larguraTotal, 0f, porcentagemVida);        
        barraVidaPersonagemRectTransform.offsetMax = new Vector2(novoRight, barraVidaPersonagemRectTransform.offsetMax.y);
    }

    private void AtualizarContadores()
    {
        textoContadorInimigosMortos.text = $"{dadosJogador.InimigosMortos}/{gestorNivel.QuantiaInimigos}";
        textoContadorMoedas.text = $"{dadosJogador.MoedasColetadas}/{gestorNivel.QuantiaMoedas}";
    }


    public void ExibirGameOver()
    {
        gui.SetActive(false);
        GameOverCG.alpha = 0;
        GameOver.SetActive(true);
        StartCoroutine(ExibirCGCoroutine(GameOverCG));        
    }

    public void ExibirVitória()
    {
        gui.SetActive(false);
        VictoryCG.alpha = 0;
        Victory.SetActive(true);
        StartCoroutine(ExibirCGCoroutine(VictoryCG));
    }

    private IEnumerator ExibirCGCoroutine(CanvasGroup paraFadeIn)
    {
        while (paraFadeIn.alpha < 1)
        {
            paraFadeIn.alpha = Mathf.Clamp(paraFadeIn.alpha + Time.deltaTime * 0.3f, 0, 1);
            yield return null;
        }

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }


    private float CalcularAtualizaçãoVida() => sistemaVidaJogador.VidaAtual;
    private float CalcularVidaMaximaJogador() => sistemaVidaJogador.VidaMaxima;    
    
}
