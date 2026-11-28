using UnityEngine;

public class SensorAtaqueInimigo : MonoBehaviour
{
    private InimigoIA inimigoIA;

    private void Awake()
    {
        // Busca o script InimigoIA no objeto pai
        inimigoIA = GetComponentInParent<InimigoIA>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && inimigoIA != null)
        {
            inimigoIA.DefinirJogadorNoAlcance(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && inimigoIA != null)
        {
            inimigoIA.DefinirJogadorNoAlcance(false);
        }
    }
}