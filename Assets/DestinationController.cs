using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DestinationController : MonoBehaviour
{
    public static DestinationController instance;
    public List<GameObject> mailboxes;
    public GameObject predictedMailbox;
    [SerializeField] TextMeshProUGUI deliveryUI;
    private GameObject currMailboxObj;
    private Animator anim;
    public GameObject successUI;
    public int mailboxesToDeliver = 5;
    private CanvasGroup canvasGroup;
    public int mailboxesDelivered = 0;
    private int currMailbox = -1;
    public GameObject winMusicObject;

    void Awake()
    {
        Time.timeScale = 1f;
        canvasGroup = successUI.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            Debug.LogError("CanvasGroup is null:", canvasGroup);
        }
        // Singleton pattern (optional but convenient)
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setNextWaypoint();
    }

    private void setNextWaypoint()
    {
        if (mailboxesDelivered >= mailboxesToDeliver)
        {
            winMusicObject.GetComponent<AudioHandler>().PlayWinMusic();
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;
            Time.timeScale = 0f;
        }
        else
        {
            if (mailboxes.Count == 0)
            {
                Debug.Log("no mailboxes set");
            }
            else
            {
                currMailbox = Random.Range(0, mailboxes.Count - 1);
                currMailboxObj = mailboxes[currMailbox];
                mailboxes.RemoveAt(currMailbox);
                predictedMailbox.transform.position = currMailboxObj.transform.position;
            }
        }
    }

    private void setMailboxAnimation()
    {
        anim = currMailboxObj.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (DeliveryController.instance && DeliveryController.instance.Delivered > mailboxesDelivered)
        {
            if (mailboxesDelivered < mailboxesToDeliver)
            {
                mailboxesDelivered += 1;
                deliveryUI.text = "Delivered: " + mailboxesDelivered + "/" + mailboxesToDeliver;
                setNextWaypoint();
            }
        }

    }

    public GameObject getCurrentMailbox()
    {
        return currMailboxObj;
    }
}
