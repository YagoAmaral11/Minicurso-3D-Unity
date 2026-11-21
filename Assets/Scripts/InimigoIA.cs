using UnityEngine;
using UnityEngine.AI;

public class InimigoIA : MonoBehaviour
{
    public enum EstadoInimigo { Parado, Perseguindo, Atacando }

    [Header("Referências")]
    [SerializeField] private Animator animator;

    [Header("Combate")]
    [SerializeField] private float velocidadeRotacao = 8f;
    [SerializeField] private float tempoEntreAtaques = 1.5f;

    private NavMeshAgent agent;
    private Transform jogador;
    private Vector3 posicaoInicial;

    private EstadoInimigo estadoAtual = EstadoInimigo.Parado;
    private bool jogadorNaSala;
    private bool jogadorNoAlcance;
    private float timerAtaque;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        posicaoInicial = transform.position;
    }

    private void Update()
    {
        if (!agent.isOnNavMesh) return;

        switch (estadoAtual)
        {
            case EstadoInimigo.Parado:
                agent.isStopped = false;
                agent.SetDestination(posicaoInicial);

                if (jogadorNaSala && jogador != null)
                    estadoAtual = EstadoInimigo.Perseguindo;
                break;

            case EstadoInimigo.Perseguindo:
                if (!jogadorNaSala || jogador == null)
                {
                    estadoAtual = EstadoInimigo.Parado;
                    return;
                }

                if (jogadorNoAlcance)
                {
                    estadoAtual = EstadoInimigo.Atacando;
                    return;
                }

                agent.isStopped = false;
                agent.SetDestination(jogador.position);
                break;

            case EstadoInimigo.Atacando:
                if (!jogadorNaSala || jogador == null)
                {
                    estadoAtual = EstadoInimigo.Parado;
                    return;
                }

                if (!jogadorNoAlcance)
                {
                    estadoAtual = EstadoInimigo.Perseguindo;
                    return;
                }

                agent.isStopped = true;
                OlharParaJogador();

                timerAtaque -= Time.deltaTime;
                if (timerAtaque <= 0f)
                {
                    ExecutarAtaque();
                    timerAtaque = tempoEntreAtaques;
                }
                break;
        }

        AtualizarAnimacoes();
    }

    // Chamado pela ZonaSala
    public void EntrarEmCombate(Transform alvo)
    {
        jogador = alvo;
        jogadorNaSala = true;
    }

    // Chamado pela ZonaSala
    public void SairDeCombate()
    {
        jogadorNaSala = false;
        jogadorNoAlcance = false;
    }

    // Chamado pelo SensorAtaqueInimigo
    public void DefinirJogadorNoAlcance(bool noAlcance)
    {
        jogadorNoAlcance = noAlcance;
    }

    private void OlharParaJogador()
    {
        Vector3 direcao = jogador.position - transform.position;
        direcao.y = 0f;

        if (direcao.sqrMagnitude > 0.001f)
        {
            Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, velocidadeRotacao * Time.deltaTime);
        }
    }

    private void ExecutarAtaque()
    {
        if (animator != null)
            animator.SetTrigger("Atacar");

        Debug.Log("Inimigo atacou!");
    }

    private void AtualizarAnimacoes()
    {
        if (animator == null) return;
        animator.SetFloat("Velocidade", agent.velocity.magnitude);
    }
}