using UnityEngine;

public class MinigameBase : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            EndMingame();
        }
    }

    public virtual void StartMinigame()
    {

    }

    public virtual void EndMingame()
    {

    }
}
