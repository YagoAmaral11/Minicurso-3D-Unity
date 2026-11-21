using UnityEngine;

public class ZonaSalaInimigo : MonoBehaviour
{
    [SerializeField] private InimigoIA inimigo;

    private void Awake()
    {
        // Se não arrastar no Inspector, busca automaticamente o InimigoIA irmão dentro do objeto pai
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