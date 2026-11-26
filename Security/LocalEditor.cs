using System.Text;
using Microsoft.AspNetCore.Identity;

namespace WorkshopsSite.Security;

// The lab has one locally provisioned editor. Only the command-line setup can set a password.
public class LocalEditor(IWebHostEnvironment environment)
{
    public const string Name = "editor";
    private readonly PasswordHasher<string> hasher = new();
    private string HashPath => Path.Combine(environment.ContentRootPath, ".editor-password.hash");

    public bool Accepts(string userName, string password)
    {
        if (userName != Name || !File.Exists(HashPath)) return false;
        var hash = File.ReadAllText(HashPath);
        return hasher.VerifyHashedPassword(Name, hash, password) != PasswordVerificationResult.Failed;
    }

    public void Configure()
    {
        Console.Write("Choose a local editor password (12 or more characters): ");
        string password = ReadPassword();
        if (password.Length < 12)
            throw new ArgumentException("Use at least 12 characters and run setup again.");

        // Store the salted Identity hash outside wwwroot. The password stays out of the source.
        File.WriteAllText(HashPath, hasher.HashPassword(Name, password));
        Console.WriteLine("The local editor account is ready.");
    }

    private static string ReadPassword()
    {
        if (Console.IsInputRedirected) return Console.ReadLine() ?? "";
        var value = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && value.Length > 0) value.Length--;
            else if (!char.IsControl(key.KeyChar)) value.Append(key.KeyChar);
        }
        Console.WriteLine();
        return value.ToString();
    }
}
