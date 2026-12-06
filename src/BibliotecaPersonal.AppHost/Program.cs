IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "../BibliotecaJuegos.Web/BibliotecaPersonal.Web.csproj");

builder.Build().Run();

