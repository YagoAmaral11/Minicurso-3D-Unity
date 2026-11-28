using UnityEngine;

public class EventosAnimacaoInimigo : MonoBehaviour
{
    private InimigoIA inimigoIA;

    private void Awake()
    {
        inimigoIA = GetComponentInParent<InimigoIA>();
    }

    public void EventoAtivarArma()
    {
        if (inimigoIA != null) inimigoIA.AtivarArma();
    }

    public void EventoDesativarArma()
    {
        if (inimigoIA != null) inimigoIA.DesativarArma();
    }

    public void EventoFinalizarAtaque()
    {
        if (inimigoIA != null) inimigoIA.FinalizarAtaque();
    }
}