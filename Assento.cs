
public enum StatusAssento
{
    Livre,
    Reservado,
    Vendido

}

public class Assento
{
    private readonly SemaphoreSlim semafaro = new(1, 1);
    public string Identificador;
    public StatusAssento status = StatusAssento.Livre;
    public Guid? tokenPassagemAtual;
    private DateTime expiracaoToken;

    public Assento(string lugar)
    {
        Identificador = lugar;
    }
    private bool VerificarDisponibilidade()
    {
        try
        {
            if (this.status == StatusAssento.Livre && DateTime.UtcNow < this.expiracaoToken)
            {
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    private void MarcarComoReservada()
    {
        this.tokenPassagemAtual = Guid.NewGuid();
        this.status = StatusAssento.Reservado;
    }
    public async Task MarcarComoVendido(Guid? token)
    {

        if(token == null)
            throw new Exception("Token invalido");

        await semafaro.WaitAsync();
        try
        {
            if (this.status == StatusAssento.Reservado && this.tokenPassagemAtual == token && DateTime.UtcNow < this.expiracaoToken)
            {
                this.status = StatusAssento.Vendido;
                System.Console.WriteLine("Passagem vendida");

            }
            else
            {
                System.Console.WriteLine("Não foi possivel comprar essa passagem");
                this.status = StatusAssento.Livre;
            }
        }
        finally
        {
            semafaro.Release();

        }
    }
    public async Task<Guid?> Reservar()
    {
        await semafaro.WaitAsync();
        try
        {
            this.expiracaoToken = DateTime.UtcNow.Add(TimeSpan.FromSeconds(5));

            if (VerificarDisponibilidade())
            {
                MarcarComoReservada();
                System.Console.WriteLine("Passagem reservada:" + this.Identificador);
                return this.tokenPassagemAtual;
            }
            else
            {
                throw new Exception(message: "Assento não esta mais disponivel:" + this.Identificador);
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            semafaro.Release();
        }
    }

    public void LiberarAssento()
    {
        this.tokenPassagemAtual = null;
        this.status = StatusAssento.Livre;
        this.semafaro.Release();
    }

}