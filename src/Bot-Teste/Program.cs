using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.ValueGeneration;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=agendamento.db"));
var app = builder.Build();

app.MapGet("/servicos", async (AppDbContext db) => await db.Servicos.ToListAsync());
app.MapPost("/servicos", async (Servico Servicos, AppDbContext db) =>
{
    var jaExisteServicos = await db.Servicos.AnyAsync(p => p.Nome == Servicos.Nome);
    {   
    if(jaExisteServicos)
    return Results.Conflict("Esse serviço já existe");
    }
    if(Servicos.TempoMin <= 0)
    {
        return Results.Conflict("Não é possivel adicionar um serviço com a duração menor ou igual a 0");
    }

    db.Servicos.Add(Servicos);
    await db.SaveChangesAsync();
    return Results.Created($"/servicos/{Servicos.Id}", Servicos);


});

    //Consulta horarios de atendimentos disponiveis do Dia

app.MapGet("/horarios", async (AppDbContext db) => await db.HorarioFuncionamentos.ToListAsync());
app.MapPost("/horarios", async (HorarioFuncionamento horario, AppDbContext db) =>
{
    var jaExisteHorarios = await db.HorarioFuncionamentos.AnyAsync(h => h.DiaDaSemana == horario.DiaDaSemana);
    if(jaExisteHorarios)
    {
        return Results.Conflict("Esse horario já existe");
    }
    db.HorarioFuncionamentos.Add(horario);
    await db.SaveChangesAsync();
    return Results.Created($"/horarios/{horario.Id}", horario);
});

    //Consulta e devolve uma lista de encaixes referentes ao serviço escolhido
    
app.MapGet("/horarios-livres", async (DateOnly data, int servicoId, AppDbContext db) =>
{
    // 1. descobrir o dia da semana da data
    var dia = data.DayOfWeek;
    
    // 2. buscar a linha do horário desse dia
        var horario = await db.HorarioFuncionamentos.FirstOrDefaultAsync(hr => hr.DiaDaSemana == dia);

    // 3. se não achou, devolver "fechado"
    if(horario == null)
    {
        return Results.NotFound("Fora do horario de funcionamento Chefe!");
    }

    // 4. Buscar serviço se existe
    var buscarServico = await db.Servicos.FirstOrDefaultAsync(sv => sv.Id == servicoId);
    if(buscarServico == null)
    {
        return Results.NotFound("Serviço nao encontrado");
    }

    // 5. Descorbrir quantas vezes o servico cabe no horario do dia
    int minutosTotais =(horario.Fechamento.Hour * 60 + horario.Fechamento.Minute) - (horario.Abertura.Hour * 60 + horario.Abertura.Minute);
    var horariosDisponiveis = new List<TimeOnly>();

    for(int i = 0; i + buscarServico.TempoMin <= minutosTotais; i += buscarServico.TempoMin)
    {   
        var horarios = horario.Abertura.AddMinutes(i);
        horariosDisponiveis.Add(horarios);
    }
    return Results.Ok(new
    {
        mensagem = "HorariosDisponiveis: ",
        horarios = horariosDisponiveis
    });
});

    //Cadastro de clientes

    app.MapPost("/Clientes", async (Cliente novoCliente, AppDbContext db) =>
    {
        //Verificar se existe algum cliente com o mesmo nome:

        var nomeClienteIgual = await db.Clientes.AnyAsync(cl => cl.Nome == novoCliente.Nome);
        if(nomeClienteIgual == true)
        {
            return Results.Conflict("O cliente: " + novoCliente.Nome + " já existe.");
        }

        //Verificar se o numero de telefone já existe:

        var numeroTelefoneIgual = await db.Clientes.AnyAsync(cl => cl.Telefone == novoCliente.Telefone);
        if(numeroTelefoneIgual == true)
        {
            return Results.Conflict("Este número de telefone já está cadastrado.");
        }

        db.Clientes.Add(novoCliente);
        await db.SaveChangesAsync();
        return Results.Ok("Cliente cadastrado com sucesso!");

    });

    //menssagens com o Bot
    app.MapPost("/webhook/Whatsapp", async (JsonElement js) =>
    {
        Console.WriteLine("========== MENSSAGEM ==========");
        Console.WriteLine(js.ToString());

        if(js.TryGetProperty("phone", out var phone));
        Console.WriteLine(phone);

        if(js.TryGetProperty("text", out var textObj) && js.TryGetProperty("message", out var message))
        {
            Console.WriteLine($"Menssagem: {message.ToString()}");
        }

        return Results.Ok();
    });


app.Run();
