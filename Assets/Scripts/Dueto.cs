using UnityEngine;
using UnityEngine.InputSystem;

//Cria os dois tabuleiros e controla a partida
public class Dueto : MonoBehaviour
{
    public Tema temaEsquerdo;
    public Tema temaDireito;

    Tabuleiro esquerdo, direito;

    bool Fim => esquerdo.Perdeu || direito.Perdeu;

    //Inicializando o sistema (chama uma única vez)
    void Start()
    {
        esquerdo = Criar("Esquerdo", 0, temaEsquerdo,
                         Key.A, Key.D, Key.S, Key.W);
        direito = Criar("Direito", 16, temaDireito,
                        Key.LeftArrow, Key.RightArrow, Key.DownArrow, Key.UpArrow);
    }

    //Utilizando a classe Tabuleiro e um método para gerar um objeto:
    Tabuleiro Criar(string nome, float x, Tema tema,
                    Key esq, Key dir, Key baixo, Key girar)
    {   
        //Criação de um objeto vazio na cena e seu possicionamento
        GameObject go = new GameObject(nome);
        go.transform.position = new Vector3(x, 0, 0);

        //Coloca o script Tabuleiro nele e define os controles
        Tabuleiro t = go.AddComponent<Tabuleiro>();
        t.teclaEsquerda = esq;
        t.teclaDireita = dir;
        t.teclaBaixo = baixo;
        t.teclaGirar = girar;

        //Sem tema definido, usa as cores padrões
        t.Iniciar(tema != null ? tema : ScriptableObject.CreateInstance<Tema>());
        return t;
    }

     //Atualiza com fps(a Unity chama sem parar) -> Pensei em fazer assim para poder dar movimento nas peças (fiz similar num projeto do paint)
    void Update()
    {
        // Enquadra os dois tabuleiros em qualquer tamanho de janela
        //Utilizei de IA nesse bloco pois não sabia como trabalhar com a parte da câmera:
        Camera cam = Camera.main;
        cam.orthographic = true;                      // visão 2D
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.transform.rotation = Quaternion.identity;
        cam.transform.position = new Vector3(12.5f, 9.5f, -10);
        cam.orthographicSize = Mathf.Max(12.5f, 14f / cam.aspect);

        if (!Fim) //-> Partida em andamento
        {
            esquerdo.Atualizar();
            if (!Fim) direito.Atualizar(); //Não avança se o esquerdo acabou de perder
        }
        //Partida encerrada: espera a tecla R
        else if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            esquerdo.Reiniciar();
            direito.Reiniciar();
        }
    }

    //onGUI e Escrever foram feitas para poder colocar os textos na tela. Necessário auxílio de IA para poder montar esse trecho, mas documentarei o que está ocorrendo.
    void OnGUI()
    {   
        //Estilo do texto: tamanho proporcional à janela e centralizado
        GUIStyle estilo = new GUIStyle(GUI.skin.label);
        estilo.fontSize = Screen.height / 25;
        estilo.alignment = TextAnchor.MiddleCenter;

        //Pontuação acima de cada tabuleiro
        Escrever(4.5f, 20.7f, "Pontos: " + esquerdo.Pontos, estilo);
        Escrever(20.5f, 20.7f, "Pontos: " + direito.Pontos, estilo);

        //As mensagens que aparecem no fim de jogo:
        if (!Fim) return;
        string quem = esquerdo.Perdeu ? "esquerdo" : "direito";
        Escrever(12.5f, 11, "Fim de jogo", estilo);
        Escrever(12.5f, 9.5f, "Lotou: " + quem, estilo);
        Escrever(12.5f, 8, "R: reiniciar", estilo);
    }

    //Escreve um texto em uma posição do mundo do jogo
    void Escrever(float x, float y, string texto, GUIStyle estilo)
    {   
        //Converte a posição do jogo para pixels da tela:
        Vector3 p = Camera.main.WorldToScreenPoint(new Vector3(x, y, 0));
        float largura = Screen.width / 3f, altura = Screen.height / 15f;
        //Na interface o y cresce para baixo, por isso Screen.height - p.y:
        GUI.Label(new Rect(p.x - largura / 2, Screen.height - p.y - altura / 2,
                           largura, altura), texto, estilo);
    }
}