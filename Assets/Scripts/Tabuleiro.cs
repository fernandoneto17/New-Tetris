//Esse arquivo gerencia a classse do Tabuleiro e seus métodos.
using UnityEngine;  //Recursos básicos da Unity
using UnityEngine.InputSystem; //leitura do Teclado

//Um jogo de Tetris completo. O Dueto cria dois destes.
//MonoBehaviour permite colocar esta classe em um objeto da cena
public class Tabuleiro : MonoBehaviour
{   
    //Tamanho do tabuleiro (largura e altura):
    public const int L = 10, A = 20;

    //Cada linha é uma peça com 4 blocos. Vector2Int é um par (x, y).
    //O (0,0) é o centro da peça: x positivo = direita, y positivo = cima.
    //Ordem: I O T S Z J L (posições relativas ao centro da peça)
    static readonly Vector2Int[][] Formas =
    {
        new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0) },
        new[] { new Vector2Int(0,0),  new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(1,1) },
        new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1) },
        new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(1,1) },
        new[] { new Vector2Int(-1,1), new Vector2Int(0,1), new Vector2Int(0,0), new Vector2Int(1,0) },
        new[] { new Vector2Int(-1,1), new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0) },
        new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1) }
    };

    //Dados visíveis para o dueto:
    public Key teclaEsquerda, teclaDireita, teclaBaixo, teclaGirar;
    public int Pontos { get; private set; }
    public bool Perdeu { get; private set; }

    int[,] grade = new int[A, L]; //0 = vazio, 1 a 7 = tipo da peça
    SpriteRenderer[,] celulas = new SpriteRenderer[A, L]; //quadrados desenhados na tela
    Vector2Int[] peca = new Vector2Int[4]; //formato da peça que está caindo
    Vector2Int pos; //posição do centro dessa peça
    int tipo, linhas; //tipo da peça (0 a 6) e linhas apagadas
    float tempo; //cronômetro da queda(segundos)
    Tema tema; //aparência do tabuleiro
    Sprite quadrado; //quadrado branco usado se não houver imagem

    //Preparação (roda uma única vez):
    public void Iniciar(Tema novoTema)
    {
        tema = novoTema;

        //Cria por código um quadrado branco de 1 x 1 unidade:
        quadrado = Sprite.Create(Texture2D.whiteTexture,
            new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);

        //Se o tema tiver fundo, desenha-o no centro do tabuleiro:
        if (tema.fundo != null)
        {
            SpriteRenderer f = CriarImagem("Fundo", new Vector3(4.5f, 9.5f, 0));
            f.sortingOrder = -1;   //Número menor = fica atrás
            Ajustar(f, tema.fundo, 11, 21); //Um pouco maior que o tabuleiro
        }

        
        //Criação das 200 casas(20 linhas x 10 colunas):
        for (int y = 0; y < A; y++)
            for (int x = 0; x < L; x++)
                celulas[y, x] = CriarImagem("Celula", new Vector3(x, y, 0));

        Reiniciar(); //começa a primeira partida
    }

    //Nova partida:
    public void Reiniciar()
    {
        grade = new int[A, L]; //Grade nova, toda com zeros
        Pontos = 0;
        linhas = 0;
        Perdeu = false;
        NovaPeca();
        Desenhar();
    }

    // Chamado pelo Dueto a cada quadro
    public void Atualizar()
    {
        Keyboard t = Keyboard.current; //lê o teclado
        bool acelerar = false;
        if (t != null) //se houver um teclado
        {   
            //wasPressedThisFrame: vale só no instante em que a tecla é apertada
            if (t[teclaEsquerda].wasPressedThisFrame) Mover(Vector2Int.left);
            if (t[teclaDireita].wasPressedThisFrame) Mover(Vector2Int.right);
            if (t[teclaGirar].wasPressedThisFrame) Girar();
            //isPressed: vale enquanto a tecla estiver segurada
            acelerar = t[teclaBaixo].isPressed;
        }

         //Define a velocidade: fica mais rápido a cada linha(mínimo 0,1 s)
        float intervalo = Mathf.Max(0.1f, 0.8f - linhas * 0.02f);
        if (acelerar) intervalo = 0.05f;

        //Conta o tempo; quando chega a hora, a peça desce uma casa:
        tempo += Time.deltaTime;
        if (tempo >= intervalo)
        {
            tempo = 0;
            if (!Mover(Vector2Int.down)) Fixar();
        }

        Desenhar();
    }

    //Análise de colisões. Parte onde vejo se há sobreposição de figuras ou desrespeito de limites:
    bool Cabe(Vector2Int[] blocos, Vector2Int onde)
    {
        foreach (Vector2Int b in blocos)  //Repete para cada bloco da peça
        {
            int x = onde.x + b.x, y = onde.y + b.y;  //Posição real na grade
            //Não cabe se sair do tabuleiro ou se a casa estiver ocupada:
            if (x < 0 || x >= L || y < 0 || y >= A || grade[y, x] != 0) return false;
        }
        return true;
    }

    //Método que move a peça se for possível e avisa se conseguiu:
    bool Mover(Vector2Int direcao)
    {
        if (!Cabe(peca, pos + direcao)) return false; //Testa antes de mover para evitar sobreposição
        pos += direcao;
        return true;
    }

    //Rotação das peças:
    void Girar()
    {
        if (tipo == 1) return;                     //a peça O não gira

        //Calcula a peça girada 90 graus em um array separado: (x, y) vira (y, -x):
        Vector2Int[] girada = new Vector2Int[4];
        for (int i = 0; i < 4; i++)
            girada[i] = new Vector2Int(peca[i].y, -peca[i].x);

        //Se bater na parede ou em um bloco, tenta deslocar para o lado:
        foreach (int dx in new[] { 0, -1, 1, -2, 2 })
        {
            Vector2Int destino = pos + new Vector2Int(dx, 0);
            if (!Cabe(girada, destino)) continue; //Tenta o próximo
            peca = girada; //Aceita a rotação
            pos = destino;
            return;
        }
    }

    //Fixação da peça:
    void Fixar()
    {   
        //Grava os 4 blocos na grade(soma 1 porque 0 significa vazio)
        foreach (Vector2Int b in peca)
            grade[pos.y + b.y, pos.x + b.x] = tipo + 1;

        ApagarLinhas();
        NovaPeca();
    }

    //Como montei um sistema de pontuação para ficar um jogo de disputa local, criei este método para poder apagar as linhas quando houvesse pontuação:
    void ApagarLinhas()
    {
        int apagadas = 0; //Quantas linhas esta peça completou
        for (int y = 0; y < A; y++) //Examina de baixo p cima, visto que as peças vem de cima e completa embaixo:
        {   
            //Verifica se a linha y está cheia:
            bool cheia = true;
            for (int x = 0; x < L; x++)
                if (grade[y, x] == 0) cheia = false;
            if (!cheia) continue; //Não está: passa para a próxima

            //Puxa todas as linhas de cima uma posição para baixo:
            for (int cima = y; cima < A; cima++)
                for (int x = 0; x < L; x++)
                    //A linha do topo não tem outra acima, então recebe 0:
                    grade[cima, x] = cima + 1 < A ? grade[cima + 1, x] : 0;

            apagadas++;
            y--;                                   //Testa a mesma linha de novo
        }

        //Pontuação dada conforme a quantidade de linhas completadas: 0, 1, 2, 3 ou 4
        int[] premio = { 0, 100, 300, 500, 800 };
        Pontos += premio[apagadas];
        linhas += apagadas;  //Usado para aumentar a velocidade
    }

    //Criação da peça seguinte:
    void NovaPeca()
    {   
        tipo = Random.Range(0, Formas.Length); //Sorteio do modelo de peça que será escolhido
        peca = (Vector2Int[])Formas[tipo].Clone(); //Copia o formato da peça
        pos = new Vector2Int(4, A - 2); //Meio, no topo
        tempo = 0;
        if (!Cabe(peca, pos)) Perdeu = true; //Se tuver sem espaço = fim do jogo.
    }

    //Desenhando o tabuleiro:
    void Desenhar()
    {   
        //Primeiro as casas e os blocos já fixados:
        for (int y = 0; y < A; y++)
            for (int x = 0; x < L; x++)
                Pintar(x, y, grade[y, x] - 1);

        // Depois, por cima, a peça que está caindo:
        if (Perdeu) return;
        foreach (Vector2Int b in peca)
            Pintar(pos.x + b.x, pos.y + b.y, tipo);
    }

    //t = tipo da peça, ou -1 para célula vazia
    void Pintar(int x, int y, int t)
    {
        SpriteRenderer r = celulas[y, x]; //Quadrado que será alterado
        Sprite imagem;
        Color cor;

        if (t < 0) //Casa vazia
        {
            imagem = tema.celulaVazia;
            //Com imagem: cor branca(não altera a arte); sem imagem: corVazia
            cor = imagem != null ? Color.white : tema.corVazia;
        }
        else //Casa com bloco
        {
            imagem = null;
            //Com 7 imagens usa a do tipo; caso contrário, usa a primeira
            if (tema.blocos != null && tema.blocos.Length > 0)
                imagem = tema.blocos[tema.blocos.Length == 7 ? t : 0];
            //Pinta se não houver imagem ou se o tema pedir
            cor = imagem == null || tema.pintarBlocos ? tema.cores[t] : Color.white;
        }

        //Aplica a imagem (ou o quadrado branco) e a cor; 0,95 deixa uma fresta
        Ajustar(r, imagem != null ? imagem : quadrado, 0.95f, 0.95f);
        r.color = cor;
    }

    //Funções auxiliares:
    //Cria um objeto capaz de mostrar uma imagem:
    SpriteRenderer CriarImagem(string nome, Vector3 posicao)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = posicao;
        return go.AddComponent<SpriteRenderer>();
    }

    //Redimensiona qualquer imagem para o tamanho desejado;
    void Ajustar(SpriteRenderer r, Sprite s, float largura, float altura)
    {
        r.sprite = s;
        Vector3 original = s.bounds.size;
        r.transform.localScale = new Vector3(largura / original.x, altura / original.y, 1);
    }
}