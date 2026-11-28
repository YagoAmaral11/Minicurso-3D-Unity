using System;
using UnityEngine;

public class SistemaDeVida : MonoBehaviour
{
    [SerializeField] private float vidaMaxima = 100f;

    public float VidaAtual { get; private set; }
    public float VidaMaxima => vidaMaxima;
    public float PorcentagemVida => vidaMaxima > 0f ? VidaAtual / vidaMaxima : 0f;
    public bool EstaMorto { get; private set; }
    
    public event Action<float, float> OnVidaAlterada;
    public event Action OnDanoRecebido;
    public event Action OnMorrer;

    private void Start()
    {
        VidaAtual = vidaMaxima;
        OnVidaAlterada?.Invoke(VidaAtual, vidaMaxima);
    }

    public void ReceberDano(float quantidade)
    {
        if (EstaMorto || quantidade <= 0f) return;

        VidaAtual = Mathf.Clamp(VidaAtual - quantidade, 0f, vidaMaxima);
        OnVidaAlterada?.Invoke(VidaAtual, vidaMaxima);

        if (VidaAtual <= 0f)
        {
            EstaMorto = true;
            OnMorrer?.Invoke();
        }
        else
        {
            OnDanoRecebido?.Invoke();
        }
    }

    public void Curar(float quantidade)
    {
        if (EstaMorto || quantidade <= 0f) return;

        VidaAtual = Mathf.Clamp(VidaAtual + quantidade, 0f, vidaMaxima);
        OnVidaAlterada?.Invoke(VidaAtual, vidaMaxima);
    }
}