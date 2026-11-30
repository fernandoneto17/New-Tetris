using UnityEngine;

//Visual de um tabuleiro. O design cria um arquivo destes para cada tematica.
//A linha abaixo cria o menu: botão direito > Create > Tetris > Tema
[CreateAssetMenu(fileName = "NovoTema", menuName = "Tetris/Tema")]
//ScriptableObject = pacote de dados que é salvo como um arquivo no projeto
public class Tema : ScriptableObject
{
    [Header("Imagens (todas opcionais)")] //Apenas um título no Inspector
    public Sprite[] blocos; //1 imagem para todas as peças, ou 7 (I O T S Z J L) -> Essas letras são o formato das peças
    public Sprite celulaVazia; //Imagem das casas sem bloco
    public Sprite fundo; //Imagem atrás do tabuleiro

    [Header("Cores")]
    public bool pintarBlocos = true; //Desmarque se as imagens já forem coloridas
    public Color[] cores =      //ordem: I O T S Z J L
    {
        Color.cyan, Color.yellow, Color.magenta, Color.green,
        Color.red, Color.blue, new Color(1f, 0.5f, 0f)
    };
    public Color corVazia = new Color(0.15f, 0.15f, 0.15f);
}