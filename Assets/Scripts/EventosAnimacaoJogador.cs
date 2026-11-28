using UnityEngine;

public class EventosAnimacaoJogador : MonoBehaviour
{
    private CombateJogador combate;

    private void Awake()
    {
        combate = GetComponentInParent<CombateJogador>();
    }

    // Adicione nos frames de início e fim do golpe nas animações de ataque
    public void EventoAtivarArma()
    {
        if (combate != null) combate.AtivarArma();
    }

    public void EventoDesativarArma()
    {
        if (combate != null) combate.DesativarArma();
    }

    public void EventoFinalizarAtaque()
    {
        if (combate != null) combate.FinalizarAtaque();
    }
}