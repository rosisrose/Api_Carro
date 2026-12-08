
using Carro.Contexts;
using Carro.Interface;
using Carro.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using static Carro.Interface.IConcessionariaReposity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    // Diz ao Swagger que a API usa token Bearer (JWT)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole só o token (sem a palavra Bearer)"
    });

    // Manda o token em todas as requests feitas pela tela
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});


builder.Services.AddDbContext<ConcessionariaContext>(options =>

        options.UseSqlServer(builder.Configuration.GetConnectionString("Concessionaria")));

builder.Services.AddScoped<IConcessionariaReposity, ConcessionariaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IVeiculoRepository, VeiculoRepository>();
    










builder.Services.AddControllers(o =>
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,           // crachá simples: sem emissor
            ValidateAudience = false,         // crachá simples: sem audiência
            ValidateLifetime = true,          // está dentro da validade?
            ValidateIssuerSigningKey = true,  // a assinatura bate?
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Chave"]!)),
            RoleClaimType = "tipo"            // o [Authorize(Roles = "Admin")] lê a claim "tipo"
        };
    });

var app = builder.Build();
//verifica se o ambinete é desenvolvido
if (app.Environment.IsDevelopment())

{
    //public o desenvolvimento em/swagger/v1/swagger.json
    app.UseSwagger();
    // swagger, lendo o documento acima
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
//app.MapGet("/api/marca", (ConcessionariaContext db) => db.Marca.ToList());
//app.MapGet("/api/veiculo", (ConcessionariaContext db) => db.Veiculo.ToList());

app.Run();
