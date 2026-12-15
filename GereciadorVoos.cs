

class GerenciarVoos
{
    public string CodigoDoVoo { get; }
    public int TotalDeFileirasAssento { get; }
    public List<Assento> AssentosDoVoo = new();

    public GerenciarVoos(string codigoDoVoo, int totalAssentos)
    {
        this.CodigoDoVoo = codigoDoVoo;
        this.TotalDeFileirasAssento = totalAssentos;

    }

    char[] letrasDePosicoes = new char[] { 'A', 'B', 'C', 'D', 'E', 'F' };

    public void GerarAssentos()
    {
        for (int i = 1; i <= TotalDeFileirasAssento; i++)
        {
            for (int j = 0; j < letrasDePosicoes.Length; j++)
            {
                Assento novoAssento = new(i.ToString() + letrasDePosicoes[j]);
                AssentosDoVoo.Add(novoAssento);
            }
        }
    }

    public void MostrarAssento()
    {
        AssentosDoVoo.ForEach(assento => System.Console.WriteLine(assento.Identificador));
    }

    public async Task VenderAssentoUnico(string posicao)
    {

        try
        {
            await Task.Run(async () =>
            {
                Assento assentoSelecionado = AssentosDoVoo.FirstOrDefault(a => a.Identificador == posicao);

                if (assentoSelecionado == null)
                {
                    Console.WriteLine("Assento não encontrado: " + posicao);
                    return;
                }
                assentoSelecionado.tokenPassagemAtual = await assentoSelecionado.Reservar(); ;
                await assentoSelecionado.MarcarComoVendido(assentoSelecionado.tokenPassagemAtual);

            });
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task VenderAssentoCombinado(List<string> posicoes)
    {

        List<Assento> assentoSelecionados = new();

        posicoes.ForEach(posicao =>
        {
            Assento assentoSelecionado = this.AssentosDoVoo.FirstOrDefault(a => a.Identificador == posicao);

            if (assentoSelecionado == null)
            {
                Console.WriteLine("Assento não encontrado: " + posicao);
                return;
            }

            assentoSelecionados.Add(assentoSelecionado);
        });

        var tokensReservados = new Dictionary<Assento, Guid?>();

        try
        {
            
            foreach (var posicao in assentoSelecionados)
            {
                posicao.tokenPassagemAtual = await posicao.Reservar();
                tokensReservados[posicao] = posicao.tokenPassagemAtual;
            }

            foreach (var posicao in assentoSelecionados)
            {
                await posicao.MarcarComoVendido(tokensReservados[posicao]);
            }

        }
        catch (Exception ex)
        {
            foreach (var posicao in tokensReservados)
            {
                if (posicao.Key.tokenPassagemAtual != null)
                {
                    posicao.Key.LiberarAssento();
                }
            };
            
            System.Console.WriteLine(ex.Message);
            throw ;
        }
    }


}
