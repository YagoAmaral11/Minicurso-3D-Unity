using UnityEngine;
using UnityEngine.AI;

public class InimigoIA : MonoBehaviour
{
    public enum EstadoInimigo { Parado, Patrulhando, Perseguindo, Atacando }

    [Header("Referências")]
    [SerializeField] private Animator animator;
    [SerializeField] private ArmaDano arma; // Arraste a espada/arma do inimigo aqui
    [SerializeField] DadosJogador dadosJogador;

    [Header("Patrulha Aleatória")]
    [SerializeField] private bool usarPatrulha = false; // Marque nos inimigos que patrulham
    [SerializeField] private float raioPatrulha = 6f;
    [SerializeField] private float tempoEsperaMin = 1.5f;
    [SerializeField] private float tempoEsperaMax = 3.5f;

    [Header("Combate")]
    [SerializeField] private int quantidadeAtaques = 3; // Ex: 0, 1, 2
    [SerializeField] private float velocidadeRotacao = 8f;
    [SerializeField] private float tempoEntreAtaques = 1.5f;

    private NavMeshAgent agent;
    private SistemaDeVida vida;
    private Collider colisorCorpo;
    private Transform jogador;
    private Vector3 posicaoInicial;

    private EstadoInimigo estadoAtual = EstadoInimigo.Parado;
    private bool jogadorDetectado;
    private bool jogadorNoAlcance;
    private float timerAtaque;
    private float timerEsperaPatrulha;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        vida = GetComponent<SistemaDeVida>();
        colisorCorpo = GetComponent<Collider>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (arma == null)
            arma = GetComponentInChildren<ArmaDano>();
    }

    private void OnEnable()
    {
        if (vida != null)
        {
            vida.OnDanoRecebido += AoReceberDano;
            vida.OnMorrer += AoMorrer;
        }
    }

    private void OnDisable()
    {
        if (vida != null)
        {
            vida.OnDanoRecebido -= AoReceberDano;
            vida.OnMorrer -= AoMorrer;
        }
    }

    private void Start()
    {
        posicaoInicial = transform.position;
        timerEsperaPatrulha = Random.Range(tempoEsperaMin, tempoEsperaMax);
    }

    private void Update()
    {
        if (vida != null && vida.EstaMorto) return;
        if (!agent.isOnNavMesh) return;

        switch (estadoAtual)
        {
            case EstadoInimigo.Parado:
                AtualizarEstadoParado();
                break;

            case EstadoInimigo.Patrulhando:
                AtualizarEstadoPatrulhando();
                break;

            case EstadoInimigo.Perseguindo:
                AtualizarEstadoPerseguindo();
                break;

            case EstadoInimigo.Atacando:
                AtualizarEstadoAtacando();
                break;
        }

        AtualizarAnimacoes();
    }

    private void AtualizarEstadoParado()
    {
        if (jogadorDetectado && jogador != null)
        {
            estadoAtual = EstadoInimigo.Perseguindo;
            return;
        }

        if (usarPatrulha)
        {
            // Fica parado esperando um tempo aleatório antes de andar de novo
            agent.isStopped = true;
            timerEsperaPatrulha -= Time.deltaTime;

            if (timerEsperaPatrulha <= 0f)
            {
                if (DefinirDestinoAleatorio())
                {
                    agent.isStopped = false;
                    estadoAtual = EstadoInimigo.Patrulhando;
                }
            }
        }
        else
        {
            // Inimigo fixo: volta para a posição inicial
            agent.isStopped = false;
            agent.SetDestination(posicaoInicial);
        }
    }

    private void AtualizarEstadoPatrulhando()
    {
        if (jogadorDetectado && jogador != null)
        {
            estadoAtual = EstadoInimigo.Perseguindo;
            return;
        }

        // Quando chega ao ponto aleatório, para e sorteia novo tempo de espera
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            timerEsperaPatrulha = Random.Range(tempoEsperaMin, tempoEsperaMax);
            estadoAtual = EstadoInimigo.Parado;
        }
    }

    private void AtualizarEstadoPerseguindo()
    {
        if (!jogadorDetectado || jogador == null)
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
    }

    private void AtualizarEstadoAtacando()
    {
        if (!jogadorDetectado || jogador == null)
        {
            FinalizarAtaque();
            estadoAtual = EstadoInimigo.Parado;
            return;
        }

        if (!jogadorNoAlcance)
        {
            FinalizarAtaque();
            estadoAtual = EstadoInimigo.Perseguindo;
            return;
        }

        agent.isStopped = true;
        OlharParaJogador();

        timerAtaque -= Time.deltaTime;
        if (timerAtaque <= 0f)
        {
            IniciarAtaqueAleatorio();
            timerAtaque = tempoEntreAtaques;
        }
    }

    private bool DefinirDestinoAleatorio()
    {
        // Sorteia um ponto aleatório ao redor da posição inicial e encaixa na NavMesh
        Vector3 pontoAleatorio = posicaoInicial + Random.insideUnitSphere * raioPatrulha;
        pontoAleatorio.y = transform.position.y;

        if (NavMesh.SamplePosition(pontoAleatorio, out NavMeshHit hit, raioPatrulha, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            return true;
        }

        return false;
    }

    private void IniciarAtaqueAleatorio()
    {
        if (animator == null || quantidadeAtaques <= 0) return;

        int ataqueSorteado = Random.Range(0, quantidadeAtaques);

        animator.SetInteger("Ataque", ataqueSorteado);
        animator.SetTrigger("Atacando"); // Era SetBool("Atacando", true)
    }

    // Pode ser chamado por Animation Event no final da animação de ataque
    public void FinalizarAtaque()
    {

        if (arma != null)
            arma.DesativarHitbox();
    }

    // Chamados pelos Animation Events no momento exato do golpe
    public void AtivarArma()
    {
        if (vida != null && vida.EstaMorto) return;
        if (arma != null) arma.AtivarHitbox();
    }

    public void DesativarArma()
    {
        if (arma != null) arma.DesativarHitbox();
    }

    public void EntrarEmCombate(Transform alvo)
    {
        jogador = alvo;
        jogadorDetectado = true;
    }

    public void SairDeCombate()
    {
        jogadorDetectado = false;
        jogadorNoAlcance = false;
    }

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

    private void AtualizarAnimacoes()
    {
        if (animator == null) return;
        animator.SetFloat("VelH", agent.velocity.magnitude);
    }

    private void AoReceberDano()
    {
        if (animator != null && !vida.EstaMorto)
            animator.SetTrigger("Dano");
    }

    private void AoMorrer()
    {
        FinalizarAtaque();
        agent.isStopped = true;
        agent.enabled = false;

        if (colisorCorpo != null)
            colisorCorpo.enabled = false;

        if (animator != null)
            animator.SetTrigger("Morrer");

        dadosJogador ??= FindAnyObjectByType<DadosJogador>();

        dadosJogador.InimigosMortos++;

        GameObject objetoParaDestruir = transform.parent != null ? transform.parent.gameObject : gameObject;
        Destroy(objetoParaDestruir, 3f);
    }
}