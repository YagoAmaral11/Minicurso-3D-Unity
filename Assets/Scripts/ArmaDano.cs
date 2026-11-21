using System.Collections.Generic;
using UnityEngine;

public class ArmaDano : MonoBehaviour
{
    [Header("Configuração de Dano")]
    [SerializeField] private float dano = 20f;
    [SerializeField] private string tagAlvo = "Player"; // Use "Enemy" na espada do jogador

    private Collider colisorArma;
    private HashSet<SistemaDeVida> alvosAtingidos = new HashSet<SistemaDeVida>();

    private void Awake()
    {
        colisorArma = GetComponent<Collider>();
        colisorArma.isTrigger = true;
        colisorArma.enabled = false; // Começa desligado para não dar dano parado
    }

    // Chame no início do movimento do golpe (via Animation Event)
    public void AtivarHitbox()
    {
        alvosAtingidos.Clear(); // Limpa a lista para permitir acertar no novo golpe
        colisorArma.enabled = true;
    }

    // Chame no final do movimento do golpe (via Animation Event)
    public void DesativarHitbox()
    {
        colisorArma.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(tagAlvo)) return;

        // Busca o SistemaDeVida no objeto atingido (ou no pai dele)
        SistemaDeVida vidaAlvo = other.GetComponentInParent<SistemaDeVida>();

        if (vidaAlvo != null && !alvosAtingidos.Contains(vidaAlvo))
        {
            alvosAtingidos.Add(vidaAlvo); // Marca como já atingido neste golpe
            vidaAlvo.ReceberDano(dano);
        }
    }
}