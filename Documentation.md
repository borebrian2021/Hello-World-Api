# Prompt-Powered Kickstart: Beginner’s Toolkit for **C# (.NET Minimal API)**

**Duration:** Monday 29th September – Thursday 2nd October (11:59pm)

---

## 1. Title & Objective

- **Technology Chosen:** C# with .NET Minimal API (.NET 7/8).  
- **Reason for choice:** I wanted something lightweight, quick to learn, but still practical. Minimal APIs in .NET allow me to spin up a working HTTP service with very little code. It’s also a good entry point into the C# ecosystem for backend work.  
- **End Goal:**  
  - Run a simple HTTP server with two endpoints.  
  - `/hello` → returns a text response.  
  - `/product` → returns a JSON product object with calculated loyalty points (`price / 100`).  
  - Provide step-by-step notes so someone else can reproduce the same setup.  


## 2. Quick Summary of the Technology  

- **What is it?**  
  .NET Minimal API is a way of writing small APIs without the usual boilerplate of controllers and startup classes. Everything goes into a single `Program.cs` file.  

- **Where is it used?**  
  Useful for microservices, small APIs, backend tests, or even as a learning tool before jumping into full ASP.NET Core MVC/Web API.  

- **Example in real life:**  
  Internal microservices (for user profiles, payments, notifications) often use minimal APIs to keep things simple.  

---

## 3. System Requirements  

- **Operating System:** Works on Windows, macOS, or Linux.  
- **Software Needed:**  
  - .NET SDK (7.0 or 9.0) → [Download here](https://dotnet.microsoft.com/download)  
  - A text editor like VS Code or Visual Studio.  
- **Ports:** By default, the project runs on `http://localhost:5179` (http) and `https://localhost:5179` (https).  

---

## 4. Installation & Setup  

1. **Check .NET is installed**  
   ```bash
   dotnet --version
   ```  
   You should see something like `7.0.x` or `9.0.x`.  

2. **Create a project folder**  
   ```bash
   mkdir HelloWorldApi
   cd HelloWorldApi

   dotnet new web
   ```

3. **Open the project** in your editor (VS Code recommended).  

---

## 5. Minimal Example  

### Code in `Program.cs`  

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/hello", () => "Hello, world!");

app.MapGet("/product", () =>
{
    var product = new Product
    {
        Id = 1,
        Name = "HP Pavillion",
        Description = "RAM: 8GB; Storage: 128GB; Display: 6.1 inches",
        Price = 1250.00m
    };

    product.LoyaltyPoints = (int)(product.Price / 100);
    return product;
});

app.Run();

class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int LoyaltyPoints { get; set; }
}
```

### Run the app  
```bash
dotnet run
```

- Visit [http://localhost:5179/hello](http://localhost:5179/hello) → `Hello, world!`  
- Visit [http://localhost:5179/product](http://localhost:5179/product) → JSON with product details and loyalty points.  

---

## 6. Prompts Used (Learning Notes)  

Instead of keeping them polished, I’ll just write them down as I asked:  

- **Prompt:** “Show me how to create a minimal API in C# with /hello and /product endpoints.”  
  - Helped me set up a working `Program.cs`.  
- **Prompt:** “How can I calculate loyalty points as price/100 in C#?”  
  - Response reminded me to cast decimal to int.  

**Reflection:** AI was useful to get boilerplate fast, but I still had to clean up the code and test locally.  

---

## 7. Common Problems I Faced  

- **dotnet not found:** Fixed by installing SDK and restarting terminal.  
- **App running on random ports (like 5243):** I forced it to use `5179` by editing `launchSettings.json`.  
- **PowerShell curl issues:** In Windows, I had to use `Invoke-RestMethod` instead of curl.  

---

## 8. References  

- [.NET Documentation](https://docs.microsoft.com/dotnet/)  
- [Minimal APIs overview](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis)  
- [System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json-overview)  

---

## README (for repo)  

```markdown
# Minimal API in C# (.NET 7/8)

This is a tiny API built with .NET Minimal API.

## Endpoints
- GET /hello → returns "Hello, world!"
- GET /product → returns JSON product with loyalty points

## Run
dotnet run

Visit:
- http://localhost:5179/hello
- http://localhost:5179/product
```

---
