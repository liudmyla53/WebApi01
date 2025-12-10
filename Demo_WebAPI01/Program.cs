var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//Ajout des services necessaires à la web API

//TODO Ged trucs à ecouvrir: o

//Les controllers: Logique des endpoints de la web api
builder.Services.AddControllers();
//Package pour  Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

//Remarque.A été midifié depuis le .Net9
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Build de la web
var app = builder.Build();

// Configure the HTTP request pipeline.
//#ongiguration du flux lors d'une requete(Midleware)
//middleware uniquement lors du dev(->Swagger UI)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
//Midleware intégré à la request

//-redirection vers du HTTPS
app.UseHttpsRedirection();
//-Active les fonctionnalité d'autorizatiob
app.UseAuthorization();
//-Ajoute le routing de la requete vers les controllers
app.MapControllers();
//-Demarre l'app
app.Run();
