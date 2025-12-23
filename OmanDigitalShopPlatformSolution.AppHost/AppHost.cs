var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Pll_Api_OmanDigitalShop>("pll-api-omandigitalshop");

builder.AddProject<Projects.PLL_MVC_OmanDigitalShop>("pll-mvc-omandigitalshop");

builder.Build().Run();
