using UnityEngine;

public class CliqueQuiz2D : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 posicaoMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            RaycastHit2D hit = Physics2D.Raycast(posicaoMouse, Vector2.zero);

            if (hit.collider != null)
            {
                if (hit.collider.CompareTag("correta"))
                {
                    Debug.Log("Resposta correta!");
                }
                else if (hit.collider.CompareTag("errada"))
                {
                    Debug.Log("Resposta errada!");
                }
            }
        }
    }
}