var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel to listen on port 8080
builder.WebHost.UseUrls("http://localhost:8080");

var app = builder.Build();

// Hello endpoint - Returns styled HTML page
var htmlContent = """
    <!DOCTYPE html>
    <html>
    <head>
        <style>
            body {
                display: flex;
                justify-content: center;
                align-items: center;
                height: 100vh;
                margin: 0;
                font-family: Arial, sans-serif;
                background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            }
            h1 {
                color: white;
                font-size: 4rem;
                text-shadow: 2px 2px 4px rgba(0,0,0,0.3);
            }
        </style>
    </head>
    <body>
        <h1>Hello You</h1>
    </body>
    </html>
    """;

app.MapGet("/hello", () => Results.Content(htmlContent, "text/html"));

// Redirect root to /hello
app.MapGet("/", () => Results.Redirect("/hello"));

app.Run();
