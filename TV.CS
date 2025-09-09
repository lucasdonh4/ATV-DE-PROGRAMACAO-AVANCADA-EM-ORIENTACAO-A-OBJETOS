public class Televisao
{
    private const int VOL_MAX = 100;
    private const int VOL_MIN = 0;
    private const int CANAL_MAX = 520;
    private const int CANAL_MIN = 1;

    private int ultimoCanal = 1;
    private bool mudo = false;

    public Televisao(float tamanho)
    {
        Tamanho = tamanho;
        Volume = 50; // valor inicial padrão
        Canal = CANAL_MIN;
        Estado = false;
    }

    public float Tamanho { get; }
    public int Resolucao { get; set; }
    public int Volume { get; private set; }
    public int Canal { get; private set; }
    public bool Estado { get; private set; }

    // ---------- MÉTODOS DE LIGA/DESLIGA ----------
    public void Ligar()
    {
        Estado = true;
        Canal = ultimoCanal;
        Console.WriteLine($"TV ligada no canal {Canal}");
    }

    public void Desligar()
    {
        Estado = false;
        ultimoCanal = Canal;
        Console.WriteLine($"TV desligada. Último canal salvo: {ultimoCanal}");
    }

    // ---------- MÉTODOS DE VOLUME ----------
    public void AumentarVolume()
    {
        if (!mudo)
        {
            if (Volume < VOL_MAX)
                Volume++;
            else
                Console.WriteLine("Volume já está no máximo.");
        }
    }

    public void DiminuirVolume()
    {
        if (!mudo)
        {
            if (Volume > VOL_MIN)
                Volume--;
            else
                Console.WriteLine("Volume já está no mínimo.");
        }
    }

    public void AtivarMudo()
    {
        mudo = true;
        Console.WriteLine("Mudo ativado.");
    }

    public void DesativarMudo()
    {
        mudo = false;
        Console.WriteLine($"Mudo desativado. Volume atual: {Volume}");
    }

    // ---------- MÉTODOS DE CANAIS ----------
    public void MudarCanal(int canal)
    {
        if (canal >= CANAL_MIN && canal <= CANAL_MAX)
        {
            Canal = canal;
            Console.WriteLine($"Canal alterado para {Canal}");
        }
        else
        {
            Console.WriteLine($"Canal inválido! A TV suporta de {CANAL_MIN} a {CANAL_MAX}.");
        }
    }

    public void ProximoCanal()
    {
        if (Canal < CANAL_MAX)
            Canal++;
        else
            Canal = CANAL_MIN; // volta para o primeiro

        Console.WriteLine($"Canal atual: {Canal}");
    }

    public void CanalAnterior()
    {
        if (Canal > CANAL_MIN)
            Canal--;
        else
            Canal = CANAL_MAX; // volta para o último

        Console.WriteLine($"Canal atual: {Canal}");
    }
}
