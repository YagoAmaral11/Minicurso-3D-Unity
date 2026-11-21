using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    [SerializeField] TipoItem tipo;
    public TipoItem Tipo => tipo;

    [SerializeField] GameObject coração;
    [SerializeField] GameObject moeda;

    private void Awake()
    {
        switch (tipo) 
        {
            case TipoItem.Coração:
                moeda.SetActive(false);
                break;
            case TipoItem.Moeda:
                coração.SetActive(false);
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            ColetarItem(other.gameObject);
            this.gameObject.SetActive(false);
        }
    }

    private void ColetarItem(GameObject jogador)
    {
        switch (tipo)
        {
            case TipoItem.Coração:
                ColetarCoração(jogador);
                break;
            case TipoItem.Moeda:
                ColetarMoeda(jogador);                
                break;
        }
    }

    private void ColetarMoeda(GameObject jogador)
    {
        jogador.GetComponent<DadosJogador>().MoedasColetadas++;
    }

    private void ColetarCoração(GameObject jogador)
    {
        jogador.GetComponent<SistemaDeVida>().Curar(35f);
    }

    public enum TipoItem
    {
        Coração,
        Moeda
    }
}
