using System;
using System.Collections.Generic;
using System.Threading.Tasks;

var voo = new GerenciarVoos("G3-100", 2);
voo.GerarAssentos();

async Task Rodar(Func<Task> acao)
{
    try { await acao(); }
    catch (Exception ex) { Console.WriteLine(ex.Message); }
}

await Rodar(() => voo.VenderAssentoUnico("1A"));

await Task.WhenAll(
    Rodar(() => voo.VenderAssentoUnico("1B")),
    Rodar(() => voo.VenderAssentoUnico("1B"))
);

await Rodar(() => voo.VenderAssentoCombinado(new List<string> { "1C", "1D" }));

await Task.WhenAll(
    Rodar(() => voo.VenderAssentoCombinado(new List<string> { "2A", "2B" })),
    Rodar(() => voo.VenderAssentoCombinado(new List<string> { "2B", "2C" }))
);