
Migration
~~~sh
dotnet ef migrations add --project App.DAL.EF --startup-project WebApp --context AppDbContext InitialCreate
~~~

Update Database
~~~sh
dotnet ef database drop --project App.DAL.EF --startup-project WebApp
dotnet ef database update --project App.DAL.EF --startup-project WebApp
~~~


CRUD MVC
~~~sh
dotnet aspnet-codegenerator controller -name CategoriesController -m App.Domain.Category -dc App.DAL.EF.AppDbContext -outDir Controllers --useAsyncActions -f
dotnet aspnet-codegenerator controller -name ItemsController -m App.Domain.Item -dc App.DAL.EF.AppDbContext -outDir Controllers --useAsyncActions -f
dotnet aspnet-codegenerator controller -name ItemInCategoriesController -m App.Domain.ItemInCategory -dc App.DAL.EF.AppDbContext -outDir Controllers --useAsyncActions -f
dotnet aspnet-codegenerator controller -name ItemInSpacesController -m App.Domain.ItemInSpace -dc App.DAL.EF.AppDbContext -outDir Controllers --useAsyncActions -f
dotnet aspnet-codegenerator controller -name LentOutsController -m App.Domain.LentOut -dc App.DAL.EF.AppDbContext -outDir Controllers --useAsyncActions -f
dotnet aspnet-codegenerator controller -name SpacesController -m App.Domain.Space -dc App.DAL.EF.AppDbContext -outDir Controllers --useAsyncActions -f
dotnet aspnet-codegenerator controller -name WishListsController -m App.Domain.WishList -dc App.DAL.EF.AppDbContext -outDir Controllers --useAsyncActions -f
~~~

API CONTROLLERS
~~~sh
dotnet aspnet-codegenerator controller -name CategoriesController  -m  App.Domain.Category        -dc AppDbContext -outDir ApiControllers -api --useAsyncActions -f
dotnet aspnet-codegenerator controller -name ItemsController  -m  App.Domain.Item        -dc AppDbContext -outDir ApiControllers -api --useAsyncActions -f
dotnet aspnet-codegenerator controller -name ItemInCategoriesController  -m  App.Domain.ItemInCategory        -dc AppDbContext -outDir ApiControllers -api --useAsyncActions -f
dotnet aspnet-codegenerator controller -name ItemInSpaceController  -m  App.Domain.ItemInSpace        -dc AppDbContext -outDir ApiControllers -api --useAsyncActions -f
dotnet aspnet-codegenerator controller -name LentOutsController  -m  App.Domain.LentOut        -dc AppDbContext -outDir ApiControllers -api --useAsyncActions -f
dotnet aspnet-codegenerator controller -name SpacesController  -m  App.Domain.Space        -dc AppDbContext -outDir ApiControllers -api --useAsyncActions -f
dotnet aspnet-codegenerator controller -name WishListsController  -m  App.Domain.WishList        -dc AppDbContext -outDir ApiControllers -api --useAsyncActions -f
~~~