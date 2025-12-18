using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using ventasSOAP.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<IServiceBehavior, UseRequestHeadersForMetadataAddressBehavior>();

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<FacturaService>();
    serviceBuilder.AddServiceEndpoint<FacturaService, IFactura>(
        new BasicHttpBinding(), 
        "/FacturaService.svc");
    
    var serviceMetadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    serviceMetadataBehavior.HttpGetEnabled = true;
});

app.Run();