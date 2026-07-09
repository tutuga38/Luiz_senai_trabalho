using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool correto;

    void Start()
    {

    }

    // Update is called once per frame
    void Correto()
    {
        correto = true;
    }
    void Errado()
    {
        correto = false;
    }
}