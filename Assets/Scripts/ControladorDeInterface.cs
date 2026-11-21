using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControladorDeInterface : MonoBehaviour
{
    [SerializeField] RectTransform objetoBarraDeVidaRectTransform;
    [SerializeField] RectTransform barraVidaPersonagemRectTransform;
    
    [SerializeField] float barraVidaVelocidadeAnimação;

    private float barraVida_ultimaAtt;    
    private float barraVida_alvo;    
    
    void Update()
    {
        AtualizarBarraDeVida();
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

    private float CalcularAtualizaçãoVida()
    {        
        // Puxar do Script de vida a vida do personagem
        return 0;
    }

    private float CalcularVidaMaximaJogador()
    {
        // Puxar do Script de vida a vida máxima do personagem
        return 0;
    }
    

}
