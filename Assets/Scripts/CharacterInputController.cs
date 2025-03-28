using UnityEngine;

public class CharacterInputController : MonoBehaviour
{
    public bool InputMapToCircular = true;
    private float filteredForwardInput = 0f;
    private float filteredTurnInput = 0f;
    public float forwardInputFilter = 5f;
    public float turnInputFilter = 5f;
    public float forwardSpeedLimit = 5f;

    public float Forward
    {
        get;
        private set;
    }

    public float Turn
    {
        get;
        private set;
    }

    void Update()
    {

        //GetAxisRaw() so we can do filtering here instead of the InputManager
        float horizontal = Input.GetAxisRaw("Horizontal");// setup h variable as our horizontal input axis
        float vertical = Input.GetAxisRaw("Vertical"); // setup v variables as our vertical input axis

        if (InputMapToCircular)
        {
            // make coordinates circular
            // based on http://mathproofs.blogspot.com/2005/07/mapping-square-to-circle.html
            horizontal = horizontal * Mathf.Sqrt(1f - 0.5f * vertical * vertical);
            vertical = vertical * Mathf.Sqrt(1f - 0.5f * horizontal * horizontal);
        }

        // BEGIN ANALOG ON KEYBOARD DEMO CODE
        if (Input.GetKey(KeyCode.Q))
            horizontal = -0.5f;
        else if (Input.GetKey(KeyCode.E))
            horizontal = 0.5f;
        // END ANALOG ON KEYBOARD DEMO CODE  

        // do some filtering of our input as well as clamp to a speed limit
        filteredForwardInput = Mathf.Clamp(Mathf.Lerp(filteredForwardInput, vertical,
            Time.deltaTime * forwardInputFilter), -forwardSpeedLimit, forwardSpeedLimit);

        filteredTurnInput = Mathf.Lerp(filteredTurnInput, horizontal, Time.deltaTime * turnInputFilter);

        Forward = filteredForwardInput;
        Turn = filteredTurnInput;
    }
}
