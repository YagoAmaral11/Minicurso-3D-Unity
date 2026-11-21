using UnityEngine;

public class SensorDeteccaoInimigo : MonoBehaviour
{
    [SerializeField] private InimigoIA inimigo;

    private void Awake()
    {
        if (inimigo != null) return;

        // 1. Tenta achar no pai (caso seja a esfera circular filha do Inimigo)
        inimigo = GetComponentInParent<InimigoIA>();

        // 2. Se não achou, tenta achar nos irmãos (caso seja a Sala fixa)
        if (inimigo == null && transform.parent != null)
        {
            inimigo = transform.parent.GetComponentInChildren<InimigoIA>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && inimigo != null)
        {
            inimigo.EntrarEmCombate(other.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && inimigo != null)
        {
            inimigo.SairDeCombate();
        }
    }
}