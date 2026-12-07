using System.Runtime.InteropServices;
using Windows.Security.Credentials;

namespace GlmUsageBadge.Services;

internal static class ApiKeyStore
{
    private const string Resource = "GlmUsageBadge.ZaiCodingPlan";
    private const string UserName = "api-key";

    // The vault throws "element not found" instead of returning an empty collection when nothing is stored yet.
    private const int ElementNotFound = unchecked((int)0x80070490);

    // Credentials that the vault returns from a search carry no password, only Retrieve fills it in.
    public static string? Load()
    {
        try
        {
            return new PasswordVault().Retrieve(Resource, UserName).Password;
        }
        catch (COMException exception) when (exception.HResult == ElementNotFound)
        {
            return null;
        }
    }

    public static void Save(string apiKey)
    {
        Clear();
        new PasswordVault().Add(new PasswordCredential(Resource, UserName, apiKey));
    }

    public static void Clear()
    {
        var vault = new PasswordVault();
        foreach (var credential in Find(vault)) vault.Remove(credential);
    }

    private static IReadOnlyList<PasswordCredential> Find(PasswordVault vault)
    {
        try
        {
            return vault.FindAllByResource(Resource);
        }
        catch (COMException exception) when (exception.HResult == ElementNotFound)
        {
            return [];
        }
    }
}
