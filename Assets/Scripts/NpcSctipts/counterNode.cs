using UnityEngine;
using UnityEngine.Events;

public class counterNode : MonoBehaviour
{
    public UnityEvent onCounterState;
    private UnityAction addCustomerTask;
    public TaskManager taskManager;
    [SerializeField] private TasksEvent tasksEvent;
    [SerializeField] private AudioSource registerSource;
    [SerializeField] private AudioClip checkoutClip;
    private Animator animator;
    private GameObject customer;
    int isMovingHash = Animator.StringToHash("isMoving");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Customer"))
        {
            CustomerAI customerAi = other.GetComponent<CustomerAI>();
            if (customerAi.currentState == CustomerAI.state.waitAtCounter)
            {
                //animator = other.GetComponentInChildren<Animator>();
                //animator.SetBool(isMovingHash, false);
                Debug.Log("entered");
                if (other.gameObject.GetComponentInChildren<Task>())
                {
                    Task task = other.gameObject.GetComponentInChildren<Task>();
                    tasksEvent.AddTask(task);
                    customerAi.SetCanMove(false);
                    task.OnTaskCompleted.AddListener(PlaySound);
                    //taskManager.AddTask(task);
                }
                /*
                customer = other.gameObject;
                addCustomerTask += GetCustoerTask;
                onCounterState.AddListener(addCustomerTask);
                onCounterState.Invoke();
                */
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        
    }

    public void GetCustoerTask()
    {
        Debug.Log("Called get task");
        taskManager.AddTask(customer.GetComponent<Task>());
    }

    public void PlaySound(Task task)
    {
        registerSource.PlayOneShot(checkoutClip);
        task.OnTaskCompleted.RemoveListener(PlaySound);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
