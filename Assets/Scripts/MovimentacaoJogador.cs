using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimentacaoJogador : MonoBehaviour
{
    private InputAction inputAndar;
    private InputAction inputPular;
    private InputAction inputCorrer;
    [SerializeField] private CharacterController controller;    
    [SerializeField] private CinemachineOrbitalFollow cameraOrbitalFollow;
    [SerializeField] private Animator anim;

    [SerializeField] private float rapidezMovimentoBase;
    [SerializeField] private float rapidezCorridaMultiplicador;
    [SerializeField] private float fatorSuavização;
    [SerializeField] private float gravidade;
    [SerializeField] private float distMaxChao;
    [SerializeField] private float velocidadeTerminal;
    [SerializeField] private float velocidadeQuedaRampa;
    [SerializeField] private float suavizaçãoRotaçãoPersonagem;
    [SerializeField] private float jumpBufferingTempo;
    [SerializeField] private float coyoteTime;
    [SerializeField] private float forçaPulo;
    [SerializeField] private float multiplicadorPuloCurto;

    private Vector3 velocidadeMovimento = new();
    private Vector3 smoothDampVelocidade = new();
    private float velocidadeVertical;
    private float coyoteTimeAtual;
    private float jumpBufferingAtual;
    private bool jaPulou;
    private bool puloCurto;

    private void Awake()
    {
        inputAndar = InputSystem.actions["Move"];
        inputCorrer = InputSystem.actions["Sprint"];
        inputPular = InputSystem.actions["Jump"];
    }
    
    void Update()
    {
        Vector2 inputMovemento = inputAndar.ReadValue<Vector2>();

        Quaternion rotacaoCam = Quaternion.Euler(0f, cameraOrbitalFollow.HorizontalAxis.Value, 0f);

        Vector3 frenteCam = rotacaoCam * Vector3.forward;
        Vector3 direitaCam = rotacaoCam * Vector3.right;

        Vector3 dirMovimento = direitaCam * inputMovemento.x + frenteCam * inputMovemento.y;
        dirMovimento.Normalize();

        float rapidezMovimento = inputCorrer.IsPressed() ? rapidezMovimentoBase * rapidezCorridaMultiplicador : rapidezMovimentoBase;

        velocidadeMovimento = Vector3.SmoothDamp(velocidadeMovimento, dirMovimento, ref smoothDampVelocidade, fatorSuavização);        

        bool noChao = false;
        RaycastHit? raycastHit = GroundCheck();
        if (raycastHit.HasValue)
        {
            noChao = true;
        }            

        float anguloNormal = noChao ? Vector3.Angle(Vector3.up, raycastHit.Value.normal) : 0f;
        bool rampaMuitoIngreme = noChao && anguloNormal > controller.slopeLimit;        

        if (noChao)
        {
            jaPulou = false;
            coyoteTimeAtual = coyoteTime;
            puloCurto = false;

            if (!rampaMuitoIngreme)
            {
                velocidadeVertical = 0;
            }
            else
            {
                float intensidadeQueda = Mathf.InverseLerp(controller.slopeLimit, 90f, anguloNormal);
                velocidadeVertical = -Mathf.Lerp(0f, velocidadeQuedaRampa, intensidadeQueda);
            }
        }        
        else
        {
            velocidadeVertical += -gravidade * Time.deltaTime;

            if (velocidadeVertical > 0)
            {
                if (inputPular.WasReleasedThisFrame())
                {
                    puloCurto = true;
                }

                if (jaPulou && puloCurto)
                {
                    velocidadeVertical += -gravidade * multiplicadorPuloCurto * Time.deltaTime;
                }
            }
            
            coyoteTimeAtual = Mathf.Clamp(coyoteTimeAtual - Time.deltaTime, 0, coyoteTime);
        }

        if (inputPular.WasPressedThisFrame())
        {
            jumpBufferingAtual = jumpBufferingTempo;
        }
        else
        {
            jumpBufferingAtual = Mathf.Clamp(jumpBufferingAtual - Time.deltaTime, 0, jumpBufferingTempo);
        }

        if (!jaPulou && (jumpBufferingAtual > 0) && (coyoteTimeAtual > 0))
        {
            jaPulou = true;
            velocidadeVertical = forçaPulo;
            jumpBufferingAtual = 0;            
        }

        velocidadeVertical = Mathf.Clamp(velocidadeVertical, -velocidadeTerminal, velocidadeTerminal + forçaPulo);

        Quaternion rotGroundSnapping = noChao && !rampaMuitoIngreme ? Quaternion.FromToRotation(Vector3.up, raycastHit.Value.normal) : Quaternion.identity;
        Vector3 velocidadePlanarRotada = rotGroundSnapping * velocidadeMovimento;
        Vector3 velocidadeFinal = velocidadePlanarRotada * rapidezMovimento + Vector3.up * velocidadeVertical;

        if (dirMovimento.magnitude > 0)
        {
            Vector3 dirMovimentoSemVertical = dirMovimento;
            dirMovimentoSemVertical.y = 0;

            Quaternion rotacaoPersonagem = Quaternion.LookRotation(dirMovimento, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoPersonagem, suavizaçãoRotaçãoPersonagem * Time.deltaTime);
        }        

        controller.Move(velocidadeFinal * Time.deltaTime);

        anim.SetFloat("VelH", velocidadeMovimento.magnitude, 0.1f, Time.deltaTime);
        anim.SetFloat("VelV", velocidadeVertical, 0.1f, Time.deltaTime);
        anim.SetBool("NoChao", noChao);
    }

    private RaycastHit? GroundCheck()
    {
        var tamanhoHitboxPe = new Vector3(controller.bounds.size.x, 5e-3f, controller.bounds.size.z);
        Vector3 controllerCenter = controller.bounds.center;
        float controllerSize = controller.bounds.size.y;
        float maxCheckDistance = controller.skinWidth + distMaxChao;

        if (Physics.BoxCast(controllerCenter, tamanhoHitboxPe / 2, Vector3.down, out RaycastHit hitInfo, Quaternion.identity, controllerSize / 2 + maxCheckDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return hitInfo;
        else
            return null;
    }

}
