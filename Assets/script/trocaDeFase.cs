using UnityEngine;

public class trocaDeFase : MonoBehaviour
{
    public Transform[] telas;

    private int telaAtual = 0;

    private bool esperandoResposta = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (esperandoResposta)
            {
                return;
            }


            telaAtual++;

            if (telaAtual >= telas.Length)
                telaAtual = telas.Length - 1;


            transform.position = telas[telaAtual].position;


            if (telas[telaAtual].CompareTag("pergunta"))
            {
                esperandoResposta = true;
            }
        }


       
          DetectarClique();
        
    }


    void DetectarClique()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos =
                Camera.main.ScreenToWorldPoint(Input.mousePosition);


            RaycastHit2D hit =
                Physics2D.Raycast(mousePos, Vector2.zero);


            if(hit.collider != null)
            {

                if(hit.collider.CompareTag("correta"))
                {
                    Acertou();
                }


                else if(hit.collider.CompareTag("errada"))
                {
                    Errou();
                }

                else if (hit.collider.CompareTag("retorno"))
                {
                        retorno();
                }

            }
        }
    }


    void Acertou()
    {
        if (esperandoResposta)
        {

           

            telaAtual = 7;

            transform.position = telas[telaAtual].position;

 
        }
    }


    void Errou()
    {
        if (esperandoResposta)
        {



            telaAtual = 6;

            transform.position = telas[telaAtual].position;


        }
    }
        void retorno()
        {
            if (esperandoResposta)
            {

                esperandoResposta = false;

                telaAtual = 3;

                transform.position = telas[telaAtual].position;


            }
        }
    
}