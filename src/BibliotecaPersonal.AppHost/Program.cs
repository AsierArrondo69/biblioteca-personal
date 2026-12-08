IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "../BibliotecaPersonal.Web/BibliotecaPersonal.Web.csproj");

builder.Build().Run();

