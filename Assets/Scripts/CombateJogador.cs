using UnityEngine;
using UnityEngine.InputSystem;

public class CombateJogador : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Animator anim;
    [SerializeField] private ArmaDano arma;

    [Header("Nomes das Actions (Input System)")]
    [SerializeField] private string actionAtaque1 = "Attack";
    [SerializeField] private string actionAtaque2 = "Attack2";

    [Header("Configurações dos Golpes")]
    [SerializeField] private bool apenasNoChao = true; // Evita travar flutuando no ar
    [SerializeField] private float duracaoAtaque1 = 0.6f;
    [SerializeField] private float duracaoAtaque2 = 1.0f;

    private InputAction inputAtaque1;
    private InputAction inputAtaque2;

    private MovimentacaoJogador movimentacao;
    private SistemaDeVida vida;

    private bool estaAtacando;

    private void Awake()
    {
        movimentacao = GetComponent<MovimentacaoJogador>();
        vida = GetComponent<SistemaDeVida>();

        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (arma == null)
            arma = GetComponentInChildren<ArmaDano>();

        inputAtaque1 = InputSystem.actions.FindAction(actionAtaque1);
        inputAtaque2 = InputSystem.actions.FindAction(actionAtaque2);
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

    private void Update()
    {
        if (vida != null && vida.EstaMorto) return;
        if (estaAtacando) return; // Agora quem libera é o Animation Event

        if (apenasNoChao && anim != null && !anim.GetBool("NoChao"))
            return;

        if (inputAtaque1 != null && inputAtaque1.WasPressedThisFrame())
        {
            ExecutarAtaque(0);
        }
        else if (inputAtaque2 != null && inputAtaque2.WasPressedThisFrame())
        {
            ExecutarAtaque(1);
        }
    }

    private void ExecutarAtaque(int indiceAtaque)
    {
        estaAtacando = true;

        if (movimentacao != null)
            movimentacao.enabled = false;

        if (anim != null)
        {
            anim.SetFloat("VelH", 0f);
            anim.SetInteger("Ataque", indiceAtaque);
            anim.SetTrigger("Atacando");
        }
    }

    private void AoReceberDano()
    {
        // Garante que o jogador não fique travado se levar dano no meio de um golpe
        if (estaAtacando)
            FinalizarAtaque();

        if (anim != null && !vida.EstaMorto)
            anim.SetTrigger("Dano");
    }

    // Chamado automaticamente ao fim do tempo (ou por Animation Event, se preferir)
    public void FinalizarAtaque()
    {
        estaAtacando = false;
        DesativarArma();

        // Só libera o movimento novamente se o jogador não tiver morrido durante o golpe
        if (movimentacao != null && (vida == null || !vida.EstaMorto))
            movimentacao.enabled = true;
    }

    public void AtivarArma()
    {
        if (vida != null && vida.EstaMorto) return;
        if (arma != null) arma.AtivarHitbox();
    }

    public void DesativarArma()
    {
        if (arma != null) arma.DesativarHitbox();
    }

    private void AoMorrer()
    {
        estaAtacando = false;
        DesativarArma();

        if (movimentacao != null)
            movimentacao.enabled = false;

        if (anim != null)
        {
            anim.SetFloat("VelH", 0f);
            anim.SetTrigger("Morrer");
        }
    }
}