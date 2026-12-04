using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.Events;

public class CustomerAI : MonoBehaviour
{
    [Header("Audio Related")]

    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip walkSound;
    [SerializeField] AudioClip monsterWalkingSound;

    [Header("Customer Related")]
    public NavMeshAgent agent;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float normalSpeed;
    [SerializeField] private float monsterSpeed;

    [Header("Sanity Related")]
    public GameObject sanityDrainAura;
    public GameObject sanityDrainAnnoyingAura;
    public GameObject player; 
    public SanityManager sanityManager;
    public MasterNode master;

    [Header("Event Related")]
    private UnityAction turnToMonster;
    private UnityAction returnToNormal;
    [SerializeField] private UnityEvent onMonsterState;
    public bool fallowing;
    public GameObject killArea;
    public SkinnedMeshRenderer body;
    public Mesh originalBody;
    public Material originalTexture;
    public Mesh monsterBody;
    public Material monsterTexture;
    int isMovingHash = Animator.StringToHash("isMoving");
    public Animator animator;
    public state currentState { get; private set; }
    public state previousState {  get; private set; }
    public enum state
    {
        none,
        init,
        enteringStore,
        wanderStore,
        waitAtCounter,
        fallowPlayer,
        exitStore
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.SetBool(isMovingHash, true);
        originalBody = body.sharedMesh;
        originalTexture = body.sharedMaterial;
        turnToMonster += TurnIntoMonster;
        returnToNormal += ReturnToNormal;
        killArea.SetActive(false);
        master = GameObject.FindGameObjectWithTag("NodeMaster").GetComponent<MasterNode>();
        player = GameObject.FindGameObjectWithTag("Player");
        sanityManager = player.GetComponent<SanityManager>();
        sanityManager.lowestSanity.AddListener(turnToMonster);
        sanityManager.lowerSanity.AddListener(returnToNormal);
        sanityManager.lowSanity.AddListener(returnToNormal);
        sanityManager.highSanity.AddListener(returnToNormal); 
        sanityDrainAnnoyingAura.SetActive(false);
        fallowing = false;
        Setstate(state.init);

        audioSource.clip = walkSound;
    }
    public void Setstate(state newstate)
    {
        if(newstate == currentState)
        {
            return;
        }
        previousState = currentState;
        currentState = newstate;
        OnStateChange(currentState);
    }
    public void OnStateChange(state newState)
    {
        if (agent.isStopped) SetCanMove(true);
        Debug.Log(currentState);
        switch(newState)
        {
            case state.init:
                {
                    Setstate(state.enteringStore); break;
                }
            case state.enteringStore:
                {
                    agent.SetDestination(master.enteredStoreNode.transform.position); break;
                }
            case state.waitAtCounter:
                {
                    sanityDrainAnnoyingAura.SetActive(true);
                    agent.SetDestination(master.counterNode.transform.position); break;
                }
            case state.exitStore:
                {
                    animator.SetBool(isMovingHash, true);
                    agent.SetDestination(master.spawnNode.transform.position); break;
                }
            case state.wanderStore:
                {
                    StartCoroutine(WanderStore());break;
                }
            case state.fallowPlayer:
                {
                    animator.SetBool(isMovingHash, true);
                    fallowing = true;
                    killArea.SetActive(true);break;
                }
        }
    }
    public void Leave()
    {
        Setstate(state.exitStore);
    }
    public void TurnIntoMonster()
    {
        audioSource.clip = monsterWalkingSound;
        onMonsterState?.Invoke();
        body.sharedMaterial = monsterTexture;
        body.sharedMesh = monsterBody;
        Setstate(state.fallowPlayer);
    }
    public void ReturnToNormal()
    {
        if(currentState == state.fallowPlayer)
        {
            body.sharedMaterial = originalTexture;
            body.sharedMesh = originalBody;
            audioSource.clip = walkSound;
            Setstate(previousState);
            fallowing = false;
            killArea.SetActive(false);
            audioSource.clip = walkSound;
        }
    }

    public IEnumerator Decide()
    {
        agent.destination = agent.gameObject.transform.position;
        yield return new WaitForSeconds(Random.Range(0.1f,2));
        int choice = Random.Range(1, 3);
        if (choice <= 1)
        {
            Setstate(state.waitAtCounter);
        }
        if (choice > 1)
        {
            Setstate(state.wanderStore);
        }

    }
    public IEnumerator WanderStore()
    {
        agent.destination = master.shelfANode.transform.position;
        yield return new WaitForSeconds(5);
        agent.destination = master.shelfBNode.transform.position;
        yield return new WaitForSeconds(7);
        Setstate(state.waitAtCounter);
    }

    public void SetCanMove(bool canMove)
    {
        agent.isStopped = !canMove;
        if (!canMove)
        {
            audioSource.Stop();
        }
    }

    private bool isMoving;

    // Update is called once per frame
    void Update()
    {
        if (fallowing == true)
        {
            agent.SetDestination(player.transform.position);
        }

        HandleAudio();

        if (agent.velocity.sqrMagnitude > 0.1f)
        {
            if (isMoving) return;
            animator.SetBool(isMovingHash, true);
            isMoving = true;
        }
        else
        {
            if (!isMoving) return;
            animator.SetBool(isMovingHash, false);
            isMoving = false;
        }
    }
    private void HandleAudio()
    {
        if (agent.velocity.sqrMagnitude > 0.1f && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (agent.velocity.sqrMagnitude < 0.1f && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
